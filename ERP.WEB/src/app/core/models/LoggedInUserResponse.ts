import { CurrentUser } from "./currentUser";
import { ModuleResponse } from "./module.response";

export class LoggedInUserResponse {
    User?: CurrentUser;
    UserModules: ModuleResponse[] = [];
}
