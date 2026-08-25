import {Routes} from '@angular/router';
import { Accordions } from './accordions/accordions';
import { Alerts } from './alerts/alerts';
import { Images } from './images/images';
import { Badges } from './badges/badges';
import { Breadcrumb } from './breadcrumb/breadcrumb';
import { Buttons } from './buttons/buttons';
import { Cards } from './cards/cards';
import { Carousel } from './carousel/carousel';
import { Collapse } from './collapse/collapse';
import { Colors } from './colors/colors';
import { Dropdowns } from './dropdowns/dropdowns';
import { Videos } from './videos/videos';
import { GridOptions } from './grid-options/grid-options';
import { Links } from './links/links';
import { ListGroups } from './list-groups/list-groups';
import { Modals } from './modals/modals';
import { Notifications } from './notifications/notifications';
import { Offcanvas } from './offcanvas/offcanvas';
import { Placeholders } from './placeholders/placeholders';
import { Pagination } from './pagination/pagination';
import { Popovers } from './popovers/popovers';
import { Progress } from './progress/progress';
import { Scrollspy } from './scrollspy/scrollspy';
import { Spinners } from './spinners/spinners';
import { Tabs } from './tabs/tabs';
import { Tooltips } from './tooltips/tooltips';
import { Typography } from './typography/typography';
import { Utilities } from './utilities/utilities';


export const UI_ROUTES: Routes = [
    {
        path: 'accordions',
        component: Accordions,
        data: {title: "Accordions"},
    },
    {
        path: 'alerts',
        component: Alerts,
        data: {title: "Alerts"},
    },
    {
        path: 'images',
        component: Images,
        data: {title: "Images"}
    },
    {
        path: 'badges',
        component: Badges,
        data: {title: "Badges"},
    },
    {
        path: 'breadcrumb',
        component: Breadcrumb,
        data: {title: "Breadcrumbs"},
    },
    {
        path: 'buttons',
        component: Buttons,
        data: {title: "Buttons"},
    },
    {
        path: 'cards',
        component: Cards,
        data: {title: "Cards"},
    },
    {
        path: 'carousel',
        component: Carousel,
        data: {title: "Carousels"},
    },
    {
        path: 'collapse',
        component: Collapse,
        data: {title: "Collapse"},
    },
    {
        path: 'colors',
        component: Colors,
        data: {title: "Colors"},
    },
    {
        path: 'dropdowns',
        component: Dropdowns,
        data: {title: "Dropdowns"},
    },
    {
        path: 'videos',
        component: Videos,
        data: {title: "Videos"},
    },
    {
        path: 'grid-options',
        component: GridOptions,
        data: {title: "Grid Options"},
    },
    {
        path: 'links',
        component: Links,
        data: {title: "Links"},
    },
    {
        path: 'list-groups',
        component: ListGroups,
        data: {title: "List Groups"},
    },
    {
        path: 'modals',
        component: Modals,
        data: {title: "Modals"},
    },
    {
        path: 'notifications',
        component: Notifications,
        data: {title: "Notifications"},
    },
    {
        path: 'offcanvas',
        component: Offcanvas,
        data: {title: "Offcanvas"},
    },
    {
        path: 'placeholders',
        component: Placeholders,
        data: {title: "Placeholders"},
    },
    {
        path: 'pagination',
        component: Pagination,
        data: {title: "Pagination"},
    },
    {
        path: 'popovers',
        component: Popovers,
        data: {title: "Popovers"},
    },
    {
        path: 'progress',
        component: Progress,
        data: {title: "Progress"},
    },
    {
        path: 'scrollspy',
        component: Scrollspy,
        data: {title: "Scrollspy"},
    },
    {
        path: 'spinners',
        component: Spinners,
        data: {title: "Spinners"},
    },
    {
        path: 'tabs',
        component: Tabs,
        data: {title: "Tabs"},
    },
    {
        path: 'tooltips',
        component: Tooltips,
        data: {title: "Tooltips"},
    },
    {
        path: 'typography',
        component: Typography,
        data: {title: "Typography"},
    },
    {
        path: 'utilities',
        component: Utilities,
        data: {title: "Utilities"},
    },
];
