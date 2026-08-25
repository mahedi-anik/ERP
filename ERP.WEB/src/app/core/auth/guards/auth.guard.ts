import { inject } from '@angular/core';
import { CanActivateChildFn, CanActivateFn, Router } from '@angular/router';
import { of, switchMap, catchError, map, first } from 'rxjs';
import { AuthService } from '../../services/auth.service';

export const AuthGuard: CanActivateFn | CanActivateChildFn = (route, state) => {
    const router: Router = inject(Router);
    const authService = inject(AuthService);

    // Check the authentication status
    return authService
        .isAuthenticated$()
        .pipe(
            switchMap((authenticated) => {
                // If the user is not authenticated...
                if (!authenticated) {
                    // Redirect to the sign-in page with a redirectUrl param
                    const redirectURL = state.url === '/sign-out' ? '' : `redirectURL=${state.url}`;
                    const urlTree = router.parseUrl(`auth/sign-in?${redirectURL}`);

                    return of(urlTree);
                }

                // Check if user data is already loaded
                return authService.currentUser$
                    .pipe(
                        first(),
                        switchMap((user) => {
                            // If user data is already loaded, allow access
                            if (user) {
                                return of(true);
                            }

                            // If not loaded, load the logged-in user data
                            return authService.getLoggedInUser()
                                .pipe(
                                    map(() => true), // Allow access if getLoggedInUser succeeds
                                    catchError((error) => {
                                        console.error('Failed to load user data:', error);
                                        // Redirect to error page if getLoggedInUser fails
                                        const urlTree = router.parseUrl('/error/500');
                                        return of(urlTree);
                                    })
                                );
                        })
                    );
            }),
        );
};
