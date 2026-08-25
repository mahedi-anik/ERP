import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from 'src/app/core/services/api.service';
import { QueryRecordsResponse } from '../../../shared/models/query-response';

@Injectable({
    providedIn: 'root'
})
export class GenericPickerService {
    constructor(
        private http: ApiService) {

    }

    getList(searchOption: any, path: string) {
        return this.http.get<QueryRecordsResponse<any>>(path, searchOption);
    }
}
