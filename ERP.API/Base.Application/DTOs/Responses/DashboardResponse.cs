using Base.Application.DTOs.Bases;

namespace Base.Application.DTOs.Responses;

public class DashboardResponse : OrganizationalEntityResponse
{
    public int YearMonth { get; set; }

    public DashboardDetailResponse[] DashBoardDetails { get; set; } = [];
}
