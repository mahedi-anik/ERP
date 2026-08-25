namespace Base.Application.DTOs.Responses;

public class QueryRecordsResponse<TRecord>
{
    public string RequestUri { get; set; } = string.Empty;

    public ErrorResponse Errors { get; set; } = new ErrorResponse();

    public long Count { get; set; } = 0;

    public TRecord[] Records { get; set; } = new TRecord[] { };

    //public QueryResult<TRecord> Result { get; set; } = new QueryResult<TRecord>();

    public bool IsSuccess => Errors.Errors is null || Errors.Errors.Count() == 0;

    public static QueryRecordsResponse<TRecord> BuildSuccessResponse(
        long count,
        TRecord[] records,
        string requestUri = ""
    )
    {
        return new QueryRecordsResponse<TRecord>()
        {
            RequestUri = requestUri,
            //Result = new QueryResult<TRecord>
            //{
            Count = count,
            Records = records,
            //},
        };
    }

    public static QueryRecordsResponse<TRecord> BuildErrorResponse(
        string requestUri,
        params string[] errors
    )
    {
        return new QueryRecordsResponse<TRecord>()
        {
            RequestUri = requestUri,
            Errors = ErrorResponse.BuildExternalError(errors),
            //Result = new QueryResult<TRecord>
            //{
            Count = 0,
            Records = new TRecord[] { },
            //},
        };
    }
}
