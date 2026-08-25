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
import { AccountsSubHeadTypeSearchOption } from '../../../types/accounting';

type RowType = { id: string; accountHeadTypeName: string; accountSubHeadTypeName: string; isActive: boolean; };

@Component({
  selector: 'app-accounts-sub-head-type-list',
  imports: [PageTitle, FormsModule, RouterLink, NgIcon, LucideAngularModule, NgbdSortableHeader, AsyncPipe, CustomPagination],
  providers: [TableService],
  templateUrl: './accounts-sub-head-type-list.html',
})
export class AccountsSubHeadTypeList implements OnInit {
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
    this.svc.getAccountsSubHeadTypes(new AccountsSubHeadTypeSearchOption()).subscribe({
      next: r => {
        const rows: RowType[] = r.Records.map((x: any) => ({
          id: x.Id,
          accountHeadTypeName: x.AccountHeadTypeName ?? x.AccountHeadTypes?.AccountHeadTypeName ?? '',
          accountSubHeadTypeName: x.AccountSubHeadTypeName,
          isActive: x.IsActive
        }));
        this.tableService.setItems(rows, r.Count ?? rows.length);
      },
      error: e => console.error(e)
    });
  }

  deleteItem(id: string): void {
    if (!confirm('Are you sure you want to delete this item?')) return;
    this.svc.deleteAccountsSubHeadType(id).subscribe({ next: () => this.load(), error: e => console.error(e) });
  }
}
