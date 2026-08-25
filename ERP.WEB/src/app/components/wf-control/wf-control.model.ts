import { ActionGroupFilterModel } from './action-group-filter-model';

export class WFTransactionModel {
	ModuleId: string;
	SubModuleId: string;
	SourceId: string;
	WorkFlowId: string;
	CurrentStepId: string;
	CurrentActionId: string;
	CurrentUserId: string;
	CurrentStatus: string;
	// CurrentStatusId: string;
	Filter: ActionGroupFilterModel;
	//NextStepId
	//NextActionId
	NextUserId: string;
	NextStatusId: string;

	ReferenceId: string;
	WorkFlowTransactionId: string;

	SpecialInstruction: string;
	RejectReason: string;
	Remarks: string;
	
	constructor() {
		this.ModuleId = '';
		this.SubModuleId = '';
		this.SourceId = '';
		this.WorkFlowId = '';
		this.CurrentStepId = '';
		this.CurrentActionId = '';
		this.CurrentUserId = '';
		// this.CurrentStatusId = '';
		this.Filter = new ActionGroupFilterModel();
		this.NextUserId = '';
		this.NextStatusId = '';
		this.ReferenceId = '';
		this.WorkFlowTransactionId = '';
	}
}

export class WorkFlowTransactionDTO {
	WorkFlowTransactionId: string;
	ModuleId: string;
	SubmoduleId: string;
	SourceId: string;
	WorkFlowId: string;
	WorkFlowStepId: string;
	WorkFlowActionId: string;
	WorkFlowStatusId: string;
	AssignDate: Date;
	ActorType: ActorTypeEnum;
	ActorTypeId: string;
	ActorTypeName: string;
	ActionDate?: Date;
	WorkFlowTranStatus: WorkFlowTranStatusEnum;
	CycleNo: number;
	// WorkFlowEventId: number;
	SpecialInstruction: string;
	RejectReason: string;
	Remarks: string;
}

//export class WFRequestModel {
//	ModuleId = 0;
//	SubModuleId = 0;
//	SourceId = 0;
//	UserId = 0;
//	CurrentStatusId = -1;
//	Filter: ActionGroupFilterModel;
//}

export class WFResponseModel {
	NextAppUsers: any[];
	WFActions: WFAction[];
	WFTranHistory: WorkFlowTransactionDTO[];
}

export class WFAction {
	Id: string;
	Name: string;
	WorkFlowId: string;
	WorkFlowStepId: string;
	PreCondition: string;
	PreStatusId: string;
	PostCondition: string;
	PostStatusId: string;
	TranDirection: TranDirectionEnum;
	ConfirmationMessage: string;
	SuccessMessage: string;
	constructor() {
		this.Id = '';
		this.Name = '';
		this.WorkFlowId = '';
		this.WorkFlowStepId = '';
		this.PreCondition = '';
		this.PreStatusId = '';
		this.PostCondition = '';
		this.PostStatusId = '';
		this.TranDirection = 1;
		this.ConfirmationMessage = '';
		this.SuccessMessage = '';
	}
}

export class WorkFlowStatus {
	Id: number;
	Name: string;
}

export enum TranDirectionEnum {
	Forward = 1,
	Reverse = 2,
}

export enum ActorTypeEnum {
	Anybody = 0,
	User = 1,
	UserRole = 2,
	ActionGroup = 3,
	Hierarchy = 4,
}

export enum WorkFlowTranStatusEnum {
	Pending = 0,
	Performed = 1,
	OverRided = 2,
}