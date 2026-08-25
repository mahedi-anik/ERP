import { ActionGroupFilterModel } from './action-group-filter-model';
import { Subscription } from 'rxjs';
import { Component, OnInit, Input, Output, EventEmitter, ChangeDetectionStrategy, ChangeDetectorRef, OnDestroy } from '@angular/core';
import { WorkFlowTranService } from './wf-control.service';
import { WFAction, WFTransactionModel, WorkFlowTransactionDTO } from './wf-control.model';
import { isNullOrEmpty } from '../../helpers/string-helper';

@Component({
	selector: 'kt-wf-control',
	templateUrl: './wf-control.component.html',
	styleUrls: ['./wf-control.component.scss'],
	changeDetection: ChangeDetectionStrategy.Default
})
export class WFControlComponent implements OnInit, OnDestroy {
	// customForm: FormGroup;
	isInitialized = false;
	allWFActions: WFAction[];
	wfActions: WFAction[];
	requestModel: WFTransactionModel;
	moduleId: string;
	subscriptions: Subscription[] = [];
	wfTranHistory: WorkFlowTransactionDTO[] = [];
	option = '';

	get ModuleId() {
		return this.moduleId;
	}
	@Input()
	set ModuleId(value: string) {
		this.moduleId = value;
		this.initialize();
	}
	@Input() SubModuleId: string;
	sourceId: string;
	get SourceId(): string {
		return this.sourceId;
	}
	@Input()
	set SourceId(value: string) {
		this.sourceId = value;
		this.initialize();
	}
	currentStatus: string;
	get CurrentStatus(): string {
		return this.currentStatus;
	}
	@Input()
	set CurrentStatus(value: string) {
		this.currentStatus = value;
		this.initialize();
	}
	actionGroupFilter: ActionGroupFilterModel;
	get ActionGroupFilter() {
		return this.actionGroupFilter;
	}
	@Input()
	set ActionGroupFilter(value: ActionGroupFilterModel) {
		this.actionGroupFilter = value;
		this.initialize();
	}
	@Output('WFActionClicked') WFActionClicked = new EventEmitter<WFAction>();
	@Output('WFComponentLoaded') WFComponentLoaded = new EventEmitter<boolean>();

	constructor(
		// private builder: FormBuilder,
		private wfTranService: WorkFlowTranService,
		private cd: ChangeDetectorRef
	) { }

	ngOnInit() {
		this.isInitialized = true;
		this.initialize();
	}

	initialize() {
		// && !isNullOrEmpty(this.SourceId) && this.ActionGroupFilter != null
		if (this.isInitialized && !isNullOrEmpty(this.ModuleId) && !isNullOrEmpty(this.CurrentStatus)) {
			this.requestModel = new WFTransactionModel();
			this.requestModel.ModuleId = this.ModuleId;
			this.requestModel.SubModuleId = this.SubModuleId;
			this.requestModel.SourceId = this.SourceId;
			this.requestModel.CurrentStatus = this.CurrentStatus;
			// this.requestModel.CurrentStatusId = this.CurrentStatusId;
			this.requestModel.Filter = this.ActionGroupFilter;

			this.subscriptions.push(
				this.wfTranService.getWFTranForCurrentUser(this.requestModel)
					.subscribe(
						response => {
							let res = response.Result;
							this.allWFActions = res && res.WFActions && res.WFActions.length > 0 ? res.WFActions : [];
							this.wfTranHistory = res && res.WFTranHistory && res.WFTranHistory.length > 0 ? res.WFTranHistory : [];
							//this.isInitialized = true;
							this.WFComponentLoaded.emit(this.isInitialized);
							//this.cd.detectChanges();
						}
					));
		}
	}

	finalizeWFComponent(wfActions: WFAction[]) {
		this.wfActions = wfActions;
		this.cd.detectChanges();
	}

	actionClicked(wfAction: WFAction) {
		this.WFActionClicked.emit(wfAction);
	}

	ngOnDestroy() {
		this.subscriptions.forEach(
			subscription => { subscription.unsubscribe(); }
		);
	}
}
