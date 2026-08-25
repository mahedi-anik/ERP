import { BehaviorSubject, map, Observable, of, tap } from "rxjs";
import { AuthState } from "../auth/auth.state";
import { Injectable } from "@angular/core";
import { Router } from "@angular/router";
import { AuthUtils } from "../auth/auth.utils";
import { TokenResponse } from "../models/token.response";
import { LoggedInUserResponse } from "../models/LoggedInUserResponse";
import { QueryRecordResponse } from "../models/query-response";
import { CurrentUser } from "../models/currentUser";
import { environment } from "@/environments/environment";
import { ApiService } from "@core/services/api.service";

@Injectable({ providedIn: 'root' })
export class AuthService {
    private readonly gid = environment.gid;

    private readonly _authState$ = new BehaviorSubject<AuthState>({
        user: null,
        modules: [],
    });

    readonly authState$ = this._authState$.asObservable();
    readonly currentUser$ = this.authState$.pipe(map(s => s.user));
    readonly userModules$ = this.authState$.pipe(map(s => s.modules));

    constructor(
        private readonly api: ApiService,
        private readonly router: Router
    ) {
        // Remove restoreFromStorage call to avoid loading stale user data
    }

    // -------------------------
    // Public getters
    // -------------------------

    get accessToken(): string | null {
        return localStorage.getItem(this.gid + 'token');
    }

    get currentUser(): CurrentUser | null {
        return this._authState$.value.user ?? null;
    }

    isAuthenticated$(): Observable<boolean> {
        return of(this.accessToken)
            .pipe(
                map(token => !!token && !AuthUtils.isTokenExpired(token, 2))
            );
    }

    // -------------------------
    // Auth Actions
    // -------------------------

    login(username: string, password: string): Observable<TokenResponse> {
        return this.api
            .postFormUrlEncodedData<QueryRecordResponse<TokenResponse>>(
                'user/authenticateToken',
                { username, password }
            )
            .pipe(
                map(res => res.Result),
                tap(tokens => this.persistTokens(tokens))
            );
    }

    getLoggedInUser(): Observable<LoggedInUserResponse> {
        return this.api
            .get<QueryRecordResponse<LoggedInUserResponse>>(
                'user/getLoggedinUser'
            )
            .pipe(
                map(res => res.Result),
                tap(result => this.setAuthState(result))
            );
    }

    refreshToken(): Observable<string> {
        const refreshToken = localStorage.getItem(this.gid + 'rft');

        return this.api
            .post<QueryRecordResponse<TokenResponse>>(
                'user/ValidateToken',
                { RefreshToken: refreshToken }
            )
            .pipe(
                map(res => res.Result),
                tap(tokens => this.persistTokens(tokens)),
                map(tokens => tokens.AccessToken)
            );
    }

    logout(): void {
        this.clearStorage();
        this._authState$.next({ user: null, modules: [] });
        this.router.navigate(['/auth/sign-in']);
    }

    /**
     * Forgot password
     *
     * @param email
     */
    forgotPassword(email: string): Observable<any> {
        return this.api.post('api/auth/forgot-password', email);
    }

    /**
     * Reset password
     *
     * @param password
     */
    resetPassword(password: string): Observable<any> {
        return this.api.post('api/auth/reset-password', password);
    }

    // -------------------------
    // Internal helpers
    // -------------------------

    private setAuthState(result: LoggedInUserResponse): void {
        // Only store user data in memory, not in localStorage for security
        this._authState$.next({
            user: result.User,
            modules: result.UserModules ?? [],
        });
    }

    private persistTokens(tokens: TokenResponse): void {
        localStorage.setItem(this.gid + 'token', tokens.AccessToken);
        localStorage.setItem(this.gid + 'rft', tokens.RefreshToken);
    }

    private clearStorage(): void {
        localStorage.removeItem(this.gid + 'token');
        localStorage.removeItem(this.gid + 'rft');
        // Removed currentUser removal since we no longer store it in localStorage
    }
}
