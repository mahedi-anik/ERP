import { Routes } from '@angular/router';
import { MainLayout } from '@layouts/main-layout/main-layout';
import { AuthGuard } from '@core/auth/guards/auth.guard';

export const routes: Routes = [
    {
        path: '',
        component: MainLayout,
        canActivate: [AuthGuard],
        loadChildren: () => import('./views/views.route').then((mod) => mod.VIEWS_ROUTES)
        // children: [
        //     {
        //         path: '',
        //         canActivate: [AuthGuard],
        //         loadChildren: () => import('./views/views.route').then((mod) => mod.VIEWS_ROUTES),
        //     },
        // ],
    },
    {
        path: 'auth',
        loadChildren: () => import('./views/auth/auth.route').then((mod) => mod.AUTH_ROUTES)
    },
    {
        path: 'error',
        loadChildren: () => import('./views/error/error.route').then((mod) => mod.ERROR_PAGES_ROUTES)
    },
    {
        path: '**',
        redirectTo: 'error/404'
    },
];
