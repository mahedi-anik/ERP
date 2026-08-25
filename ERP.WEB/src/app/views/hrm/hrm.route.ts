import { Routes } from '@angular/router';
import { DepartmentList } from './components/department/department-list/department-list';
import { DepartmentView } from './components/department/department-view/department-view';
import { DesignationList } from './components/designation/designation-list/designation-list';
import { DesignationView } from './components/designation/designation-view/designation-view';
import { EmployeeList } from './components/employee/employee-list/employee-list';
import { EmployeeView } from './components/employee/employee-view/employee-view';

export const HRM_ROUTES: Routes = [
    { path: 'department', component: DepartmentList },
    { path: 'department/view', component: DepartmentView },
    { path: 'designation', component: DesignationList },
    { path: 'designation/view', component: DesignationView },
    { path: 'employee', component: EmployeeList },
    { path: 'employee/new', component: EmployeeView },
    { path: 'employee/add', component: EmployeeView },
    { path: 'employee/:id', component: EmployeeView },
    { path: 'employee/:id/edit', component: EmployeeView },
];
