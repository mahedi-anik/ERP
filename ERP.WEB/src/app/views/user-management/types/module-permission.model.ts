import { ModuleResponse } from "../../../core/models/module.response";

export class ModulePermission extends ModuleResponse {
  HasAddPermission: boolean = true;
  AllowedToAdd: boolean = false;
  HasEditPermission: boolean = true;
  AllowedToEdit: boolean = false;
  HasDeletePermission: boolean = true;
  AllowedToDelete: boolean = false;
  AdditionalAvailableFeatures: string[] = [];
  AdditionalSelectedFeatures: string[] = [];
}
