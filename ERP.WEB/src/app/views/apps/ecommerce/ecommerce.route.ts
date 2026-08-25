import {Routes} from '@angular/router';
import {Products} from '@/app/views/apps/ecommerce/products/products/products';
import {Grid} from '@/app/views/apps/ecommerce/products/grid/grid';
import {Details} from '@/app/views/apps/ecommerce/products/details/details';
import {Add} from '@/app/views/apps/ecommerce/products/add/add';
import {Categories} from '@/app/views/apps/ecommerce/categories/categories';
import {Orders} from '@/app/views/apps/ecommerce/orders/orders';
import {OrderDetails} from '@/app/views/apps/ecommerce/orders/order-details/order-details';
import {Customers} from '@/app/views/apps/ecommerce/customers/customers';
import {Sellers} from '@/app/views/apps/ecommerce/sellers/sellers';
import {SellerDetails} from '@/app/views/apps/ecommerce/sellers/seller-details/seller-details';
import {ProductReviews} from '@/app/views/apps/ecommerce/product-reviews/product-reviews';



export const ECOMMERCE_ROUTES: Routes = [
    {
        path: 'products',
        component: Products,
        data: {title: "Products"},
    },
    {
        path: 'products/grid',
        component: Grid,
        data: {title: "Products Grid"},
    },
    {
        path: 'products/add',
        component: Add,
        data: {title: "Create New Products"},
    },
    {
        path: 'products/:id',
        component: Details,
        data: {title: "Products Details"},
    },
    {
        path: 'categories',
        component: Categories,
        data: {title: "Categories"},
    },
    {
        path: 'orders',
        component: Orders,
        data: {title: "Orders"},
    },
    {
        path: 'orders/:id',
        component: OrderDetails,
        data: {title: "Orders Details"},
    },
    {
        path: 'customers',
        component: Customers,
        data: {title: "Customers"},
    },
    {
        path: 'sellers',
        component: Sellers,
        data: {title: "Sellers"},
    },
    {
        path: 'sellers/:id',
        component: SellerDetails,
        data: {title: "Sellers Details"},
    },
    {
        path: 'reviews',
        component: ProductReviews,
        data: {title: "Reviews"},
    },
]
