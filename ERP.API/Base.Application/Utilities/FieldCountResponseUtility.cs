using Base.Domain.Entities.MasterData;

namespace Base.Application.Utilities;

public static class FieldCountUtility
{
    public static FieldCount[] AddActiveInactiveTotalCounts(int activeCount, int inActiveCount)
    {
        var totalCount = activeCount + inActiveCount;

        var responses = new List<FieldCount>
        {
            new("Active", activeCount),
            new("Inactive", inActiveCount),
            new("Total", totalCount),
        };

        return responses.ToArray();
    }
}
