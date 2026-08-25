import { NgbActiveModal } from "@ng-bootstrap/ng-bootstrap";
import { DynamicFormFieldConfig } from "../dynamic-form/dynamic-form-field.config";
import { FormBuilder, FormGroup } from "@angular/forms";
import { map, Observable, Subscription } from "rxjs";
import { FeatureSubscriptionService } from "src/app/core/services/feature-subscription.service";
import { Injector } from "@angular/core";
import { EntitySubscriptionService } from "src/app/core/services/entity-subscription.service";
import { EntityType } from "@core/models/enums";

export abstract class BaseModalComponent {
    moduleId: string = '';
    entityType?: EntityType;
    form: FormGroup;
    id = '';
    formFields: DynamicFormFieldConfig[] = [];
    updatedValues = {};
    subscriptions: Subscription[] = [];
    submitted = false;
    showEditButton$!: Observable<boolean>;

    protected featureSubscriptionService: FeatureSubscriptionService;
    protected entitySubscriptionService: EntitySubscriptionService;

    constructor(
        public activeModal: NgbActiveModal,
        public _fb: FormBuilder,
        protected injector: Injector
    ) {
        this.form = this._fb.group({});

        this.featureSubscriptionService = this.injector.get(FeatureSubscriptionService);
        this.entitySubscriptionService = this.injector.get(EntitySubscriptionService);
    }

    protected initialize(): void {
        // For Bootstrap modals, we need to get the data from component inputs instead of config
        // This will be handled by child components
        this.loadData();
    }

    /**
 * To be implemented by derived classes.
 */
    abstract loadData(): void;

    hasFeaturePermission(feature: string): boolean {
        return this.featureSubscriptionService.hasFeaturePermission(feature);
    }

    hasButtonPermission(actionName: string): boolean {
        return this.featureSubscriptionService.hasFeaturePermission(this.moduleId + `/${actionName}`);
    }

    hasEntitySubscriptionSetting(): Observable<boolean> {
        return this.entitySubscriptionService.hasEntitySubscription([this.id], this.entityType!);
    }

    close() {
        this.submitted = false;
        this.cleanup();
        this.activeModal.close(false);
    }

    cleanup(): void {
        this.subscriptions.forEach(subscription => subscription.unsubscribe());
        this.subscriptions = [];
    }
}
