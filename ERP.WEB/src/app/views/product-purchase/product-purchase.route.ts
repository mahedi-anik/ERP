import { Routes } from '@angular/router';
import { WarehouseList } from './components/warehouse/warehouse-list/warehouse-list';
import { WarehouseView } from './components/warehouse/warehouse-view/warehouse-view';
import { SupplierList } from './components/supplier/supplier-list/supplier-list';
import { SupplierView } from './components/supplier/supplier-view/supplier-view';
import { PurchaseOrderList } from './components/purchase-order/purchase-order-list/purchase-order-list';
import { PurchaseOrderView } from './components/purchase-order/purchase-order-view/purchase-order-view';

export const PRODUCTPURCHASE_ROUTES: Routes = [
    { path: 'warehouse', component: WarehouseList },
    { path: 'warehouse/view', component: WarehouseView },
    { path: 'supplier', component: SupplierList },
    { path: 'supplier/view', component: SupplierView },
    { path: 'purchase-order', component: PurchaseOrderList },
    { path: 'purchase-order/new', component: PurchaseOrderView },
    { path: 'purchase-order/add', component: PurchaseOrderView },
    { path: 'purchase-order/:id', component: PurchaseOrderView },
    { path: 'purchase-order/:id/edit', component: PurchaseOrderView },
];
