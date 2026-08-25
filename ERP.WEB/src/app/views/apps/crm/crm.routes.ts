import {Routes} from '@angular/router';
import {Contacts} from '@/app/views/apps/crm/contacts/contacts';
import {Opportunities} from '@/app/views/apps/crm/opportunities/opportunities';
import {Deals} from '@/app/views/apps/crm/deals/deals';
import {Leads} from '@/app/views/apps/crm/leads/leads';
import {Pipeline} from '@/app/views/apps/crm/pipeline/pipeline';
import {Campaign} from '@/app/views/apps/crm/campaign/campaign';
import {Proposals} from '@/app/views/apps/crm/proposals/proposals';
import {Estimations} from '@/app/views/apps/crm/estimations/estimations';
import {Customers} from '@/app/views/apps/crm/customers/customers';
import {Activities} from '@/app/views/apps/crm/activities/activities';


export const CRM_ROUTES: Routes = [
    {
        path: 'contacts',
        component: Contacts,
        data: {title: "Contacts"},
    },
    {
        path: 'opportunities',
        component: Opportunities,
        data: {title: "Opportunities"},
    },
    {
        path: 'deals',
        component: Deals,
        data: {title: "Deals"},
    },
    {
        path: 'leads',
        component: Leads,
        data: {title: "Leads"},
    },
    {
        path: 'pipeline',
        component: Pipeline,
        data: {title: "Pipeline"},
    },
    {
        path: 'campaign',
        component: Campaign,
        data: {title: "Campaign"},
    },
    {
        path: 'proposals',
        component: Proposals,
        data: {title: "Campaign"},
    },
    {
        path: 'estimations',
        component: Estimations,
        data: {title: "Estimations"},
    },
    {
        path: 'customers',
        component: Customers,
        data: {title: "Customers"},
    },
    {
        path: 'activities',
        component: Activities,
        data: {title: "Activities"},
    },

];
