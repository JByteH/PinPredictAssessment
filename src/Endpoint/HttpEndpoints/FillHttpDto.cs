using PinPredict.Oms.Application.Queries;

namespace PinPredict.Oms.Endpoint.HttpEndpoints;

public sealed class FillHttpDto
{
    public decimal FillPx { get; set; }

    public decimal FillQty { get; set; }

    public string ExecutionReportId { get; set; } = string.Empty;

    public static FillHttpDto FromFill(Fill fill)
    {
        return new FillHttpDto
        {
            FillPx = fill.FillPx,
            FillQty = fill.FillQty,
            ExecutionReportId = fill.ExecutionReportId
        };
    }
}
