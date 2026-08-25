import { Injectable } from '@angular/core';
import { ApiService } from '@core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse, QueryRecordsResponse } from '@core/models/query-response';
import {
  AccountsHeadType, AccountsHeadTypeSearchOption,
  AccountsSubHeadType, AccountsSubHeadTypeSearchOption,
  FinancialYear, FinancialYearSearchOption,
  TransactionHead, TransactionHeadSearchOption
} from '../types/accounting';

@Injectable({ providedIn: 'root' })
export class AccountingService {
  constructor(private apiService: ApiService) {}

  // ===== AccountsHeadType =====
  getAccountsHeadTypes(opt: AccountsHeadTypeSearchOption): Observable<QueryRecordsResponse<AccountsHeadType>> {
    return this.apiService.get<QueryRecordsResponse<AccountsHeadType>>('AccountsHeadType/GetAccountsHeadTypes', opt);
  }
  getAccountsHeadType(id: string): Observable<QueryRecordResponse<AccountsHeadType>> {
    return this.apiService.get<QueryRecordResponse<AccountsHeadType>>('AccountsHeadType/GetAccountsHeadType', { Id: id });
  }
  createAccountsHeadType(data: any): Observable<any> {
    return this.apiService.post<any>('AccountsHeadType/CreateAccountsHeadType', data);
  }
  updateAccountsHeadType(data: any): Observable<any> {
    return this.apiService.put<any>('AccountsHeadType/UpdateAccountsHeadType', data);
  }
  deleteAccountsHeadType(id: string): Observable<any> {
    return this.apiService.delete<any>(`AccountsHeadType/DeleteAccountsHeadType?Id=${id}`);
  }

  // ===== AccountsSubHeadType =====
  getAccountsSubHeadTypes(opt: AccountsSubHeadTypeSearchOption): Observable<QueryRecordsResponse<AccountsSubHeadType>> {
    return this.apiService.get<QueryRecordsResponse<AccountsSubHeadType>>('AccountsSubHeadType/GetAccountsSubHeadTypes', opt);
  }
  getAccountsSubHeadType(id: string): Observable<QueryRecordResponse<AccountsSubHeadType>> {
    return this.apiService.get<QueryRecordResponse<AccountsSubHeadType>>('AccountsSubHeadType/GetAccountsSubHeadType', { Id: id });
  }
  getSubHeadsByHead(accountHeadTypeId: string): Observable<QueryRecordsResponse<AccountsSubHeadType>> {
    return this.apiService.get<QueryRecordsResponse<AccountsSubHeadType>>('AccountsSubHeadType/GetAccountSubHeadTypesByAccountsHead', { AccountHeadTypeId: accountHeadTypeId });
  }
  createAccountsSubHeadType(data: any): Observable<any> {
    return this.apiService.post<any>('AccountsSubHeadType/CreateAccountsSubHeadType', data);
  }
  updateAccountsSubHeadType(data: any): Observable<any> {
    return this.apiService.put<any>('AccountsSubHeadType/UpdateAccountsSubHeadType', data);
  }
  deleteAccountsSubHeadType(id: string): Observable<any> {
    return this.apiService.delete<any>(`AccountsSubHeadType/DeleteAccountsSubHeadType?Id=${id}`);
  }

  // ===== FinancialYear =====
  getFinancialYears(opt: FinancialYearSearchOption): Observable<QueryRecordsResponse<FinancialYear>> {
    return this.apiService.get<QueryRecordsResponse<FinancialYear>>('FinancialYear/GetFinancialYears', opt);
  }
  getFinancialYear(id: string): Observable<QueryRecordResponse<FinancialYear>> {
    return this.apiService.get<QueryRecordResponse<FinancialYear>>('FinancialYear/GetFinancialYear', { Id: id });
  }
  createFinancialYear(data: any): Observable<any> {
    return this.apiService.post<any>('FinancialYear/CreateFinancialYear', data);
  }
  updateFinancialYear(data: any): Observable<any> {
    return this.apiService.put<any>('FinancialYear/UpdateFinancialYear', data);
  }
  deleteFinancialYear(id: string): Observable<any> {
    return this.apiService.delete<any>(`FinancialYear/DeleteFinancialYear?Id=${id}`);
  }

  // ===== TransactionHead =====
  getTransactionHeads(opt: TransactionHeadSearchOption): Observable<QueryRecordsResponse<TransactionHead>> {
    return this.apiService.get<QueryRecordsResponse<TransactionHead>>('TransactionHead/GetTransactionHeads', opt);
  }
  getTransactionHead(id: string): Observable<QueryRecordResponse<TransactionHead>> {
    return this.apiService.get<QueryRecordResponse<TransactionHead>>('TransactionHead/GetTransactionHead', { Id: id });
  }
  createTransactionHead(data: any): Observable<any> {
    return this.apiService.post<any>('TransactionHead/CreateTransactionHead', data);
  }
  updateTransactionHead(data: any): Observable<any> {
    return this.apiService.put<any>('TransactionHead/UpdateTransactionHead', data);
  }
  deleteTransactionHead(id: string): Observable<any> {
    return this.apiService.delete<any>(`TransactionHead/DeleteTransactionHead?Id=${id}`);
  }
}
