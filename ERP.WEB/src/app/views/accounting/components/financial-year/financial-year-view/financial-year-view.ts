import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NgIcon } from '@ng-icons/core';
import { PageTitle } from '@app/components/page-title';
import { AccountingService } from '../../../services/accounting-service';
import { FinancialYear } from '../../../types/accounting';

@Component({
  selector: 'app-financial-year-view',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, NgIcon, PageTitle],
  templateUrl: './financial-year-view.html',
})
export class FinancialYearView implements OnInit {
  private svc = inject(AccountingService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  item = new FinancialYear();
  isEditMode = false;
  id: string | null = null;

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      this.id = params.get('id');
      if (this.id && this.id !== 'new') {
        this.isEditMode = true;
        this.svc.getFinancialYear(this.id).subscribe({
          next: r => {
            if (r?.Result) {
              this.item = r.Result;
              if (this.item.StartDate) this.item.StartDate = this.item.StartDate.split('T')[0];
              if (this.item.EndDate) this.item.EndDate = this.item.EndDate.split('T')[0];
            }
          },
          error: e => console.error(e)
        });
      }
    });
  }

  save(): void {
    if (!this.item.FinancialYearName || !this.item.StartDate || !this.item.EndDate) {
      alert('Financial Year Name, Start Date and End Date are required.'); return;
    }
    const obs = this.isEditMode
      ? this.svc.updateFinancialYear({ ...this.item, Id: this.id })
      : this.svc.createFinancialYear(this.item);
    obs.subscribe({
      next: () => this.router.navigate(['/accounting/financial-year']),
      error: e => console.error(e)
    });
  }
}
