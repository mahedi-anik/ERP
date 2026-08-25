import { ApplicationConfig, provideBrowserGlobalErrorListeners, provideZoneChangeDetection } from '@angular/core';
import { provideRouter, withHashLocation } from '@angular/router';
import { provideAnimations } from '@angular/platform-browser/animations';
import { routes } from './app.routes';
import { DecimalPipe } from '@angular/common'
import { provideDaterangepickerLocale } from 'ngx-daterangepicker-bootstrap';
import { provideHttpClient, withFetch } from '@angular/common/http';
import { provideToastr } from 'ngx-toastr';

export const appConfig: ApplicationConfig = {
    providers: [
        DecimalPipe,
        provideZoneChangeDetection({ eventCoalescing: true }),
        provideBrowserGlobalErrorListeners(),
        provideHttpClient(withFetch()),
        provideRouter(routes, withHashLocation()),
        provideAnimations(),
        provideDaterangepickerLocale({
            separator: ' - ',
            cancelLabel: 'Cancel',
        }),
        provideToastr(), // Toastr providers
    ],
};
