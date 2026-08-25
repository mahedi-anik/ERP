using Newtonsoft.Json;

namespace Base.Shared;

public class ErrorDetails
{
    public int StatusCode { get; set; }
    public string Message { get; set; }
    public string Trace { get; set; }
    public bool IsUnhandled { get; set; } = false;
    public override string ToString() => JsonConvert.SerializeObject(this);
}
