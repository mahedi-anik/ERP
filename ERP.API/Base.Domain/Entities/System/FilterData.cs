using Base.Domain.Enums;

namespace Base.Domain.Entities.System;

public class FilterData
{
    public string PropertyName { get; set; }
    public ComparisonTypeEnum ComparisionType { get; set; }
    public FilterConditionType? ConditionType { get; set; } = FilterConditionType.And;
    public string BatchId { get; set; }
    public short Sequence { get; set; }
    public dynamic ValueOne { get; set; }
    public dynamic ValueTwo { get; set; }
}
