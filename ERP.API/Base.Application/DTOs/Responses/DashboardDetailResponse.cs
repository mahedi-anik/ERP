using Base.Application.DTOs.Bases;

namespace Base.Application.DTOs.Responses;

public class DashboardDetailResponse : EntityBaseResponse
{
    public string DashboardId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Field { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;
}
