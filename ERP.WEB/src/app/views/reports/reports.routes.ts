import { Routes } from '@angular/router';

export const REPORTS_ROUTES: Routes = [
    {
        path: 'inventory-reports',
        loadComponent: () => import('./inventory-reports/inventory-reports').then(m => m.InventoryReports)
    },
    {
        path: 'accounts-reports',
        loadComponent: () => import('./accounts-reports/accounts-reports').then(m => m.AccountsReports)
    }
];