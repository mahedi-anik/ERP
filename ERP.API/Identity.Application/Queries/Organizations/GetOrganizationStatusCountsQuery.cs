using Base.Application.DTOs.Responses;
using Base.Domain.Entities.MasterData;
using MediatR;

namespace Identity.Application.Queries.Organizations;

/// <summary>
/// Returns a list of organization status counts.
/// </summary>
public class GetOrganizationStatusCountsQuery : IRequest<QueryRecordsResponse<FieldCount>>
{
    /// <summary>
    /// Search term that can be configured to be applied on string properties of the entity to return from this query.
    /// </summary>
    public string SearchTerm { get; set; } = string.Empty;

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public bool? IsActive { get; set; }
}