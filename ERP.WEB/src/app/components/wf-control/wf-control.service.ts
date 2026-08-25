import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { WFTransactionModel, WFResponseModel, WorkFlowTransactionDTO } from './wf-control.model';
import { ApiService } from 'src/app/core/services/api.service';
import { QueryRecordResponse } from '../../models/query-response';

const API_URL = 'workflow';
const API_URL_GetWFTranHistory = 'workflow/GetWFTranHistory';
const API_URL_GETWfStatus = 'WorkFlow/GetWFStatuses';

@Injectable()
export class WorkFlowTranService {
	constructor(private httpApiCallerService: ApiService) { }

	getWFStatuses(moduleId?: number, subModuleId?: number) {
		const payload = {} as any;
		if (moduleId)
			payload.moduleId = moduleId;
		if (subModuleId)
			payload.subModuleId = subModuleId;

		return this.httpApiCallerService.get<any>(API_URL_GETWfStatus, payload);
	}

	getWFTranForCurrentUser(reqestData: WFTransactionModel): Observable<QueryRecordResponse<WFResponseModel>> {
		return this.httpApiCallerService.post(API_URL + `/getwftranforcurrentuser`, reqestData);
	}

	getWFTranHistory(moduleid: number, sourceid: number): Observable<WorkFlowTransactionDTO[]> {
		return this.httpApiCallerService.get<any>(API_URL_GetWFTranHistory, { moduleid, sourceid });
	}
}
