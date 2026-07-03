using PinPredict.Oms.Application.Common.Commands;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;

namespace PinPredict.Oms.Application.Commands;

public sealed record ProcessExecutionReportCommand(
    ExecutionReport ExecutionReport) : BaseCommand<ProcessExecutionReportResponse>;
