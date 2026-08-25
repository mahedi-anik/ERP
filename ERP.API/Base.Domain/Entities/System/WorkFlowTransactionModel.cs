using System.Collections.Generic;
using Base.Domain.Enums;
using Base.Shared.Enums;

namespace Base.Domain.Entities.System;

public class WorkFlowStepPendingToModel
{
    public string WorkFlowStepId { get; set; }

    public string WorkFlowId { get; set; }

    public ActorType ActorType { get; set; }

    public string ActorTypeId { get; set; }

    public string ActorTypeName { get; set; }
}

public class WorkFlowStepModel
{
    public string WorkFlowStepId { get; set; }

    public string WorkFlowId { get; set; }

    public string Name { get; set; }

    public int StepNo { get; set; }

    public ActorType ActorType { get; set; }

    public string ActorTypeId { get; set; }

    public string ActorTypeName { get; set; }

    public ActionPendingToType ActionPendingToType { get; set; }

    public List<WorkFlowStepPendingToModel> PendingToList { get; set; }

    public List<WorkFlowAction> WFActions { get; set; }
}

public class WorkFlowTransactionModel
{
    public string WFTransactionId { get; set; }
    public ModuleTypeEnum ModuleId { get; set; }
    public ModuleTypeEnum SubModuleId { get; set; }
    public string SourceId { get; set; }
    public string WFId { get; set; }
    public string ReferenceId { get; set; }

    public string CurrentStepId { get; set; }
    public string CurrentActionId { get; set; }
    public string CurrentStatusId { get; set; }
    public string CurrentUserId { get; set; }

    public string NextStepId { get; set; }
    public string NextActionId { get; set; }
    public string NextStatusId { get; set; }
    public string NextUserId { get; set; }

    public string ConfirmationMessage { get; set; }
    public string SuccessMessage { get; set; }

    public string SpecialInstruction { get; set; }
    public string RejectReason { get; set; }
    public string Remarks { get; set; }

    public ActionGroupFilterModel Filter { get; set; } = new ActionGroupFilterModel();

    public object[] Variables { get; set; } = { };
}
