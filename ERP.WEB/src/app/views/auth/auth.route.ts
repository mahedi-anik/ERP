import { Routes } from '@angular/router';
import { SignIn } from './sign-in/sign-in';

export const AUTH_ROUTES: Routes = [
    {
        path: 'sign-in', // path: 'auth/sign-in',
        component: SignIn,
        data: { title: "Sign In" },
    },
    // {
    //     path: 'auth/basic',
    //     loadChildren: () => import('./basic/basic.route').then((mod) => mod.BASIC_ROUTES)
    // },
    // {
    //     path: 'auth/cover',
    //     loadChildren: () => import('./cover/cover.route').then((mod) => mod.COVER_ROUTES)
    // },    
];
