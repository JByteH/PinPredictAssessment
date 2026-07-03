using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PinPredict.Oms.Application.Common.Messaging;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Infrastructure.Messaging;

public sealed class HangingOrderDetector : BackgroundService, IHangingOrderDetector
{
    private static readonly TimeSpan DefaultScanInterval = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan DefaultHangingThreshold = TimeSpan.FromSeconds(3);

    private readonly Channel<HangingOrderDetectorMessage> detectorMessages;
    private readonly Dictionary<Guid, HangingOrder> stagedOrdersByClOrdId = [];
    private readonly TimeSpan scanInterval;
    private readonly TimeSpan hangingThreshold;
    private readonly Func<DateTime> utcNowFactory;
    private readonly Func<OrderStatusRequest, CancellationToken, Task> sendOrderStatusRequest;

    public HangingOrderDetector(IServiceScopeFactory serviceScopeFactory)
        : this(
            DefaultScanInterval,
            DefaultHangingThreshold,
            () => DateTime.UtcNow,
            CreateOrderStatusRequestSender(serviceScopeFactory))
    {
    }

    internal HangingOrderDetector(
        TimeSpan scanInterval,
        TimeSpan hangingThreshold,
        Func<DateTime> utcNowFactory,
        Func<OrderStatusRequest, CancellationToken, Task> sendOrderStatusRequest)
    {
        if (scanInterval <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(scanInterval),
                "Scan interval must be positive.");
        }

        if (hangingThreshold <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(hangingThreshold),
                "Hanging threshold must be positive.");
        }

        ArgumentNullException.ThrowIfNull(utcNowFactory);
        ArgumentNullException.ThrowIfNull(sendOrderStatusRequest);

        this.scanInterval = scanInterval;
        this.hangingThreshold = hangingThreshold;
        this.utcNowFactory = utcNowFactory;
        this.sendOrderStatusRequest = sendOrderStatusRequest;
        detectorMessages = Channel.CreateUnbounded<HangingOrderDetectorMessage>(
            new UnboundedChannelOptions
            {
                SingleReader = true,
                SingleWriter = false
            });
    }

    public Task EnqueueSendOrder(Order order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);

        return detectorMessages.Writer
            .WriteAsync(new SentOrderHangingOrderDetectorMessage(order), cancellationToken)
            .AsTask();
    }

    public Task EnqueueExecutionReport(
        ExecutionReport executionReport,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(executionReport);

        return detectorMessages.Writer
            .WriteAsync(
                new ExecutionReportHangingOrderDetectorMessage(executionReport),
                cancellationToken)
            .AsTask();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(scanInterval);
        var readTask = detectorMessages.Reader.WaitToReadAsync(stoppingToken).AsTask();
        var tickTask = timer.WaitForNextTickAsync(stoppingToken).AsTask();

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var completedTask = await Task.WhenAny(readTask, tickTask);

                if (completedTask == readTask)
                {
                    if (!await readTask)
                    {
                        return;
                    }

                    ProcessAvailableMessages();
                    readTask = detectorMessages.Reader.WaitToReadAsync(stoppingToken).AsTask();

                    continue;
                }

                if (!await tickTask)
                {
                    return;
                }

                await SendOrderStatusRequestsForHangingOrdersAsync(stoppingToken);
                tickTask = timer.WaitForNextTickAsync(stoppingToken).AsTask();
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }

    private static Func<OrderStatusRequest, CancellationToken, Task> CreateOrderStatusRequestSender(
        IServiceScopeFactory serviceScopeFactory)
    {
        ArgumentNullException.ThrowIfNull(serviceScopeFactory);

        return async (request, cancellationToken) =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            using var scope = serviceScopeFactory.CreateScope();
            var kafkaProducer = scope.ServiceProvider.GetRequiredService<IKafkaProducer>();

            await kafkaProducer.SendOrderStatusRequest(request);
        };
    }

    private void ProcessAvailableMessages()
    {
        while (detectorMessages.Reader.TryRead(out var message))
        {
            ProcessMessage(message);
        }
    }

    private void ProcessMessage(HangingOrderDetectorMessage message)
    {
        switch (message)
        {
            case SentOrderHangingOrderDetectorMessage sentOrderMessage:
                ProcessSentOrder(sentOrderMessage.Order);
                break;
            case ExecutionReportHangingOrderDetectorMessage executionReportMessage:
                ProcessExecutionReport(executionReportMessage.ExecutionReport);
                break;
            default:
                throw new InvalidOperationException("Unsupported hanging order detector message.");
        }
    }

    private void ProcessSentOrder(Order order)
    {
        if (order.OrderStatus != OrderStatus.Staged)
        {
            return;
        }

        stagedOrdersByClOrdId[order.ClOrdId] = new HangingOrder(
            order.ClOrdId,
            order.ExchangeOrderSide,
            order.CreateDateUtc);
    }

    private void ProcessExecutionReport(ExecutionReport executionReport)
    {
        if (!stagedOrdersByClOrdId.ContainsKey(executionReport.ClOrdId))
        {
            return;
        }

        var orderStatus = (OrderStatus)executionReport.OrderStatusId;
        if (orderStatus is OrderStatus.New
            or OrderStatus.Filled
            or OrderStatus.PartiallyFilled
            or OrderStatus.Canceled)
        {
            stagedOrdersByClOrdId.Remove(executionReport.ClOrdId);
        }
    }

    private async Task SendOrderStatusRequestsForHangingOrdersAsync(CancellationToken cancellationToken)
    {
        var utcNow = utcNowFactory();
        var hangingOrders = stagedOrdersByClOrdId.Values
            .Where(order => utcNow - order.StagedDateUtc > hangingThreshold)
            .ToArray();

        foreach (var hangingOrder in hangingOrders)
        {
            await sendOrderStatusRequest(
                new OrderStatusRequest(
                    hangingOrder.ClOrdId,
                    hangingOrder.OrderSideId),
                cancellationToken);
        }
    }
}
