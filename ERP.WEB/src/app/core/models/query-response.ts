export class QueryRecordsResponse<T> {
  public RequestUri: string = '';
  public Count: number = 0;
  public Records: T[] = [];
  public IsSuccess: boolean = false;
  public Errors: ErrorResponse = new ErrorResponse();
}

export class QueryRecordResponse<T> {
  public RequestUri: string = '';
  public Errors: ErrorResponse = new ErrorResponse();
  public Result: T = {} as T;
  public IsSuccess: boolean = false;
}

export class ErrorResponse {
  public Errors: string[] = [];
}