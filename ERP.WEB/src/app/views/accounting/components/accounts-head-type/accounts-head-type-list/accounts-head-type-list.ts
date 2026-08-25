import { Component, OnInit, inject, QueryList, ViewChildren } from '@angular/core';
import { PageTitle } from '@app/components/page-title';
import { Observable } from 'rxjs';
import { TableService } from '@core/services/table.service';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { NgIcon } from '@ng-icons/core';
import { LucideAngularModule, LucideSearch } from 'lucide-angular';
import { NgbdSortableHeader } from '@core/directive/sortable.directive';
import { AsyncPipe } from '@angular/common';
import { CustomPagination } from '@app/components/custom-pagination';
import { AccountingService } from '../../../services/accounting-service';
import { AccountsHeadTypeSearchOption } from '../../../types/accounting';

type RowType = { id: string; sequenceId: number|null; accountHeadTypeName: string; isActive: boolean; };

@Component({
  selector: 'app-accounts-head-type-list',
  imports: [PageTitle, FormsModule, RouterLink, NgIcon, LucideAngularModule, NgbdSortableHeader, AsyncPipe, CustomPagination],
  providers: [TableService],
  templateUrl: './accounts-head-type-list.html',
})
export class AccountsHeadTypeList implements OnInit {
  private svc = inject(AccountingService);
  LucideSearch = LucideSearch;

  records$: Observable<RowType[]>;
  total$: Observable<number>;

  @ViewChildren(NgbdSortableHeader) headers!: QueryList<NgbdSortableHeader<RowType>>;
  public tableService = inject(TableService<RowType>);

  constructor() {
    this.records$ = this.tableService.items$;
    this.total$ = this.tableService.total$;
  }

  ngOnInit(): void { this.load(); }

  load(): void {
    this.svc.getAccountsHeadTypes(new AccountsHeadTypeSearchOption()).subscribe({
      next: r => {
        const rows: RowType[] = r.Records.map((x: any) => ({
          id: x.Id, sequenceId: x.SequenceId, accountHeadTypeName: x.AccountHeadTypeName, isActive: x.IsActive
        }));
        this.tableService.setItems(rows, r.Count ?? rows.length);
      },
      error: e => console.error(e)
    });
  }

  deleteItem(id: string): void {
    if (!confirm('Are you sure you want to delete this item?')) return;
    this.svc.deleteAccountsHeadType(id).subscribe({ next: () => this.load(), error: e => console.error(e) });
  }
}
