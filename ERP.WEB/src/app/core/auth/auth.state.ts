import { CurrentUser } from "../models/currentUser";

export interface AuthState {
    user?: CurrentUser | null;
    modules: any[]; // UserModules
}
