namespace Base.Domain.Entities.MasterData;

/// <summary>
/// Represents a generic field count. The field can be any property of any entity.
/// </summary>
public class FieldCount
{
    public FieldCount()
    {

    }

    public FieldCount(string field, int count)
    {
        Field = field;
        Count = count;
    }

    /// <summary>
    /// Name of the field. i.e. Activate 10, Inactive 20 or Users 10, Interests 20 etc.
    /// </summary>
    public string Field { get; set; } = string.Empty;

    /// <summary>
    /// Number of data for the Status.
    /// </summary>
    public int Count { get; set; }
}