import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { PageTitle } from '@app/components/page-title';
import { AccountingService } from '../../../services/accounting-service';
import { AccountsHeadTypeSearchOption, TransactionHead } from '../../../types/accounting';

@Component({
  selector: 'app-transaction-head-view',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, PageTitle],
  templateUrl: './transaction-head-view.html',
})
export class TransactionHeadView implements OnInit {
  private svc = inject(AccountingService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  item = new TransactionHead();
  isEditMode = false;
  id: string | null = null;
  headTypes: { id: string; name: string }[] = [];
  subHeadTypes: { id: string; name: string }[] = [];

  ngOnInit(): void {
    this.loadHeadTypes();
    this.route.paramMap.subscribe(params => {
      this.id = params.get('id');
      if (this.id && this.id !== 'new') {
        this.isEditMode = true;
        this.svc.getTransactionHead(this.id).subscribe({
          next: response => { if (response?.Result) this.item = response.Result; },
          error: error => console.error(error),
        });
      }
    });
  }

  loadHeadTypes(): void {
    this.svc.getAccountsHeadTypes(new AccountsHeadTypeSearchOption()).subscribe({
      next: response => { this.headTypes = response.Records.map((item: any) => ({ id: item.Id, name: item.AccountHeadTypeName })); },
      error: error => console.error(error),
    });
  }

  loadSubHeadTypes(): void {
    if (!this.item.AccountHeadTypeId) {
      this.subHeadTypes = [];
      this.item.AccountSubHeadTypeId = '';
      return;
    }
    this.svc.getSubHeadsByHead(this.item.AccountHeadTypeId).subscribe({
      next: response => { this.subHeadTypes = response.Records.map((item: any) => ({ id: item.Id, name: item.AccountSubHeadTypeName })); },
      error: error => console.error(error),
    });
  }

  save(): void {
    if (!this.item.AccountHeadTypeId || !this.item.AccountSubHeadTypeId || !this.item.TransactionHeadName) {
      alert('Head Type, Sub Head Type and Transaction Head Name are required.');
      return;
    }
    const operation = this.isEditMode
      ? this.svc.updateTransactionHead({ ...this.item, Id: this.id })
      : this.svc.createTransactionHead(this.item);
    operation.subscribe({
      next: () => this.router.navigate(['/accounting/transaction-head']),
      error: error => console.error(error),
    });
  }
}