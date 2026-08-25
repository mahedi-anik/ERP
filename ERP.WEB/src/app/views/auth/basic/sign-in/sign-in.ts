import { credits, currentYear } from '@/app/constants';
import { Component, inject, OnInit, signal } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '@core/services/auth.service';
import { ReactiveFormsModule } from '@angular/forms';
import { provideIcons } from '@ng-icons/core';
import { tablerEye, tablerEyeOff } from '@ng-icons/tabler-icons';
import { NgIcon } from '@ng-icons/core';
import { LucideCircleUser, LucideAngularModule, LucideKeyRound, LucideEye, LucideEyeOff } from 'lucide-angular';

@Component({
    selector: 'app-sign-in',
    imports: [RouterLink, ReactiveFormsModule, NgIcon, LucideAngularModule],
    templateUrl: './sign-in.html',
    styles: ``,
    providers: [provideIcons({ tablerEye, tablerEyeOff })],
})
export class SignIn implements OnInit {
    currentYear = currentYear;
    credits = credits;

    LucideCircleUser = LucideCircleUser;
    LucideKeyRound = LucideKeyRound;
    LucideEye = LucideEye;
    LucideEyeOff = LucideEyeOff;

    loading = false;
    showAlert = signal(false);
    alert = signal<{ type: string; message: string } | null>(null);
    showPassword = false;
    signInForm!: UntypedFormGroup;

    // Dependencies
    private router = inject(Router);
    private _authService = inject(AuthService);
    private _activatedRoute = inject(ActivatedRoute);
    private _router = inject(Router);
    private _formBuilder = inject(UntypedFormBuilder);

    /**
     * Constructor
     */
    constructor(

    ) {
    }

    /**
     * On init
     */
    ngOnInit(): void {
        // Create the form
        this.signInForm = this._formBuilder.group({
            userName: ['super.admin', [Validators.required]], //hughes.brian@company.com
            password: ['admin@123', Validators.required], //admin
            rememberMe: [''],
        });
    }

    togglePassword() {
        this.showPassword = !this.showPassword;
    }

    /**
     * Sign in
     */
    signIn(event: Event): void {
        // Return if the form is invalid
        if (this.signInForm.invalid) {
            return;
        }

        // Disable the form
        this.signInForm.disable();

        this.loading = true;

        // Hide the alert
        this.showAlert.set(false);

        var userName = this.signInForm!.get("userName")?.value;
        var password = this.signInForm!.get("password")?.value;

        // Sign in
        this._authService.login(userName, password)
            .subscribe({
                next: () => {
                    this.loading = false;

                    // Set the redirect url.
                    // The '/signed-in-redirect' is a dummy url to catch the request and redirect the user
                    // to the correct page after a successful sign in. This way, that url can be set via
                    // routing file and we don't have to touch here.
                    const redirectURL = this._activatedRoute.snapshot.queryParamMap.get('redirectURL') || '/signed-in-redirect';

                    // Navigate to the redirect url
                    // this._router.navigateByUrl(redirectURL);
                    this._router.navigate([''], { replaceUrl: true });
                },
                error: (response) => {
                    this.loading = false;

                    // Re-enable the form
                    this.signInForm.enable();

                    // Reset the form
                    // this.signInForm.reset();

                    // Set the alert
                    this.alert.set({
                        type: 'error',
                        message: 'Wrong user name or password',
                    });

                    // Show the alert
                    this.showAlert.set(true);
                },
            });
    }
}
