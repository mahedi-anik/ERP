import { Routes } from '@angular/router';
import { UomList } from './components/uom/uom-list/uom-list';
import { UomView } from './components/uom/uom-view/uom-view';
import { ProductBrandList } from './components/product-brand/product-brand-list/product-brand-list';
import { ProductBrandView } from './components/product-brand/product-brand-view/product-brand-view';
import { ProductCategoryList } from './components/product-category/product-category-list/product-category-list';
import { ProductCategoryView } from './components/product-category/product-category-view/product-category-view';
import { ProductList } from './components/product/product-list/product-list';
import { ProductView } from './components/product/product-view/product-view';

export const INVENTORYSETUP_ROUTES: Routes = [
    { path: 'uom', component: UomList },
    { path: 'uom/view', component: UomView },
    { path: 'product-brand', component: ProductBrandList },
    { path: 'product-brand/view', component: ProductBrandView },
    { path: 'product-category', component: ProductCategoryList },
    { path: 'product-category/view', component: ProductCategoryView },
    { path: 'product', component: ProductList },
    { path: 'product/view', component: ProductView },
];
