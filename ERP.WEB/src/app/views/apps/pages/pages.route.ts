import { Routes } from '@angular/router';
import { Faqs } from './faqs/faqs';
import { Pricing } from './pricing/pricing';
import { EmptyPage } from './empty-page/empty-page';
import { Timeline } from './timeline/timeline';
import { SearchResults } from '@/app/views/apps/pages/search-results/search-results';
import { TermsAndConditions } from '@/app/views/apps/pages/terms-and-conditions/terms-and-conditions';
import { Sitemap } from './sitemap/sitemap';

export const PAGES_ROUTES: Routes = [
    {
        path: 'faq',
        component: Faqs,
        data: { title: 'FAQs' },
    },
    {
        path: 'pricing',
        component: Pricing,
        data: { title: 'pricing' },
    },
    {
        path: 'empty-page',
        component: EmptyPage,
        data: { title: 'Empty Page' },
    },
    {
        path: 'timeline',
        component: Timeline,
        data: { title: 'Timeline' },
    },
    {
        path: 'search-results',
        component: SearchResults,
        data: { title: 'Search Results' },
    },
    {
        path: 'terms-and-conditions',
        component: TermsAndConditions,
        data: { title: 'Terms & Conditions' },
    },
    {
        path: 'sitemap',
        component: Sitemap,
        data: { title: 'Sitemap' },
    },
];
