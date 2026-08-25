import { MenuItemType } from '@/app/types/menuItemType';
import { UserDropdownItemType } from '@/app/types/userDropdownItemType';
import {
    Castle,
    LucideCalendar, LucideChartBar, LucideChartNoAxesCombined,
    LucideCircleGauge, LucideComponent, LucideDessert,
    LucideEarth, LucideEyeOff, LucideFileBox, LucideFileInput, LucideFingerprint,
    LucideFolderOpenDot, LucideHandshake, LucideHexagon, LucideHousePlug, LucideInbox, LucideKey, LucideLifeBuoy,
    LucideListTree, LucideMapPinned,
    LucideMessageSquareDot, LucideNotebookText, LucidePanelRightClose,
    LucidePanelsRightBottom,
    LucidePanelTop, LucidePencilRuler, LucideProportions, LucideReceiptText, LucideRss,
    LucideShieldAlert, LucideShieldUser, LucideShoppingBag, LucideShoppingCart, LucideSparkles, LucideStore, LucideTable, LucideTable2,
    LucideTableConfig, LucideUsers,
    Package
} from 'lucide-angular';

export const userDropdownItems: UserDropdownItemType[] = [
    {
        label: 'Welcome back!',
        isHeader: true
    },
    {
        label: 'Profile',
        icon: 'tablerUserCircle',
        url: '/uam/user/user-profile'
    },
    {
        label: 'Notifications',
        icon: 'tablerBellRinging',
        url: ''
    },
    {
        label: 'Balance: $985.25',
        icon: 'tablerCreditCard',
        url: '',
    },
    {
        label: 'Account Settings',
        icon: 'tablerSettings2',
        url: ''
    },
    {
        label: 'Support Center',
        icon: 'tablerHeadset',
        url: ''
    },
    {
        isDivider: true
    },
    {
        label: 'Lock Screen',
        icon: 'tablerLock',
        url: '/auth/lock-screen'
    },
    {
        label: 'Log Out',
        icon: 'tablerLogout2',
        url: '',
        class: 'text-danger fw-semibold'
    }
];

export const menuItems: MenuItemType[] = [
    { label: 'Navigation', isTitle: true },
    {
        label: 'Dashboards',
        icon: LucideCircleGauge,
        isCollapsed: true,
        badge: { variant: 'success', text: '02' },
        children: [
            { label: 'Dashboard 1', url: '/dashboard' },
            { label: 'Dashboard 2', url: '/dashboard2' },
        ]
    },
    {
        label: 'User management',
        icon: Castle,
        isCollapsed: true,
        children: [
            { label: 'User', url: '/uam/user' },
            { label: 'Role', url: '/uam/role' },
        ]
    },
    {
        label: 'Company',
        icon: LucidePanelsRightBottom,
        isCollapsed: true,
        children: [
            { label: 'Companies', url: '/company/company' },
            { label: 'Branches', url: '/company/branch' },
        ]
    },
    {
        label: 'Inventory Setup',
        icon: Package,
        isCollapsed: true,
        children: [
            { label: 'UOM', url: '/inventory-setup/uom' },
            { label: 'Product Brand', url: '/inventory-setup/product-brand' },
            { label: 'Product Category', url: '/inventory-setup/product-category' },
            { label: 'Product', url: '/inventory-setup/product' },
        ]
    },
    {
        label: 'Product Purchase',
        icon: LucideShoppingBag,
        isCollapsed: true,
        children: [
            { label: 'Warehouse', url: '/product-purchase/warehouse' },
            { label: 'Supplier', url: '/product-purchase/supplier' },
            { label: 'Purchase Order', url: '/product-purchase/purchase-order' },
        ]
    },
    {
        label: 'Product Sales',
        icon: LucideShoppingCart,
        isCollapsed: true,
        children: [
            { label: 'Sales Order', url: '/product-sales/sales-order' },
        ]
    },
    {
        label: 'HRM',
        icon: LucideUsers,
        isCollapsed: true,
        children: [
            { label: 'Departments', url: '/hrm/department' },
            { label: 'Designations', url: '/hrm/designation' },
            { label: 'Employees', url: '/hrm/employee' },
        ]
    },
    {
        label: 'CRM',
        icon: LucideHandshake,
        isCollapsed: true,
        children: [
            { label: 'Customer Categories', url: '/crm/customer-category' },
            { label: 'Customers', url: '/crm/customer' },
        ]
    },
    {
        label: 'Accounting',
        icon: LucideChartBar,
        isCollapsed: true,
        children: [
            { label: 'Accounts Head Types', url: '/accounting/accounts-head-type' },
            { label: 'Accounts Sub Head Types', url: '/accounting/accounts-sub-head-type' },
            { label: 'Financial Years', url: '/accounting/financial-year' },
            { label: 'Transaction Heads', url: '/accounting/transaction-head' },
        ]
    },
    {
        label: 'Reports',
        icon: LucideListTree,
        isCollapsed: true,
        children: [
            { label: 'Inventory Reports', url: '/reports/inventory-reports' },
            { label: 'Accounts Reports', url: '/reports/accounts-reports' },
        ]
    },
];

export const verticalMenuItems: MenuItemType[] = [
    { label: 'Apps', isTitle: true },
    {
        label: 'Landing Page',
        icon: LucideEarth,
        url: '/apps/landing',
    },
    {
        label: 'Chat',
        icon: LucideMessageSquareDot,
        url: '/apps/chat',
    },
    {
        label: 'Calendar',
        icon: LucideCalendar,
        url: '/apps/calendar',
    },
    {
        label: 'File Manager',
        icon: LucideFolderOpenDot,
        url: '/apps/file-manager',
    },
    {
        label: 'Ecommerce',
        icon: LucideShoppingBag,
        isCollapsed: true,
        children: [
            {
                label: 'Products',
                isCollapsed: true,
                children: [
                    { label: 'Listing', url: '/apps/ecommerce/products' },
                    { label: 'Products Grid', url: '/apps/ecommerce/products/grid' },
                    { label: 'Product Details', url: '/apps/ecommerce/products/WB-10245' },
                    { label: 'Add Product', url: '/apps/ecommerce/products/add' },
                ]
            },
            { label: 'Categories', url: '/apps/ecommerce/categories' },
            {
                label: 'Orders',
                isCollapsed: true,
                children: [
                    { label: 'Orders', url: '/apps/ecommerce/orders' },
                    { label: 'Order Details', url: '/apps/ecommerce/orders/WB20103' },
                ]
            },
            { label: 'Customers', url: '/apps/ecommerce/customers' },
            {
                label: 'Sellers',
                isCollapsed: true,
                children: [
                    { label: 'Sellers', url: '/apps/ecommerce/sellers' },
                    { label: 'Seller Details', url: '/apps/ecommerce/sellers/2' },
                ]
            },
            { label: 'Reviews', url: '/apps/ecommerce/reviews' },

        ]
    },
    {
        label: 'Email',
        icon: LucideInbox,
        badge: {
            text: 'New',
            variant: 'danger',
        },
        isCollapsed: true,
        children: [
            { label: 'Inbox', url: '/apps/email/inbox' },
            { label: 'Details', url: '/apps/email/detail' },
            { label: 'Compose', url: '/apps/email/compose' },
            { label: 'Email Templates', url: '/apps/email/templates' },
        ]
    },
    {
        label: 'CRM',
        icon: LucideHandshake,
        children: [
            { label: 'Contacts', url: '/apps/crm/contacts' },
            { label: 'Opportunities', url: '/apps/crm/opportunities' },
            { label: 'Deals', url: '/apps/crm/deals' },
            { label: 'Leads', url: '/apps/crm/leads' },
            { label: 'Pipeline', url: '/apps/crm/pipeline' },
            { label: 'Campaign', url: '/apps/crm/campaign' },
            { label: 'Proposals', url: '/apps/crm/proposals' },
            { label: 'Estimations', url: '/apps/crm/estimations' },
            { label: 'Customers', url: '/apps/crm/customers' },
            { label: 'Activities', url: '/apps/crm/activities' },
        ],
    },
    {
        label: 'Users',
        icon: LucideUsers,
        isCollapsed: true,
        children: [
            { label: 'Contacts', url: '/apps/users/contacts' },
            { label: 'Profile', url: '/apps/users/profile' },
            { label: 'Roles', url: '/apps/users/roles' },
            { label: 'Role Details', url: '/apps/users/role-details' },
            { label: 'Permissions', url: '/apps/users/permissions' },
        ]
    },

    {
        label: 'Invoice',
        icon: LucideReceiptText,
        isCollapsed: true,
        children: [
            { label: 'Invoices', url: '/apps/invoices' },
            { label: 'New Invoice', url: '/apps/invoices/new' },
            { label: 'Single Invoice', url: '/apps/invoices/detail/INS-0120010' },
        ]
    },
    {
        label: 'Social Feed',
        icon: LucideRss,
        url: '/apps/social-feed'
    },
    {
        label: 'Support Center',
        icon: LucideLifeBuoy,
        children: [
            { label: 'Tickets List', url: '/apps/tickets-list' },
            { label: 'Ticket Details', url: '/apps/ticket-details' },
            { label: 'Ticket Create', url: '/apps/ticket-create' },
        ],
    },
    {
        label: 'Api Keys',
        icon: LucideKey,
        url: '/apps/api-keys'
    },
    { label: 'Custom Pages', isTitle: true },
    {
        label: 'Pages',
        icon: LucideNotebookText,
        isCollapsed: true,
        children: [
            { label: 'FAQ', url: '/apps/pages/faq' },
            { label: 'Pricing', url: '/apps/pages/pricing' },
            { label: 'Empty Page', url: '/apps/pages/empty-page' },
            { label: 'Timeline', url: '/apps/pages/timeline' },
            { label: 'Sitemap', url: '/apps/pages/sitemap' },
            { label: 'Search Results', url: '/apps/pages/search-results' },
            { label: 'Coming Soon', url: '/apps/coming-soon' },
            { label: 'Terms & Conditions', url: '/apps/pages/terms-and-conditions' },
        ]
    },

    {
        label: 'Authentication',
        icon: LucideFingerprint,
        isCollapsed: true,
        children: [
            {
                label: 'Basic',
                isCollapsed: true,
                children: [
                    { label: 'Sign In', url: '/auth/sign-in' },
                    { label: 'Sign Up', url: '/auth/sign-up' },
                    { label: 'Reset Password', url: '/auth/reset-pw' },
                    { label: 'New Password', url: '/auth/new-pw' },
                    { label: 'Two Factor', url: '/auth/two-factor' },
                    { label: 'Lock Screen', url: '/auth/lock-screen' },
                    { label: 'Success Mail', url: '/auth/success-mail' },
                    { label: 'Login with PIN', url: '/auth/login-pin' },
                    { label: 'Delete Account', url: '/auth/delete-account' },
                ]
            },
            {
                label: 'Cover',
                isCollapsed: true,
                children: [
                    { label: 'Sign In', url: '/auth-2/sign-in' },
                    { label: 'Sign Up', url: '/auth-2/sign-up' },
                    { label: 'Reset Password', url: '/auth-2/reset-pw' },
                    { label: 'New Password', url: '/auth-2/new-pw' },
                    { label: 'Two Factor', url: '/auth-2/two-factor' },
                    { label: 'Lock Screen', url: '/auth-2/lock-screen' },
                    { label: 'Success Mail', url: '/auth-2/success-mail' },
                    { label: 'Login with PIN', url: '/auth-2/login-pin' },
                    { label: 'Delete Account', url: '/auth-2/delete-account' },
                ]
            },
        ]
    },
    {
        label: 'Error Pages',
        icon: LucideShieldAlert,
        isCollapsed: true,
        children: [
            { label: '400', url: '/error/400' },
            { label: '401', url: '/error/401' },
            { label: '403', url: '/error/403' },
            { label: '404', url: '/error/404' },
            { label: '408', url: '/error/408' },
            { label: '500', url: '/error/500' },
            { label: 'Maintenance', url: '/apps/maintenance' },
        ]
    },
    { label: 'Layouts', isTitle: true },
    {
        label: 'Layout Options',
        icon: LucideProportions,
        isCollapsed: true,
        children: [
            { label: 'Scrollable', url: '/layouts/scrollable' },
            { label: 'Compact', url: '/layouts/compact' },
            { label: 'Boxed', url: '/layouts/boxed' },
            { label: 'Horizontal', url: '/layouts/horizontal' },
            { label: 'Preloader', url: '/layouts/preloader' },
        ]
    },
    {
        label: 'Sidebars',
        icon: LucidePanelRightClose,
        isCollapsed: true,
        children: [
            { label: 'Light Menu', url: '/layouts/sidebars/light' },
            { label: 'Gradient Menu', url: '/layouts/sidebars/gradient' },
            { label: 'Gray Menu', url: '/layouts/sidebars/gray' },
            { label: 'Image Menu', url: '/layouts/sidebars/image' },
            { label: 'Compact Menu', url: '/layouts/sidebars/compact' },
            { label: 'Icon View Menu', url: '/layouts/sidebars/icon-view' },
            { label: 'On Hover Menu', url: '/layouts/sidebars/on-hover' },
            { label: 'On Hover Active', url: '/layouts/sidebars/on-hover-active' },
            { label: 'Offcanvas Menu', url: '/layouts/sidebars/offcanvas' },
            { label: 'No Icons with Lines', url: '/layouts/sidebars/no-icons-with-lines' },
            { label: 'Sidebar with Lines', url: '/layouts/sidebars/with-lines' },
        ]
    },
    {
        label: 'Topbars',
        icon: LucidePanelTop,
        isCollapsed: true,
        children: [
            { label: 'Dark Topbar', url: '/layouts/topbars/dark' },
            { label: 'Gray Topbar', url: '/layouts/topbars/gray' },
            { label: 'Gradient Topbar', url: '/layouts/topbars/gradient' },
        ]
    },
    { label: 'Components', isTitle: true },
    {
        label: 'Base UI',
        icon: LucidePencilRuler,
        isCollapsed: true,
        children: [
            { label: 'Accordions', url: '/apps/ui/accordions' },
            { label: 'Alerts', url: '/apps/ui/alerts' },
            { label: 'Images', url: '/apps/ui/images' },
            { label: 'Badges', url: '/apps/ui/badges' },
            { label: 'Breadcrumb', url: '/apps/ui/breadcrumb' },
            { label: 'Buttons', url: '/apps/ui/buttons' },
            { label: 'Cards', url: '/apps/ui/cards' },
            { label: 'Carousel', url: '/apps/ui/carousel' },
            { label: 'Collapse', url: '/apps/ui/collapse' },
            { label: 'Colors', url: '/apps/ui/colors' },
            { label: 'Dropdowns', url: '/apps/ui/dropdowns' },
            { label: 'Videos', url: '/apps/ui/videos' },
            { label: 'Grid Options', url: '/apps/ui/grid-options' },
            { label: 'Links', url: '/apps/ui/links' },
            { label: 'List Group', url: '/apps/ui/list-groups' },
            { label: 'Modals', url: '/apps/ui/modals' },
            { label: 'Notifications', url: '/apps/ui/notifications' },
            { label: 'Offcanvas', url: '/apps/ui/offcanvas' },
            { label: 'Placeholders', url: '/apps/ui/placeholders' },
            { label: 'Pagination', url: '/apps/ui/pagination' },
            { label: 'Popovers', url: '/apps/ui/popovers' },
            { label: 'Progress', url: '/apps/ui/progress' },
            { label: 'Srollspy', url: '/apps/ui/scrollspy' },
            { label: 'Spinners', url: '/apps/ui/spinners' },
            { label: 'Tabs', url: '/apps/ui/tabs' },
            { label: 'Tooltips', url: '/apps/ui/tooltips' },
            { label: 'Typography', url: '/apps/ui/typography' },
            { label: 'Utilities', url: '/apps/ui/utilities' },

        ]
    },
    {
        label: 'Miscellaneous',
        icon: LucideHousePlug,
        isCollapsed: true,
        children: [
            { label: 'PDF Viewer', url: '/apps/miscellaneous/pdf-viewer' },
            { label: 'Sweet Alerts', url: '/apps/miscellaneous/sweet-alerts' },
            { label: 'Password Meter', url: '/apps/miscellaneous/password-meter' },
            { label: 'Clipboard', url: '/apps/miscellaneous/clipboard' },
            { label: 'Tour', url: '/apps/miscellaneous/tour' },
        ]
    },
    {
        label: 'Widgets',
        icon: LucideDessert,
        url: '/apps/widgets',
    },
    {
        label: 'Charts',
        icon: LucideChartNoAxesCombined,
        isCollapsed: true,
        children: [
            {
                label: 'Apex Charts',
                isCollapsed: true,
                children: [
                    { label: 'Area', url: '/apps/charts/apex/area' },
                    { label: 'Bar', url: '/apps/charts/apex/bar' },
                    { label: 'Bubble', url: '/apps/charts/apex/bubble' },
                    { label: 'Candlestick', url: '/apps/charts/apex/candlestick' },
                    { label: 'Column', url: '/apps/charts/apex/column' },
                    { label: 'Heatmap', url: '/apps/charts/apex/heatmap' },
                    { label: 'Line', url: '/apps/charts/apex/line' },
                    { label: 'Mixed', url: '/apps/charts/apex/mixed' },
                    { label: 'Timeline', url: '/apps/charts/apex/timeline' },
                    { label: 'Boxplot', url: '/apps/charts/apex/boxplot' },
                    { label: 'Treemap', url: '/apps/charts/apex/treemap' },
                    { label: 'Pie', url: '/apps/charts/apex/pie' },
                    { label: 'Radar', url: '/apps/charts/apex/radar' },
                    { label: 'RadialBar', url: '/apps/charts/apex/radialbar' },
                    { label: 'Scatter', url: '/apps/charts/apex/scatter' },
                    { label: 'Polar Area', url: '/apps/charts/apex/polar-area' },
                    { label: 'Sparklines', url: '/apps/charts/apex/sparklines' },
                    { label: 'Range', url: '/apps/charts/apex/range' },
                    { label: 'Funnel', url: '/apps/charts/apex/funnel' },
                    { label: 'Slope', url: '/apps/charts/apex/slope' },
                ]
            },
            {
                label: 'Chart JS',
                children: [
                    { label: 'Area', url: '/apps/charts/chartjs/area' },
                    { label: 'Bar', url: '/apps/charts/chartjs/bar' },
                    { label: 'Line', url: '/apps/charts/chartjs/line' },
                    { label: 'Other', url: '/apps/charts/chartjs/other' },
                ],
            },
            { label: 'Apex Tree', url: '/apps/charts/apextree' },
            { label: 'Apex Sankey', url: '/apps/charts/apexsankey' },
        ]
    },
    {
        label: 'Forms',
        icon: LucideFileInput,
        isCollapsed: true,
        children: [
            { label: 'Basic Elements', url: '/apps/forms/basic-elements' },
            { label: 'Pickers', url: '/apps/forms/pickers' },
            { label: 'Select', url: '/apps/forms/select' },
            { label: 'Validation', url: '/apps/forms/validation' },
            { label: 'Wizard', url: '/apps/forms/wizard' },
            { label: 'File uploads', url: '/apps/forms/file-uploads' },
            { label: 'Text Editors', url: '/apps/forms/text-editors' },
            { label: 'Slider', url: '/apps/forms/range-slider' },
            { label: 'Layouts', url: '/apps/forms/layouts' },
            { label: 'Other Plugins', url: '/apps/forms/other-plugins' },
        ]
    },
    {
        label: 'Tables',
        icon: LucideTable,
        isCollapsed: true,
        children: [
            { label: 'Static Tables', url: '/apps/tables/static' },
            { label: 'Custom Tables', url: '/apps/tables/custom' },
            {
                label: 'Tanstack',
                isCollapsed: true,
                children: [
                    { label: 'Table With Search', url: '/apps/tanstack/table-with-search' },
                    { label: 'Table With Delete Button', url: '/apps/tanstack/table-with-delete-button' },
                    { label: 'Table With Pagination', url: '/apps/tanstack/table-with-pagination' },
                    { label: 'Table With Sort', url: '/apps/tanstack/table-with-sort' },
                    { label: 'Table With Checkbox', url: '/apps/tanstack/table-with-checkbox' },
                    { label: 'Table With Filters', url: '/apps/tanstack/table-with-filters' },

                ]
            },

        ]
    },
    {
        label: 'Icons',
        icon: LucideSparkles,
        isCollapsed: true,
        children: [
            { label: 'Tabler', url: '/apps/icons/tabler' },
            { label: 'Lucide', url: '/apps/icons/lucide' },
            { label: 'Flags', url: '/apps/icons/flags' },
        ],
    },
    {
        label: 'Maps',
        icon: LucideMapPinned,
        isCollapsed: true,
        children: [
            { label: 'Vector Maps', url: '/apps/maps/vector' },
            { label: 'Leaflet Maps', url: '/apps/maps/leaflet' },
        ]
    },
    { label: 'Menu Items', isTitle: true },
    {
        label: 'Menu Levels',
        icon: LucideListTree,
        isCollapsed: true,
        children: [
            {
                label: 'Second Level',
                isCollapsed: true,
                children: [
                    { label: 'Item 2.1', url: 'javascript: void(0);' },
                    { label: 'Item 2.2', url: 'javascript: void(0);' }
                ]
            },
            {
                label: 'Third Level',
                isCollapsed: true,
                children: [
                    { label: 'Item 1', url: 'javascript: void(0);' },
                    {
                        label: 'Item 2',
                        isCollapsed: true,
                        children: [
                            { label: 'Item 3.1', url: 'javascript: void(0);' },
                            { label: 'Item 3.2', url: 'javascript: void(0);' }
                        ]
                    }
                ]
            }
        ]
    },
    {
        label: 'Disabled Menu',
        icon: LucideEyeOff,
        url: '#!',
        isDisabled: true
    },

];

export const horizontalMenuItems: MenuItemType[] = [
    {
        label: 'Dashboards',
        icon: LucideCircleGauge,
        children: [
            { label: 'Dashboard 1', url: '/dashboard' },
            { label: 'Dashboard 2', url: '/dashboard2' },

        ]
    },
    {
        label: 'Apps',
        icon: LucideFileBox,
        children: [
            {
                label: 'Calendar',
                icon: LucideCalendar,
                url: '/apps/calendar',
            },
            {
                label: 'Chat',
                icon: LucideMessageSquareDot,
                url: '/apps/chat',
            },
            {
                label: 'File Manager',
                icon: LucideFolderOpenDot,
                url: '/apps/file-manager',
            },
            {
                label: 'Ecommerce',
                icon: LucideShoppingBag,
                isCollapsed: true,
                children: [
                    {
                        label: 'Products',
                        isCollapsed: true,
                        children: [
                            { label: 'Products', url: '/apps/ecommerce/products' },
                            { label: 'Products Grid', url: '/apps/ecommerce/products/grid' },
                            { label: 'Product Details', url: '/apps/ecommerce/products/WB-10245' },
                            { label: 'Add Product', url: '/apps/ecommerce/products/add' },
                        ]
                    },
                    { label: 'Categories', url: '/apps/ecommerce/categories' },
                    {
                        label: 'Orders',
                        isCollapsed: true,
                        children: [
                            { label: 'Orders', url: '/apps/ecommerce/orders' },
                            { label: 'Order Details', url: '/apps/ecommerce/orders/WB20103' },
                        ]
                    },
                    { label: 'Customers', url: '/apps/ecommerce/customers' },
                    {
                        label: 'Sellers',
                        isCollapsed: true,
                        children: [
                            { label: 'Sellers', url: '/apps/ecommerce/sellers' },
                            { label: 'Seller Details', url: '/apps/ecommerce/sellers/2' },
                        ]
                    },
                    { label: 'Reviews', url: '/apps/ecommerce/reviews' },

                ]
            },
            {
                label: 'Email',
                icon: LucideInbox,
                badge: {
                    text: 'New',
                    variant: 'danger',
                },
                isCollapsed: true,
                children: [
                    { label: 'Inbox', url: '/apps/email/inbox' },
                    { label: 'Details', url: '/apps/email/detail' },
                    { label: 'Compose', url: '/apps/email/compose' },
                    { label: 'Email Templates', url: '/apps/email/templates' },
                ]
            },
            {
                label: 'Users',
                icon: LucideUsers,
                isCollapsed: true,
                children: [
                    { label: 'Contacts', url: '/apps/users/contacts' },
                    { label: 'Roles', url: '/apps/users/roles' },
                    { label: 'Permissions', url: '/apps/users/permissions' },
                    { label: 'Profile', url: '/apps/users/profile' },
                ]
            },
            {
                label: 'Invoice',
                icon: LucideReceiptText,
                isCollapsed: true,
                children: [
                    { label: 'Invoices', url: '/apps/invoices' },
                    { label: 'New Invoice', url: '/apps/invoices/new' },
                    { label: 'Single Invoice', url: '/apps/invoices/detail/INS-0120010' },
                ]
            },
        ]
    },
    {
        label: 'Pages',
        icon: LucideNotebookText,
        children: [
            {
                label: 'General Pages',
                icon: LucideNotebookText,
                isCollapsed: true,
                children: [
                    { label: 'FAQ', url: '/apps/pages/faq' },
                    { label: 'Pricing', url: '/apps/pages/pricing' },
                    { label: 'Empty Page', url: '/apps/pages/empty-page' },
                    { label: 'Timeline', url: '/apps/pages/timeline' },
                    { label: 'Sitemap', url: '/apps/pages/sitemap' },
                    { label: 'Search Results', url: '/apps/pages/search-results' },
                    { label: 'Coming Soon', url: '/apps/coming-soon' },
                    { label: 'Terms & Conditions', url: '/apps/pages/terms-and-conditions' },
                ]
            },
            {
                label: 'Miscellaneous',
                icon: LucideHousePlug,
                isCollapsed: true,
                children: [
                    { label: 'PDF Viewer', url: '/apps/miscellaneous/pdf-viewer' },
                    { label: 'Sweet Alerts', url: '/apps/miscellaneous/sweet-alerts' },
                    { label: 'Password Meter', url: '/apps/miscellaneous/password-meter' },
                    { label: 'Clipboard', url: '/apps/miscellaneous/clipboard' },
                    { label: 'Tour', url: '/apps/miscellaneous/tour' },
                ]
            },
            {
                label: 'Basic',
                icon: LucideShieldUser,
                children: [
                    { label: 'Sign In', url: '/auth/sign-in' },
                    { label: 'Sign Up', url: '/auth/sign-up' },
                    { label: 'Reset Password', url: '/auth/reset-pw' },
                    { label: 'New Password', url: '/auth/new-pw' },
                    { label: 'Two Factor', url: '/auth/two-factor' },
                    { label: 'Lock Screen', url: '/auth/lock-screen' },
                    { label: 'Success Mail', url: '/auth/success-mail' },
                    { label: 'Login with PIN', url: '/auth/login-pin' },
                    { label: 'Delete Account', url: '/auth/delete-account' },
                ]
            },
            {
                label: 'Cover',
                icon: LucideHexagon,
                children: [
                    { label: 'Sign In', url: '/auth-2/sign-in' },
                    { label: 'Sign Up', url: '/auth-2/sign-up' },
                    { label: 'Reset Password', url: '/auth-2/reset-pw' },
                    { label: 'New Password', url: '/auth-2/new-pw' },
                    { label: 'Two Factor', url: '/auth-2/two-factor' },
                    { label: 'Lock Screen', url: '/auth-2/lock-screen' },
                    { label: 'Success Mail', url: '/auth-2/success-mail' },
                    { label: 'Login with PIN', url: '/auth-2/login-pin' },
                    { label: 'Delete Account', url: '/auth-2/delete-account' },
                ]
            },
            {
                label: 'Error Pages',
                icon: LucideShieldAlert,
                children: [
                    { label: '400', url: '/error/400' },
                    { label: '401', url: '/error/401' },
                    { label: '403', url: '/error/403' },
                    { label: '404', url: '/error/404' },
                    { label: '408', url: '/error/408' },
                    { label: '500', url: '/error/500' },
                    { label: 'Maintenance', url: '/apps/maintenance' },
                ]
            }
        ]
    },
    {
        label: 'Components',
        icon: LucideComponent,
        children: [
            {
                label: 'Base UI One',
                icon: LucidePencilRuler,
                isCollapsed: true,
                children: [
                    { label: 'Accordions', url: '/apps/ui/accordions' },
                    { label: 'Alerts', url: '/apps/ui/alerts' },
                    { label: 'Images', url: '/apps/ui/images' },
                    { label: 'Badges', url: '/apps/ui/badges' },
                    { label: 'Breadcrumb', url: '/apps/ui/breadcrumb' },
                    { label: 'Buttons', url: '/apps/ui/buttons' },
                    { label: 'Cards', url: '/apps/ui/cards' },
                    { label: 'Carousel', url: '/apps/ui/carousel' },
                    { label: 'Collapse', url: '/apps/ui/collapse' },
                    { label: 'Colors', url: '/apps/ui/colors' },
                    { label: 'Dropdowns', url: '/apps/ui/dropdowns' },
                    { label: 'Videos', url: '/apps/ui/videos' },
                    { label: 'Grid Options', url: '/apps/ui/grid-options' },
                ]
            },
            {
                label: 'Base UI Two',
                icon: LucidePencilRuler,
                isCollapsed: true,
                children: [
                    { label: 'Links', url: '/apps/ui/links' },
                    { label: 'List Group', url: '/apps/ui/list-groups' },
                    { label: 'Modals', url: '/apps/ui/modals' },
                    { label: 'Notifications', url: '/apps/ui/notifications' },
                    { label: 'Offcanvas', url: '/apps/ui/offcanvas' },
                    { label: 'Placeholders', url: '/apps/ui/placeholders' },
                    { label: 'Pagination', url: '/apps/ui/pagination' },
                    { label: 'Popovers', url: '/apps/ui/popovers' },
                    { label: 'Progress', url: '/apps/ui/progress' },
                    { label: 'Srollspy', url: '/apps/ui/scrollspy' },
                    { label: 'Spinners', url: '/apps/ui/spinners' },
                    { label: 'Tabs', url: '/apps/ui/tabs' },
                    { label: 'Tooltips', url: '/apps/ui/tooltips' },
                    { label: 'Typography', url: '/apps/ui/typography' },
                    { label: 'Utilities', url: '/apps/ui/utilities' },
                ]
            },
            {
                label: 'Widgets',
                icon: LucideDessert,
                url: '/apps/widgets',
            },

            {
                label: 'Apex Charts 1',
                icon: LucideChartBar,
                isCollapsed: true,
                children: [
                    { label: 'Area', url: '/apps/charts/apex/area' },
                    { label: 'Bar', url: '/apps/charts/apex/bar' },
                    { label: 'Bubble', url: '/apps/charts/apex/bubble' },
                    { label: 'Candlestick', url: '/apps/charts/apex/candlestick' },
                    { label: 'Column', url: '/apps/charts/apex/column' },
                    { label: 'Heatmap', url: '/apps/charts/apex/heatmap' },
                    { label: 'Line', url: '/apps/charts/apex/line' },
                    { label: 'Mixed', url: '/apps/charts/apex/mixed' },
                    { label: 'Timeline', url: '/apps/charts/apex/timeline' },
                    { label: 'Boxplot', url: '/apps/charts/apex/boxplot' },
                    { label: 'Treemap', url: '/apps/charts/apex/treemap' },
                ]
            },
            {
                label: 'Apex Charts 2',
                icon: LucideChartBar,
                isCollapsed: true,
                children: [
                    { label: 'Pie', url: '/apps/charts/apex/pie' },
                    { label: 'Radar', url: '/apps/charts/apex/radar' },
                    { label: 'RadialBar', url: '/apps/charts/apex/radialbar' },
                    { label: 'Scatter', url: '/apps/charts/apex/scatter' },
                    { label: 'Polar Area', url: '/apps/charts/apex/polar-area' },
                    { label: 'Sparklines', url: '/apps/charts/apex/sparklines' },
                    { label: 'Range', url: '/apps/charts/apex/range' },
                    { label: 'Funnel', url: '/apps/charts/apex/funnel' },
                    { label: 'Slope', url: '/apps/charts/apex/slope' },
                    { label: 'Apex Tree', url: '/apps/charts/apextree' },
                    { label: 'Apex Sankey', url: '/apps/charts/apexsankey' },
                ]
            },
            {
                label: 'Chart JS',
                children: [
                    { label: 'Area', url: '/apps/charts/chartjs/area' },
                    { label: 'Bar', url: '/apps/charts/chartjs/bar' },
                    { label: 'Line', url: '/apps/charts/chartjs/line' },
                    { label: 'Other', url: '/apps/charts/chartjs/other' },
                ],
            },
            {
                label: 'Forms',
                icon: LucideFileInput,
                isCollapsed: true,
                children: [
                    { label: 'Basic Elements', url: '/apps/forms/basic-elements' },
                    { label: 'Pickers', url: '/apps/forms/pickers' },
                    { label: 'Select', url: '/apps/forms/select' },
                    { label: 'Validation', url: '/apps/forms/validation' },
                    { label: 'Wizard', url: '/apps/forms/wizard' },
                    { label: 'File uploads', url: '/apps/forms/file-uploads' },
                    { label: 'Text Editors', url: '/apps/forms/text-editors' },
                    { label: 'Range Slider', url: '/apps/forms/range-slider' },
                    { label: 'Layouts', url: '/apps/forms/layouts' },
                    { label: 'Other Plugins', url: '/apps/forms/other-plugins' },
                ]
            },
            {
                label: 'Icons',
                icon: LucideSparkles,
                isCollapsed: true,
                children: [
                    { label: 'Tabler', url: '/apps/icons/tabler' },
                    { label: 'Lucide', url: '/apps/icons/lucide' },
                    { label: 'Flags', url: '/apps/icons/flags' },
                ],
            },
            {
                label: 'Maps',
                icon: LucideMapPinned,
                isCollapsed: true,
                children: [
                    { label: 'Vector Maps', url: '/apps/maps/vector' },
                    { label: 'Leaflet Maps', url: '/apps/maps/leaflet' },
                ]
            },
        ]
    },
    {
        label: 'Tables',
        icon: LucideTable,
        isCollapsed: true,
        children: [
            { icon: LucideTable2, label: 'Static Tables', url: '/apps/tables/static' },
            { icon: LucideTableConfig, label: 'Custom Tables', url: '/apps/tables/custom' },
            {
                icon: LucideTable2,
                label: 'Tanstack Tables',
                isCollapsed: true,
                children: [
                    { label: 'Table With Search', url: '/apps/tanstack/table-with-search' },
                    { label: 'Table With Delete Button', url: '/apps/tanstack/table-with-delete-button' },
                    { label: 'Table With Pagination', url: '/apps/tanstack/table-with-pagination' },
                    { label: 'Table With Sort', url: '/apps/tanstack/table-with-sort' },
                    { label: 'Table With Checkbox', url: '/apps/tanstack/table-with-checkbox' },
                    { label: 'Table With Filters', url: '/apps/tanstack/table-with-filters' },
                ]
            },
        ]
    },
    {
        label: 'Layouts',
        icon: LucideProportions,
        children: [
            {
                label: 'Layout Options',
                icon: LucideProportions,
                children: [
                    { label: 'Scrollable', url: '/layouts/scrollable' },
                    { label: 'Compact', url: '/layouts/compact' },
                    { label: 'Boxed', url: '/layouts/boxed' },
                    { label: 'Horizontal', url: '/layouts/horizontal' },
                    { label: 'Preloader', url: '/layouts/preloader' },
                ]
            },
            {
                label: 'Sidebars',
                icon: LucidePanelRightClose,
                children: [
                    { label: 'Light Menu', url: '/layouts/sidebars/light' },
                    { label: 'Gradient Menu', url: '/layouts/sidebars/gradient' },
                    { label: 'Gray Menu', url: '/layouts/sidebars/gray' },
                    { label: 'Image Menu', url: '/layouts/sidebars/image' },
                    { label: 'Compact Menu', url: '/layouts/sidebars/compact' },
                    { label: 'Icon View Menu', url: '/layouts/sidebars/icon-view' },
                    { label: 'On Hover Menu', url: '/layouts/sidebars/on-hover' },
                    { label: 'On Hover Active', url: '/layouts/sidebars/on-hover-active' },
                    { label: 'Offcanvas Menu', url: '/layouts/sidebars/offcanvas' },
                    { label: 'No Icons with Lines', url: '/layouts/sidebars/no-icons-with-lines' },
                    { label: 'Sidebar with Lines', url: '/layouts/sidebars/with-lines' },
                ]
            },
            {
                label: 'Topbars',
                icon: LucidePanelTop,
                children: [
                    { label: 'Dark Topbar', url: '/layouts/topbars/dark' },
                    { label: 'Gray Topbar', url: '/layouts/topbars/gray' },
                    { label: 'Gradient Topbar', url: '/layouts/topbars/gradient' },
                ]
            }
        ]
    },
    {
        label: 'Landing',
        icon: LucideEarth,
        url: '/apps/landing'
    }
];
