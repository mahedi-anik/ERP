import { Dashboard1 } from '@/app/views/dashboards/dashboard-1/dashboard-1';
import { Component, inject, type OnDestroy, type OnInit } from '@angular/core';
import { LayoutStoreService } from '@core/services/layout-store.service';

@Component({
  selector: 'app-material',
  imports: [Dashboard1],
  template: `
   <app-dashboard-1 />
  `,
  styles: ``
})
export class Material implements OnInit, OnDestroy {
    layout = inject(LayoutStoreService)

    ngOnInit() {
        this.layout.reset()
        this.layout.setSkin('material')
    }

    ngOnDestroy() {
        this.layout.reset()
    }
}