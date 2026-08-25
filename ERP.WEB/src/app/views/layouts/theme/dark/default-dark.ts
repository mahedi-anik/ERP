import { Dashboard1 } from '@/app/views/dashboards/dashboard-1/dashboard-1';
import { Component, inject, type OnDestroy, type OnInit } from '@angular/core';
import { LayoutStoreService } from '@core/services/layout-store.service';

@Component({
    selector: 'app-default-dark',
    imports: [Dashboard1],
    template: `
    <app-dashboard-1 />
  `,
    styles: ``
})
export class DefaultDark implements OnInit, OnDestroy {
    layout = inject(LayoutStoreService)

    ngOnInit() {
        this.layout.reset()
        this.layout.setTheme('dark')
        this.layout.setSkin('default')
    }

    ngOnDestroy() {
        this.layout.reset()
    }
}
