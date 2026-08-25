using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.System;

public class IDGenScheme : AuditableEntityBase
{
    //public string IdSchemeID { get; set; }

    //public string ModuleName
    //{
    //    get { return EnumItem.FromValue(typeof(IDGenModulesEnum), this.ModuleID).FriendlyName; }
    //}
    [Column(TypeName = "varchar(50)")]
    public ModuleTypeEnum ModuleID { get; set; }

    [Column(TypeName = "varchar(50)")]
    public string ObjectID { get; set; } = string.Empty;

    [Column(TypeName = "varchar(50)")]
    public string ItemID { get; set; } = string.Empty;

    [Column(TypeName = "varchar(20)")]
    public string? Prefix { get; set; }

    [Column(TypeName = "varchar(2)")]
    public string? Separator { get; set; }

    [Column(TypeName = "varchar(50)")]
    public string? InheritedObject { get; set; }

    [Column(TypeName = "varchar(50)")]
    public string? InheritedProperty { get; set; }

    //public string InitializePeriodDetail
    //{
    //    get { return EnumItem.FromValue(typeof(IDInitializePeriodEnum), this.InitializePeriod).FriendlyName; }
    //}
    [Column(TypeName = "varchar(50)")]
    public IDInitializePeriodEnum InitializePeriod { get; set; }

    [Column(TypeName = "varchar(20)")]
    public string? Postfix { get; set; }

    [Column(TypeName = "varchar(20)")]
    public string SerialFormat { get; set; } = string.Empty;

    public bool NotGenSerialNo { get; set; }

    [Column(TypeName = "varchar(20)")]
    public string? DateFormat { get; set; }

    //public List<IDGenScheme> Items { get; set; }
}
