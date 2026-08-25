import { Injectable } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { Module, ModuleSearchOption } from '../types/module.model';
import { ModuleResponse } from '../../../core/models/module.response';
import { QueryRecordsResponse } from '@core/models/query-response';

@Injectable({
    providedIn: 'root'
})
export class ModuleService {
    constructor(
        private http: ApiService
    ) {

    }

    getAvailableModules(searchOption: ModuleSearchOption) {
        return this.http.get<QueryRecordsResponse<ModuleResponse>>('AppModule/GetAvailableModules', searchOption);
    }

    getAppModule(id: string) {
        return this.http.get<any>(`AppModule/GetAppModule`, { roleId: id });
    }

    // addNewAppModule(data: any) {
    //   return this.http.post('AppModule/AddNewAppModule', data);
    // }

    // updateAppModule(data: AppModule) {
    //   return this.http.put(`AppModule/UpdateAppModule`, data);
    // }

    // deleteAppModule(id: string) {
    //   return this.http.put(`AppModule/deleteAppModule`, {id});
    // }
}
