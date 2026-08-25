import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NgIcon } from '@ng-icons/core';
import { PageTitle } from '@app/components/page-title';
import { AccountingService } from '../../../services/accounting-service';
import { AccountsHeadType } from '../../../types/accounting';

@Component({
  selector: 'app-accounts-head-type-view',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, NgIcon, PageTitle],
  templateUrl: './accounts-head-type-view.html',
})
export class AccountsHeadTypeView implements OnInit {
  private svc = inject(AccountingService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  item = new AccountsHeadType();
  isEditMode = false;
  id: string | null = null;

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      this.id = params.get('id');
      if (this.id && this.id !== 'new') {
        this.isEditMode = true;
        this.svc.getAccountsHeadType(this.id).subscribe({
          next: r => { if (r?.Result) this.item = r.Result; },
          error: e => console.error(e)
        });
      }
    });
  }

  save(): void {
    if (!this.item.AccountHeadTypeName) { alert('Head Type Name is required.'); return; }
    const obs = this.isEditMode
      ? this.svc.updateAccountsHeadType({ ...this.item, Id: this.id })
      : this.svc.createAccountsHeadType(this.item);
    obs.subscribe({
      next: () => this.router.navigate(['/accounting/accounts-head-type']),
      error: e => console.error(e)
    });
  }
}
