import { Routes } from '@angular/router';
import { SalesOrderList } from './components/sales-order/sales-order-list/sales-order-list';
import { SalesOrderView } from './components/sales-order/sales-order-view/sales-order-view';

export const PRODUCTSALES_ROUTES: Routes = [
    { path: 'sales-order', component: SalesOrderList },
    { path: 'sales-order/new', component: SalesOrderView },
    { path: 'sales-order/add', component: SalesOrderView },
    { path: 'sales-order/:id', component: SalesOrderView },
    { path: 'sales-order/:id/edit', component: SalesOrderView },
];
