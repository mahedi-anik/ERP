import {Routes} from '@angular/router';
import {Invoices} from '@/app/views/apps/invoices/invoices/invoices';
import {SingleInvoice} from '@/app/views/apps/invoices/single-invoice/single-invoice';
import {NewInvoice} from '@/app/views/apps/invoices/new-invoice/new-invoice';

export const INVOICES_ROUTES: Routes = [
    {
        path: '',
        component: Invoices,
        data: {title: "Invoices"},
    },
    {
        path: 'detail/:id',
        component: SingleInvoice,
        data: {title: "Invoices Single"},
    },
    {
        path: 'new',
        component: NewInvoice,
        data: {title: "New Invoice"},
    },
]
