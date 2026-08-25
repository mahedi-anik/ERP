import { Routes } from '@angular/router';
import { CustomerCategoryList } from './components/customer-category/customer-category-list/customer-category-list';
import { CustomerCategoryView } from './components/customer-category/customer-category-view/customer-category-view';
import { CustomerList } from './components/customer/customer-list/customer-list';
import { CustomerView } from './components/customer/customer-view/customer-view';

export const CRM_ROUTES: Routes = [
    { path: 'customer-category', component: CustomerCategoryList },
    { path: 'customer-category/view', component: CustomerCategoryView },
    { path: 'customer', component: CustomerList },
    { path: 'customer/new', component: CustomerView },
    { path: 'customer/add', component: CustomerView },
    { path: 'customer/:id', component: CustomerView },
    { path: 'customer/:id/edit', component: CustomerView },
];
