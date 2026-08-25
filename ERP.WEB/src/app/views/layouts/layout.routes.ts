import {Routes} from '@angular/router';
import {Scrollable} from '@/app/views/layouts/scrollable/scrollable';
import {Compact} from '@/app/views/layouts/compact/compact';
import {Boxed} from '@/app/views/layouts/boxed/boxed';
import {Horizontal} from '@/app/views/layouts/horizontal/horizontal';
import {Preloader} from '@/app/views/layouts/preloader/preloader';

export const LAYOUT_ROUTES: Routes = [
    {
        path: 'scrollable',
        component: Scrollable,
        data: {title: "Scrollable"},
    },
    {
        path: 'compact',
        component: Compact,
        data: {title: "Compact"},
    },
    {
        path: 'boxed',
        component: Boxed,
        data: {title: "Boxed"},
    },
    {
        path: 'horizontal',
        component: Horizontal,
        data: {title: "Horizontal"},
    },
    {
        path: 'preloader',
        component: Preloader,
        data: {title: "Preloader"},
    },
    {
        path: 'sidebars',
        loadChildren: () => import('./sidebars/sidebars.routes').then((mod) => mod.SIDEBARS_ROUTES)
    },
    {
        path: 'topbars',
        loadChildren: () => import('./topbars/topbars.routes').then((mod) => mod.TOPBARS_ROUTES)
    },
    {
        path: 'themes',
        loadChildren: () => import('./theme/theme.route').then((mod) => mod.THEMES_ROUTES)
    },
];
