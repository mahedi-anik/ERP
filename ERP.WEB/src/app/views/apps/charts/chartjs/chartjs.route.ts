import {Routes} from '@angular/router';
import {AreaCharts} from '@/app/views/apps/charts/chartjs/area-charts/area-charts';
import {LineCharts} from '@/app/views/apps/charts/chartjs/line-charts/line-charts';
import {BarCharts} from '@/app/views/apps/charts/chartjs/bar-charts/bar-charts';
import {OtherCharts} from '@/app/views/apps/charts/chartjs/other-charts/other-charts';

export const CHARTJS_ROUTES: Routes = [
    {
        path: 'chartjs/area',
        component: AreaCharts,
        data: {title: "Area Charts"},
    },
    {
        path: 'chartjs/line',
        component: LineCharts,
        data: {title: "Line Charts"},
    }, {
        path: 'chartjs/bar',
        component: BarCharts,
        data: {title: "Bar Charts"},
    }, {
        path: 'chartjs/other',
        component: OtherCharts,
        data: {title: "Other Charts"},
    },
];
