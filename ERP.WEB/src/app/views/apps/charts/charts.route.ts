import {Routes} from '@angular/router';
import {Apextree} from '@/app/views/apps/charts/apextree/apextree';
import {Apexsankey} from '@/app/views/apps/charts/apexsankey/apexsankey';

export const CHARTS_ROUTES: Routes = [
    {
        path: '',
        loadChildren: () => import('./apex/apex.route').then((mod) => mod.APEXCHARTS_ROUTES)
    },
    {
        path: '',
        loadChildren: () => import('./chartjs/chartjs.route').then((mod) => mod.CHARTJS_ROUTES)
    },
    {
        path:'apextree',
        component:Apextree
    },
    {
        path:'apexsankey',
        component:Apexsankey
    },
]
