namespace Base.Application.DTOs.Responses;

public class QueryRecordResponse<TRecord>
{
    public string RequestUri { get; set; } = string.Empty;

    public ErrorResponse Errors { get; set; } = new ErrorResponse();

    public TRecord? Result { get; set; }

    public bool IsSuccess => Errors.Errors is null || Errors.Errors.Length == 0;

    public static QueryRecordResponse<TRecord> BuildSuccessResponse(
        TRecord result,
        string requestUri = ""
    )
    {
        return new QueryRecordResponse<TRecord>() { Result = result, RequestUri = requestUri };
    }

    public static QueryRecordResponse<TRecord> BuildErrorResponse(
        string requestUri,
        params string[] errors
    )
    {
        return new QueryRecordResponse<TRecord>()
        {
            Errors = ErrorResponse.BuildExternalError(errors),
            RequestUri = requestUri,
        };
    }
}
