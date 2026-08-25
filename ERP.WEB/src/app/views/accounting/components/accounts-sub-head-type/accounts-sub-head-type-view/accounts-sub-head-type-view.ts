import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NgIcon } from '@ng-icons/core';
import { PageTitle } from '@app/components/page-title';
import { AccountingService } from '../../../services/accounting-service';
import { AccountsSubHeadType, AccountsHeadTypeSearchOption } from '../../../types/accounting';

@Component({
  selector: 'app-accounts-sub-head-type-view',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, NgIcon, PageTitle],
  templateUrl: './accounts-sub-head-type-view.html',
})
export class AccountsSubHeadTypeView implements OnInit {
  private svc = inject(AccountingService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  item = new AccountsSubHeadType();
  isEditMode = false;
  id: string | null = null;
  headTypes: { id: string; name: string }[] = [];

  ngOnInit(): void {
    this.loadHeadTypes();
    this.route.paramMap.subscribe(params => {
      this.id = params.get('id');
      if (this.id && this.id !== 'new') {
        this.isEditMode = true;
        this.svc.getAccountsSubHeadType(this.id).subscribe({
          next: r => { if (r?.Result) this.item = r.Result; },
          error: e => console.error(e)
        });
      }
    });
  }

  loadHeadTypes(): void {
    this.svc.getAccountsHeadTypes(new AccountsHeadTypeSearchOption()).subscribe({
      next: r => { this.headTypes = r.Records.map((x: any) => ({ id: x.Id, name: x.AccountHeadTypeName })); },
      error: e => console.error(e)
    });
  }

  save(): void {
    if (!this.item.AccountHeadTypeId || !this.item.AccountSubHeadTypeName) {
      alert('Head Type and Sub Head Type Name are required.'); return;
    }
    const obs = this.isEditMode
      ? this.svc.updateAccountsSubHeadType({ ...this.item, Id: this.id })
      : this.svc.createAccountsSubHeadType(this.item);
    obs.subscribe({
      next: () => this.router.navigate(['/accounting/accounts-sub-head-type']),
      error: e => console.error(e)
    });
  }
}
