using Base.Domain.Entities.Interface;

namespace Base.Domain.Entities.Base;

public class EntityBase : IEntityBase
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    //public TimeStamp TimeStamp { get; set; } = new TimeStamp();

    //public string TenantId { get; set; } = string.Empty;

    //[Key]
    //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    //public virtual int Id { get; set; }

    //[NotMapped]
    //public bool IsNew { get { return Id <= 0; } }
}
