import { Routes } from '@angular/router';
import { AccountsHeadTypeList } from './components/accounts-head-type/accounts-head-type-list/accounts-head-type-list';
import { AccountsHeadTypeView } from './components/accounts-head-type/accounts-head-type-view/accounts-head-type-view';
import { AccountsSubHeadTypeList } from './components/accounts-sub-head-type/accounts-sub-head-type-list/accounts-sub-head-type-list';
import { AccountsSubHeadTypeView } from './components/accounts-sub-head-type/accounts-sub-head-type-view/accounts-sub-head-type-view';
import { FinancialYearList } from './components/financial-year/financial-year-list/financial-year-list';
import { FinancialYearView } from './components/financial-year/financial-year-view/financial-year-view';
import { TransactionHeadList } from './components/transaction-head/transaction-head-list/transaction-head-list';
import { TransactionHeadView } from './components/transaction-head/transaction-head-view/transaction-head-view';

export const ACCOUNTING_ROUTES: Routes = [
    { path: '', redirectTo: 'accounts-head-type', pathMatch: 'full' },
    {
        path: 'accounts-head-type',
        children: [
            { path: '', component: AccountsHeadTypeList },
            { path: 'new', component: AccountsHeadTypeView },
            { path: ':id/edit', component: AccountsHeadTypeView },
            { path: ':id', component: AccountsHeadTypeView },
        ],
    },
    {
        path: 'accounts-sub-head-type',
        children: [
            { path: '', component: AccountsSubHeadTypeList },
            { path: 'new', component: AccountsSubHeadTypeView },
            { path: ':id/edit', component: AccountsSubHeadTypeView },
            { path: ':id', component: AccountsSubHeadTypeView },
        ],
    },
    {
        path: 'financial-year',
        children: [
            { path: '', component: FinancialYearList },
            { path: 'new', component: FinancialYearView },
            { path: ':id/edit', component: FinancialYearView },
            { path: ':id', component: FinancialYearView },
        ],
    },
    {
        path: 'transaction-head',
        children: [
            { path: '', component: TransactionHeadList },
            { path: 'new', component: TransactionHeadView },
            { path: ':id/edit', component: TransactionHeadView },
            { path: ':id', component: TransactionHeadView },
        ],
    },
];