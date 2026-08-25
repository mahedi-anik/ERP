using Base.Domain.Entities.System;
using Base.Domain.Entities.Workflows;
using Base.Domain.Enums;
using Base.Shared.Constants;

namespace Application.DataModel.SeeDatas;

public static class SeedDataWorkFlow
{
    public static List<ActionGroup> ActionGroups
    {
        get
        {
            return
            [
                new ActionGroup()
                {
                    Id = SeedDataConstants.ActionGroup_UserRole,
                    Name = "User Role group",
                    EntityType = ApprovalEntityType.Role,
                    Entities = string.Join(",", [SeedDataConstants.RoleId_FriendsZone_User]),
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                },
                new ActionGroup()
                {
                    Id = SeedDataConstants.ActionGroup_AdminRole,
                    Name = "Admin Role group",
                    EntityType = ApprovalEntityType.Role,
                    Entities = string.Join(",", [SeedDataConstants.RoleId_FriendsZone_Admin]),
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                },
            ];
        }
    }

    public static List<HierarchyNode> HierarchyNodes
    {
        get
        {
            return
            [
                new HierarchyNode
                {
                    Id = SeedDataConstants.HierarchyNode_Admin,
                    Name = "Admin",
                    HierarchyGroup = HierarchyGroupEnum.DEPOSIT_APPROVAL,
                    OrganizationId = null,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                },
                new HierarchyNode
                {
                    Id = SeedDataConstants.HierarchyNode_User,
                    Name = "User",
                    HierarchyGroup = HierarchyGroupEnum.DEPOSIT_APPROVAL,
                    ParentId = SeedDataConstants.HierarchyNode_Admin,
                    OrganizationId = null,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                },
            ];
        }
    }

    public static List<ApprovalHierarchy> ApprovalHierarchies
    {
        get
        {
            return
            [
                new ApprovalHierarchy
                {
                    Id = SeedDataConstants.ApprovalHierarchy_AdminGroup2,
                    NodeId = SeedDataConstants.HierarchyNode_Admin,
                    EntityType = ApprovalEntityType.Role,
                    EntityId = SeedDataConstants.RoleId_FriendsZone_Admin,
                    OrganizationId = null,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                },
                new ApprovalHierarchy
                {
                    Id = SeedDataConstants.ApprovalHierarchy_UserGroup2,
                    NodeId = SeedDataConstants.HierarchyNode_User,
                    EntityType = ApprovalEntityType.Role,
                    EntityId = SeedDataConstants.RoleId_FriendsZone_User,
                    OrganizationId = null,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                },
                //new ApprovalHierarchy
                //{
                //    Id = 2,
                //    NodeId = (int)NodeTypeEnum.PartnerManagement_TeamLeader,
                //    EntityType = ApprovalEntityType.Role,
                //    EntityId = Constants.Btrac_PartnerManagementTeamLeader_RoleId,
                //    ReferenceId = "2",
                //},
            ];
        }
    }

    public static List<WorkFlowStatus> WorkFlowStatus
    {
        get
        {
            return
            [
                new WorkFlowStatus
                {
                    Id = "2",
                    Name = "Initiated",
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                },
                new WorkFlowStatus
                {
                    Id = "3",
                    Name = "Authorized",
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                },
                new WorkFlowStatus
                {
                    Id = "1",
                    Name = "Draft",
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                },
                new WorkFlowStatus
                {
                    Id = "4",
                    Name = "Approved",
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                },
                new WorkFlowStatus
                {
                    Id = "5",
                    Name = "Returned",
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                },
            ];
        }
    }

    public static List<WorkFlow> WorkFlows
    {
        get
        {
            return
            [
                //new WorkFlow
                //{
                //    Id = "1",
                //    Name = "Deposit approval path",
                //    ModuleId = ModuleConstants.Module_Transactions_Deposit,
                //    IsActive = true,
                //    OrganizationId = null,
                //    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                //    CreatedDate = SeedDataConstants.SystemStartDate,
                //},
                //new WorkFlow
                //{
                //    Id = "2",
                //    Name = "Adjustment approval path",
                //    ModuleId = ModuleConstants.Module_Transactions_Adjustment,
                //    IsActive = true,
                //    OrganizationId = null,
                //    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                //    CreatedDate = SeedDataConstants.SystemStartDate,
                //},
            ];
        }
    }

    public static List<WorkFlowStep> WorkFlowSteps
    {
        get
        {
            return
            [
                //new WorkFlowStep
                //{
                //    Id = "1",
                //    Name = "Initiate step",
                //    StepNo = 1,
                //    WorkFlowId = "1",
                //    ActorType = ActorTypeEnum.ApprovalHierarchy,
                //    ActorTypeId = SeedDataConstants.HierarchyNode_User,
                //    ActionPendingToType = ActionPendingToTypeEnum.WFStep,
                //},
                //new WorkFlowStep
                //{
                //    Id = "2",
                //    Name = "Approval step",
                //    StepNo = 2,
                //    WorkFlowId = "1",
                //    ActorType = ActorTypeEnum.ApprovalHierarchy,
                //    ActorTypeId = SeedDataConstants.HierarchyNode_Admin,
                //    ActionPendingToType = ActionPendingToTypeEnum.WFStep,
                //},
                //new WorkFlowStep
                //{
                //    Id = "3",
                //    Name = "Initiate step",
                //    StepNo = 1,
                //    WorkFlowId = "2",
                //    ActorType = ActorTypeEnum.ApprovalHierarchy,
                //    ActorTypeId = SeedDataConstants.HierarchyNode_User,
                //    ActionPendingToType = ActionPendingToTypeEnum.WFStep,
                //},
                //new WorkFlowStep
                //{
                //    Id = "4",
                //    Name = "Approval step",
                //    StepNo = 2,
                //    WorkFlowId = "2",
                //    ActorType = ActorTypeEnum.ApprovalHierarchy,
                //    ActorTypeId = SeedDataConstants.HierarchyNode_Admin,
                //    ActionPendingToType = ActionPendingToTypeEnum.WFStep,
                //},
            ];
        }
    }

    public static List<WorkFlowAction> WorkFlowActions
    {
        get
        {
            return
            [
                //new WorkFlowAction
                //{
                //    Id = "1",
                //    Name = "Submit",
                //    WorkFlowId = "1",
                //    WorkFlowStepId = "1",
                //    PreStatusId = "1",
                //    PostStatusId = "2",
                //    TranDirection = TransactionDirectionEnum.Forward,
                //    ConfirmationMessage = string.Format(
                //        "Are you sure to {0} the Deposit?",
                //        "submit"
                //    ),
                //    SuccessMessage = string.Format("Deposit {0} successfully", "submitted"),
                //},
                //new WorkFlowAction
                //{
                //    Id = "2",
                //    Name = "Approve",
                //    WorkFlowId = "1",
                //    WorkFlowStepId = "2",
                //    PreStatusId = "2",
                //    PostStatusId = "4",
                //    TranDirection = TransactionDirectionEnum.Forward,
                //    ConfirmationMessage = string.Format(
                //        "Are you sure to {0} the Deposit?",
                //        "approve"
                //    ),
                //    SuccessMessage = string.Format("Deposit {0} successfully", "approved"),
                //},
                //new WorkFlowAction
                //{
                //    Id = "3",
                //    Name = "Return",
                //    WorkFlowId = "1",
                //    WorkFlowStepId = "2",
                //    PreStatusId = "2",
                //    PostStatusId = "5",
                //    TranDirection = TransactionDirectionEnum.Reverse,
                //    ReturnToType = WFReturnToTypeEnum.ReturnToInitiator,
                //    ConfirmationMessage = string.Format(
                //        "Are you sure to {0} the Deposit?",
                //        "return"
                //    ),
                //    SuccessMessage = string.Format("Deposit {0} successfully", "returned"),
                //},
                //new WorkFlowAction
                //{
                //    Id = "4",
                //    Name = "Submit",
                //    WorkFlowId = "2",
                //    WorkFlowStepId = "3",
                //    PreStatusId = "1",
                //    PostStatusId = "2",
                //    TranDirection = TransactionDirectionEnum.Forward,
                //    ConfirmationMessage = string.Format(
                //        "Are you sure to {0} the Adjustment?",
                //        "submit"
                //    ),
                //    SuccessMessage = string.Format("Adjustment {0} successfully", "submitted"),
                //},
                //new WorkFlowAction
                //{
                //    Id = "5",
                //    Name = "Approve",
                //    WorkFlowId = "2",
                //    WorkFlowStepId = "4",
                //    PreStatusId = "2",
                //    PostStatusId = "4",
                //    TranDirection = TransactionDirectionEnum.Forward,
                //    ConfirmationMessage = string.Format(
                //        "Are you sure to {0} the Adjustment?",
                //        "approve"
                //    ),
                //    SuccessMessage = string.Format("Adjustment {0} successfully", "approved"),
                //},
                //new WorkFlowAction
                //{
                //    Id = "6",
                //    Name = "Return",
                //    WorkFlowId = "2",
                //    WorkFlowStepId = "4",
                //    PreStatusId = "2",
                //    PostStatusId = "5",
                //    TranDirection = TransactionDirectionEnum.Reverse,
                //    ReturnToType = WFReturnToTypeEnum.ReturnToInitiator,
                //    ConfirmationMessage = string.Format(
                //        "Are you sure to {0} the Adjustment?",
                //        "return"
                //    ),
                //    SuccessMessage = string.Format("Adjustment {0} successfully", "returned"),
                //},
            ];
        }
    }
}
