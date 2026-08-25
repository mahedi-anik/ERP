import { Routes } from '@angular/router';
import { Area } from './area/area';
import { Bar } from './bar/bar';
import { Bubble } from './bubble/bubble';
import { Candlestick } from './candlestick/candlestick';
import { Column } from './column/column';
import { Heatmap } from './heatmap/heatmap';
import { Line } from './line/line';
import { Mixed } from './mixed/mixed';
import { Timeline } from './timeline/timeline';
import { Boxplot } from './boxplot/boxplot';
import { Treemap } from './treemap/treemap';
import { Pie } from './pie/pie';
import { Radar } from './radar/radar';
import { Radialbar } from './radialbar/radialbar';
import { Scatter } from './scatter/scatter';
import { Polar } from './polar/polar';
import { Sparkline } from './sparkline/sparkline';
import { Funnel } from './funnel/funnel';
import { Range } from './range/range';
import { Slope } from './slope/slope';

export const APEXCHARTS_ROUTES: Routes = [
    {
        path: 'apex/bar',
        component: Bar,
        data: { title: 'Apex Bar Chart' },
    },
    {
        path: 'apex/area',
        component: Area,
        data: { title: 'Apex Area Chart' },
    },
    {
        path: 'apex/bubble',
        component: Bubble,
        data: { title: 'Apex Bubble Chart' },
    },
    {
        path: 'apex/candlestick',
        component: Candlestick,
        data: { title: 'Apex Candlestick Chart' },
    },
    {
        path: 'apex/column',
        component: Column,
        data: { title: 'Apex Column Chart' },
    },
    {
        path: 'apex/heatmap',
        component: Heatmap,
        data: { title: 'Apex Heatmap Chart' },
    },
    {
        path: 'apex/line',
        component: Line,
        data: { title: 'Apex Line Chart' },
    },
    {
        path: 'apex/mixed',
        component: Mixed,
        data: { title: 'Apex Mixed Chart' },
    },
    {
        path: 'apex/timeline',
        component: Timeline,
        data: { title: 'Apex Timeline Chart' },
    },
    {
        path: 'apex/boxplot',
        component: Boxplot,
        data: { title: 'Apex Boxplot Chart' },
    },
    {
        path: 'apex/treemap',
        component: Treemap,
        data: { title: 'Apex Treemap Chart' },
    },
    {
        path: 'apex/pie',
        component: Pie,
        data: { title: 'Apex Pie Chart' },
    },
    {
        path: 'apex/radar',
        component: Radar,
        data: { title: 'Apex Radar Chart' },
    },
    {
        path: 'apex/radialbar',
        component: Radialbar,
        data: { title: 'Apex Radialbar Chart' },
    },

    {
        path: 'apex/scatter',
        component: Scatter,
        data: { title: 'Apex Scatter Chart' },
    },
    {
        path: 'apex/polar-area',
        component: Polar,
        data: { title: 'Apex Polar Area Chart' },
    },
    {
        path: 'apex/sparklines',
        component: Sparkline,
        data: { title: 'Apex Sparklines Chart' },
    },
    {
        path: 'apex/range',
        component: Range,
        data: { title: 'Apex Range Chart' },
    },
    {
        path: 'apex/funnel',
        component: Funnel,
        data: { title: 'Apex Funnel Chart' },
    },
    {
        path: 'apex/slope',
        component: Slope,
        data: { title: 'Apex Slope Chart' },
    },
];
