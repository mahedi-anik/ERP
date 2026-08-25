import { Routes } from '@angular/router';
import { Calendar } from '@/app/views/apps/calendar/calendar';
import { Chat } from '@/app/views/apps/chat/chat';
import { FileManager } from '@/app/views/apps/file-manager/file-manager';
import { Contacts } from '@/app/views/apps/users/contacts/contacts';
import { Roles } from '@/app/views/apps/users/roles/roles';
import { Permissions } from '@/app/views/apps/users/permissions/permissions';
import { Inbox } from '@/app/views/apps/email/inbox/inbox';
import { Details } from '@/app/views/apps/email/details/details';
import { Compose } from '@/app/views/apps/email/compose/compose';
import { EmailTemplates } from '@/app/views/apps/email/email-templates/email-templates';
import { Profile } from '@/app/views/apps/users/profile/profile';
import { RoleDetails } from '@/app/views/apps/users/role-details/role-details';
import { SocialFeed } from '@/app/views/apps/social-feed/social-feed';
import { TicketList } from '@/app/views/apps/support-center/ticket-list/ticket-list';
import { TicketDetails } from '@/app/views/apps/support-center/ticket-details/ticket-details';
import { TicketCreate } from '@/app/views/apps/support-center/ticket-create/ticket-create';
import { ApiKeys } from '@/app/views/apps/api-keys/api-keys';
// import { CRM_ROUTES } from './crm/crm.routes';
// import { ECOMMERCE_ROUTES } from './ecommerce/ecommerce.route';
import { Widgets } from './widgets/widgets';
import { Landing } from './landing/landing';

export const APPS_ROUTES: Routes = [
    {
        path: 'calendar',
        component: Calendar,
        data: { title: "Calendar" },
    },
    {
        path: 'chat',
        component: Chat,
        data: { title: "Chat" },
    },
    {
        path: 'file-manager',
        component: FileManager,
        data: { title: "File Manager" },
    },
    {
        path: 'email/inbox',
        component: Inbox,
        data: { title: "Inbox" },
    },
    {
        path: 'email/detail',
        component: Details,
        data: { title: "Email Details" },
    },
    {
        path: 'email/compose',
        component: Compose,
        data: { title: "Compose Email" },
    },
    {
        path: 'email/templates',
        component: EmailTemplates,
        data: { title: "Email Templates  " },
    },
    {
        path: 'users/contacts',
        component: Contacts,
        data: { title: "Contacts" },
    },
    {
        path: 'users/roles',
        component: Roles,
        data: { title: "User Roles" },
    },
    {
        path: 'users/role-details',
        component: RoleDetails,
        data: { title: "Role Details" },
    },
    {
        path: 'users/profile',
        component: Profile,
        data: { title: "Profile" },
    },
    {
        path: 'users/permissions',
        component: Permissions,
        data: { title: "User Permissions" },
    },
    {
        path: 'social-feed',
        component: SocialFeed,
        data: { title: "Social Feed" },
    },
    {
        path: 'tickets-list',
        component: TicketList,
        data: { title: "Ticket List" },
    },
    {
        path: 'ticket-details',
        component: TicketDetails,
        data: { title: "Ticket Details" },
    },
    {
        path: 'ticket-create',
        component: TicketCreate,
        data: { title: "Ticket Create" },
    },
    {
        path: 'api-keys',
        component: ApiKeys,
        data: { title: "Api Keys" },
    },
    {
        path: 'ecommerce',
        loadChildren: () => import('./ecommerce/ecommerce.route').then((mod) => mod.ECOMMERCE_ROUTES)
    },
    {
        path: 'crm',
        loadChildren: () => import('./crm/crm.routes').then((mod) => mod.CRM_ROUTES)
    },
    {
        path: 'icons',
        loadChildren: () => import('./icons/icons.route').then((mod) => mod.ICONS_ROUTES)
    },
    {
        path: 'widgets',
        component: Widgets,
        data: { title: "Widgets" },
    },
    {
        path: 'charts',
        loadChildren: () => import('./charts/charts.route').then((mod) => mod.CHARTS_ROUTES)
    },
    {
        path: 'invoices',
        loadChildren: () => import('./invoices/invoices.route').then((mod) => mod.INVOICES_ROUTES)
    },
    {
        path: 'pages',
        loadChildren: () => import('./pages/pages.route').then((mod) => mod.PAGES_ROUTES)
    },
    {
        path: '',
        loadChildren: () => import('./other-pages/other-pages.route').then((mod) => mod.OTHER_PAGES_ROUTES)
    },
    {
        path: 'miscellaneous',
        loadChildren: () => import('./miscellaneous/miscellaneous.route').then((mod) => mod.MISCELLANEOUS_ROUTES)
    },
    {
        path: 'landing',
        component: Landing,
        data: { title: 'One page Landing' }
    },
    {
        path: 'forms',
        loadChildren: () => import('./forms/forms.route').then((mod) => mod.FORMS_ROUTES)
    },
    {
        path: '',
        loadChildren: () => import('./tables/tables.route').then((mod) => mod.TABLES_ROUTES)
    },
    {
        path: 'ui',
        loadChildren: () => import('./ui/ui.route').then((mod) => mod.UI_ROUTES)
    },
    {
        path: 'maps',
        loadChildren: () => import('./maps/maps.route').then((mod) => mod.MAPS_ROUTES)
    },
]
