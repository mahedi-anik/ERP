import { Routes } from '@angular/router';
// import { Widgets } from '@/app/views/apps/widgets/widgets';

export const VIEWS_ROUTES: Routes = [
    { path: '', redirectTo: '/dashboard', pathMatch: 'full' },
    {
        path: '',
        loadChildren: () => import('./dashboards/dashboards.routes').then((mod) => mod.DASHBOARDS_ROUTES)
    },
    {
        path: 'uam',
        loadChildren: () => import('./user-management/user-management.route').then((mod) => mod.UAM_ROUTES)
    },
    {
        path: 'company',
        loadChildren: () => import('./company/company.route').then(m => m.COMPANY_ROUTES)
    },
    {
        path: 'inventory-setup',
        loadChildren: () => import('./inventory-setup/inventory-setup.route').then(m => m.INVENTORYSETUP_ROUTES)
    },
    {
        path: 'product-purchase',
        loadChildren: () => import('./product-purchase/product-purchase.route').then(m => m.PRODUCTPURCHASE_ROUTES)
    },
    {
        path: 'product-sales',
        loadChildren: () => import('./product-sales/product-sales.route').then(m => m.PRODUCTSALES_ROUTES)
    },
    {
        path: 'hrm',
        loadChildren: () => import('./hrm/hrm.route').then(m => m.HRM_ROUTES)
    },
    {
        path: 'crm',
        loadChildren: () => import('./crm/crm.route').then(m => m.CRM_ROUTES)
    },
    {
        path: 'accounting',
        loadChildren: () => import('./accounting/accounting.route').then(m => m.ACCOUNTING_ROUTES)
    },
    {
        path: 'reports',
        loadChildren: () => import('./reports/reports.routes').then(m => m.REPORTS_ROUTES)
    },
    {
        path: 'layouts',
        loadChildren: () => import('./layouts/layout.routes').then((mod) => mod.LAYOUT_ROUTES)
    },
    {
        path: 'apps',
        loadChildren: () => import('./apps/apps.route').then((mod) => mod.APPS_ROUTES)
    },
    // {
    //     path: 'ui',
    //     loadChildren: () => import('./apps/ui/ui.route').then((mod) => mod.UI_ROUTES)
    // },
    // {
    //     path: 'maps',
    //     loadChildren: () => import('./apps/maps/maps.route').then((mod) => mod.MAPS_ROUTES)
    // },
    // {
    //     path: '',
    //     loadChildren: () => import('./tables/tables.route').then((mod) => mod.TABLES_ROUTES)
    // },
    // {
    //     path: 'forms',
    //     loadChildren: () => import('./apps/forms/forms.route').then((mod) => mod.FORMS_ROUTES)
    // },
    // {
    //     path: 'miscellaneous',
    //     loadChildren: () => import('./apps/miscellaneous/miscellaneous.route').then((mod) => mod.MISCELLANEOUS_ROUTES)
    // },
    // {
    //     path: 'pages',
    //     loadChildren: () => import('./pages/pages.route').then((mod) => mod.PAGES_ROUTES)
    // },
    // {
    //     path: '',
    //     loadChildren: () => import('./invoices/invoices.route').then((mod) => mod.INVOICES_ROUTES)
    // },
    // {
    //     path: 'ecommerce',
    //     loadChildren: () => import('./ecommerce/ecommerce.route').then((mod) => mod.ECOMMERCE_ROUTES)
    // },
    // {
    //     path: 'crm',
    //     loadChildren: () => import('./apps/crm/crm.routes').then((mod) => mod.CRM_ROUTES)
    // },
    // {
    //     path: 'icons',
    //     loadChildren: () => import('./icons/icons.route').then((mod) => mod.ICONS_ROUTES)
    // },
    // {
    //     path: 'widgets',
    //     component: Widgets,
    //     data: { title: "Widgets" },
    // },
    // {
    //     path: '',
    //     loadChildren: () => import('./charts/charts.route').then((mod) => mod.CHARTS_ROUTES)
    // },
];
