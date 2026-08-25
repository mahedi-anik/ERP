import { DynamicFormFieldConfig } from "../dynamic-form/dynamic-form-field.config";
import { FormBuilder, FormGroup } from "@angular/forms";
import { Location } from '@angular/common';
import { ActivatedRoute } from "@angular/router";
import { Observable, Subscription, combineLatest, map, of } from 'rxjs';
import { FeatureSubscriptionService } from "src/app/core/services/feature-subscription.service";
import { EntitySubscriptionService } from "src/app/core/services/entity-subscription.service";
import { Injector } from "@angular/core";
import { ButtonPermissionType, EntityType } from "@core/models/enums";
import { isNullOrEmpty } from "@/app/utils/string-helper";

/*
import { Location } from '@angular/common';

public override location: Location,
public override activatedRoute: ActivatedRoute,
public override _fb: FormBuilder,

super(location, activatedRoute, _fb);
*/

export abstract class BasePageComponent {
    queryParams: any;
    id = '';
    moduleId: string = '';
    entityType?: EntityType;
    form: FormGroup;
    formFields: DynamicFormFieldConfig[] = [];
    updatedValues = {};
    subscriptions: Subscription[] = [];
    submitted = false;

    showAddButton$!: Observable<boolean>;
    showEditButton$!: Observable<boolean>;

    protected location: Location;
    protected activatedRoute: ActivatedRoute;
    protected fb: FormBuilder;
    protected featureSubscriptionService: FeatureSubscriptionService;
    protected entitySubscriptionService: EntitySubscriptionService;

    constructor(protected injector: Injector) {
        this.location = this.injector.get(Location);
        this.activatedRoute = this.injector.get(ActivatedRoute);
        this.fb = this.injector.get(FormBuilder);
        this.featureSubscriptionService = this.injector.get(FeatureSubscriptionService);
        this.entitySubscriptionService = this.injector.get(EntitySubscriptionService);

        this.form = this.fb.group({});
    }

    /**
     * To be called in the derived class's ngOnInit()
     */
    protected initialize(): void {
        this.subscriptions.push(
            combineLatest([
                this.activatedRoute.data,
                this.activatedRoute.queryParams
            ]).subscribe(
                responses => {
                    const queryParam = responses[1];
                    if (queryParam) { // && queryParam.get('params')
                        try {
                            // const payload = queryParam.get('params');
                            // const params = queryParam['Id']; // payload.split(','); // this.encryptionService.AESDecrypt(payload).split(',');
                            // this.id = params[0];
                            this.queryParams = queryParam;

                            if (!isNullOrEmpty(this.queryParams['Id'])) {
                                this.id = this.queryParams['Id'];
                            }
                        } catch (Error) {
                            this.close();
                        }
                    }
                    this.loadData();
                }
            ));

        this.showAddButton$ = of(this.id === '' && this.hasButtonPermission(ButtonPermissionType.Add));

        this.showEditButton$ = this.hasEntitySubscriptionSetting()
            .pipe(
                map(hasSubscription => {
                    return this.id !== ''
                        && hasSubscription
                        && this.hasButtonPermission(ButtonPermissionType.Edit);
                })
            );
    }

    /**
     * To be implemented by derived classes.
     */
    abstract loadData(): void;

    hasFeaturePermission(featureName: string): boolean {
        return this.featureSubscriptionService.hasFeaturePermission(featureName);
    }

    hasButtonPermission(actionName: string): boolean {
        return this.featureSubscriptionService.hasFeaturePermission(this.moduleId + `/${actionName}`);
    }

    hasEntitySubscriptionSetting(): Observable<boolean> {
        return this.entitySubscriptionService.hasEntitySubscription([this.id], this.entityType!);
    }

    close(res = false): void {
        this.location.back();
    }

    cleanup(): void {
        this.subscriptions.forEach(subscription => subscription.unsubscribe());
    }
}
