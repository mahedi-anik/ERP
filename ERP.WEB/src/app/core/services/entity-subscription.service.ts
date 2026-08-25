import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { map, Observable } from 'rxjs';
import { ActiveEntitySubscriptionResponse } from '../models/entity-subscription.model';
import { QueryRecordsResponse } from '../models/query-response';
import { EntityType } from '@core/models/enums';

@Injectable({
	providedIn: 'root',
})
export class EntitySubscriptionService {

	constructor(
		private readonly apiService: ApiService,
	) { }

	hasEntitySubscription(entityIds: string[], entityType: EntityType): Observable<boolean> {
		return this.apiService.get<QueryRecordsResponse<ActiveEntitySubscriptionResponse>>(
			'EntitySubscriptionSettings/CheckActiveEntitySubscriptionSettings', { entityIds, entityType })
			.pipe(
				map((res) => entityIds.every(e => res.Records.some(f => e == f.EntityId && f.IsPermitted == true))
				));
	}
}
