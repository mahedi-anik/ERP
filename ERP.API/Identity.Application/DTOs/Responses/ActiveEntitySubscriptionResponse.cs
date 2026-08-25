namespace Identity.Application.DTOs.Responses;

public class ActiveEntitySubscriptionResponse
{
    public ActiveEntitySubscriptionResponse() { }

    public ActiveEntitySubscriptionResponse(string entityId, bool isPermitted)
    {
        EntityId = entityId;
        IsPermitted = isPermitted;
    }

    public string EntityId { get; set; }

    public bool IsPermitted { get; set; }
}
