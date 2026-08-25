using Newtonsoft.Json.Serialization;

public class OriginalCasePropertyNamesContractResolver : DefaultContractResolver
{
    protected override string ResolvePropertyName(string propertyName)
    {
        return propertyName;
    }
}