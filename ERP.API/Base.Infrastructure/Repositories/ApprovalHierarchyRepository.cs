using System.Data;
using Application.DataModel.Context;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Workflows;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Base.Infrastructure.Repositories;

public class ApprovalHierarchyRepository(ApplicationDbContext dbContext)
    : BaseRepository<ApprovalHierarchy>(dbContext),
        IApprovalHierarchyRepository
{
    public async Task<List<ApprovalHierarchyUsers>> GetApprovalHierarchyUsersAsync(
        string? hierarchyGroup,
        string? heirarchyNodeId,
        string? relativeHeirarchyNodeId,
        string referenceId,
        string currentUserId
    )
    {
        //var approvalHierarchies = await _dbContext.ApprovalHierarchies
        //                                 .Where(ah => ah.NodeId.ToString() == wfStep.ActorTypeId && ah.EntityType == ApprovalEntityType.Role)
        //                                 .Join(
        //                                     _dbContext.UserRoles,
        //                                     ur => ur.EntityId,
        //                                     u => u.RoleId,
        //                                     (ur, u) => new { ApprovalHierarchy = ur, u.UserId }
        //                                 )
        //                                 .Concat(
        //                                     _dbContext.ApprovalHierarchies
        //                                         .Where(ah => ah.NodeId.ToString() == wfStep.ActorTypeId && ah.EntityType == ApprovalEntityType.User)
        //                                         .Select(x => new { ApprovalHierarchy = x, UserId = x.EntityId })
        //                                 )
        //                                 .Where(x => x.UserId == userId)
        //                                 .Select(x => x.ApprovalHierarchy)
        //                                 .ToListAsync();

        var parameters = new[]
        {
            new SqlParameter()
            {
                ParameterName = "@HierarchyGroup",
                Direction = ParameterDirection.Input,
                SqlDbType = SqlDbType.NVarChar,
                Value = hierarchyGroup.GetDBNullOrValue(),
            },
            new SqlParameter()
            {
                ParameterName = "@HierarchyNodeId",
                Direction = ParameterDirection.Input,
                SqlDbType = SqlDbType.NVarChar,
                IsNullable = true,
                Value = heirarchyNodeId.GetDBNullOrValue(),
            },
            new SqlParameter()
            {
                ParameterName = "@RelativeHierarchyNodeId",
                Direction = ParameterDirection.Input,
                SqlDbType = SqlDbType.NVarChar,
                IsNullable = true,
                Value = relativeHeirarchyNodeId.GetDBNullOrValue(),
            },
            new SqlParameter()
            {
                ParameterName = "@ReferenceId",
                Direction = ParameterDirection.Input,
                SqlDbType = SqlDbType.NVarChar,
                IsNullable = true,
                Value = referenceId.GetDBNullOrValue(),
            },
            new SqlParameter()
            {
                ParameterName = "@CurrentUserId",
                Direction = ParameterDirection.Input,
                SqlDbType = SqlDbType.NVarChar,
                IsNullable = true,
                Value = currentUserId.GetDBNullOrValue(),
            },
        };

        var approvalHierarchyUsers = await _dbContext
            .ApprovalHierarchyUsersView.FromSqlRaw(
                "SP_GetWorkFlowStepUsers @HierarchyGroup, @HierarchyNodeId, @RelativeHierarchyNodeId, @ReferenceId, @CurrentUserId",
                parameters
            )
            .ToListAsync();

        return approvalHierarchyUsers;
    }
}
