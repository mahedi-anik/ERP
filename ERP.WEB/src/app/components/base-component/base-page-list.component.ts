import { FormBuilder, FormGroup } from "@angular/forms";
import { DynamicTableColumnConfig } from "../dynamic-form/dynamic-table-column.config";
import { FeatureSubscriptionService } from "src/app/core/services/feature-subscription.service";
import { Injector } from "@angular/core";
import { DynamicFormFieldConfig } from "../dynamic-form/dynamic-form-field.config";
import { EntityType } from "@core/models/enums";

export abstract class BasePageListComponent {
    moduleId: string = '';
    entityType!: EntityType;

    toolBarFilterConfig: DynamicFormFieldConfig[] = [];
    toolbarActionConfig: any[] = [];
    breadscrums: any[] = [];
    form: FormGroup;
    cols: DynamicTableColumnConfig[] = [];
    formFields: DynamicFormFieldConfig[] = [];

    protected fb: FormBuilder;
    protected featureSubscriptionService: FeatureSubscriptionService

    constructor(protected injector: Injector) {
        this.fb = this.injector.get(FormBuilder);
        this.featureSubscriptionService = this.injector.get(FeatureSubscriptionService);

        this.form = this.fb.group({});
    }

    hasFeaturePermission(feature: string): boolean {
        return this.featureSubscriptionService.hasFeaturePermission(feature);
    }

    hasButtonPermission(actionName: string): boolean {
        return this.featureSubscriptionService.hasFeaturePermission(this.moduleId + `/${actionName}`);
    }
}
