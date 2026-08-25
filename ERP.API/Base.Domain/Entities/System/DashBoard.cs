using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.System;

public class Dashboard : OrganizationalEntityBase
{
    public int YearMonth { get; set; }

    public virtual ICollection<DashboardDetail> DashBoardDetails { get; set; } = [];
}
