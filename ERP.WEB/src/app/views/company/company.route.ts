import { Routes } from '@angular/router';
import { CompanyList } from './components/company/company-list/company-list';
import { CompanyView } from './components/company/company-view/company-view';
import { BranchList } from './components/branch/branch-list/branch-list';
import { BranchView } from './components/branch/branch-view/branch-view';

export const COMPANY_ROUTES: Routes = [
    { path: 'company', component: CompanyList },
    { path: 'company/view', component: CompanyView },
    { path: 'branch', component: BranchList },
    { path: 'branch/view', component: BranchView },
];
