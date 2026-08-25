import {Routes} from '@angular/router';
import {Tabler} from '@/app/views/apps/icons/tabler/tabler';
import {Lucide} from '@/app/views/apps/icons/lucide/lucide';
import {Flags} from '@/app/views/apps/icons/flags/flags';

export const ICONS_ROUTES: Routes = [
    {
        path: 'tabler',
        component: Tabler,
        data: {title: "Tabler Icons"},
    },
    {
        path: 'lucide',
        component: Lucide,
        data: {title: "Lucide Icons"},
    },
    {
        path: 'flags',
        component: Flags,
        data: {title: "Flag Icons"},
    },
]
