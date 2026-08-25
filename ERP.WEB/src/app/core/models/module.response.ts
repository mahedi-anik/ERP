import { ModuleTypeEnum } from "./enums";

export class ModuleResponse {
  ModuleId: string = '';
  ModuleType?: ModuleTypeEnum;
  Title: string = '';
  Path: string = '';
  ParentModuleId?: string;
  Icon: string = '';
  IconType?: string;
  IsMenuItem: boolean = false;
  Class: string = '';
  GroupTitle: boolean = false;
  Badge: string = '';
  BadgeClass: string = '';
  Order: number = 0;
  ChildModules: ModuleResponse[] = [];
  Features: string[] = [];
}
