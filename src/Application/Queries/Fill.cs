namespace PinPredict.Oms.Application.Queries;

public sealed record Fill(
    decimal FillPx,
    decimal FillQty,
    string ExecutionReportId);
