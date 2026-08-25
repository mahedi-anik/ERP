import { Component, inject, OnInit, QueryList, TemplateRef, ViewChildren } from '@angular/core';
import { PageTitle } from '@app/components/page-title';
import { NgbdSortableHeader } from '@core/directive/sortable.directive';
import { TableService } from '@core/services/table.service';
import { AsyncPipe, DecimalPipe } from '@angular/common';
import { Observable } from 'rxjs';
import { FormsModule } from '@angular/forms';
import { NgIcon } from '@ng-icons/core';
import { RouterLink } from '@angular/router';
import { NgbModal, NgbPaginationModule } from '@ng-bootstrap/ng-bootstrap';
import { LucideAngularModule, LucideGlobe, LucideSearch, LucideShuffle } from 'lucide-angular';
import { toTitleCase } from '@/app/utils/string-utils';
import { CustomPagination } from '@app/components/custom-pagination';
import { CompanyService } from '../../../services/company-service';
import { Company, CompanySearchOption } from '../../../types/company';
import { CompanyView } from '../company-view/company-view';

type CompanyType = {
  id?: string;
  companyName: string;
  address: string;
  phoneNumber: string;
  optionalPhoneNumber: string;
  email: string;
  website: string;
  logoPath: string;
  taxId: string;
  isActive: boolean;
  selected?: boolean;
}

@Component({
  selector: 'app-company-list',
  imports: [
    PageTitle,
    FormsModule,
    NgIcon,
    RouterLink,
    NgbPaginationModule,
    NgbdSortableHeader,
    LucideAngularModule,
    AsyncPipe,
    CustomPagination,
    CompanyView
  ],
  providers: [TableService, CompanyService],
  templateUrl: './company-list.html',
  styleUrl: './company-list.scss'
})
export class CompanyList implements OnInit {
  private modalService = inject(NgbModal);
  private companyService = inject(CompanyService);

  selectedCompany: Company | null = null;
  isEditMode: boolean = false;

  statusType = 'All'
  filterByCountry = 'All'
  selectAll = false;

  LucideGlobe = LucideGlobe
  LucideSearch = LucideSearch

  records$: Observable<CompanyType[]>
  total$: Observable<number>;

  @ViewChildren(NgbdSortableHeader) headers!: QueryList<NgbdSortableHeader<CompanyType>>;
  public tableService = inject(TableService<CompanyType>)

  constructor(public pipe: DecimalPipe) {
    this.records$ = this.tableService.items$
    this.total$ = this.tableService.total$
  }

  ngOnInit(): void {
    this.loadCompanies();
  }

  loadCompanies(): void {
    const searchOption = new CompanySearchOption('CompanyName', 'asc');
    
    this.companyService.getCompanies(searchOption).subscribe({
      next: (response) => {
        console.log('API Response:', response);
        
        const companies: CompanyType[] = response.Records.map((company: Company) => ({
          id: company.Id,
          companyName: company.CompanyName,
          address: company.Address,
          phoneNumber: company.PhoneNumber,
          optionalPhoneNumber: company.OptionalPhoneNumber,
          email: company.Email,
          website: company.Website,
          logoPath: company.LogoPath,
          taxId: company.TaxId,
          isActive: company.IsActive,
          selected: false
        }));
        
        this.tableService.setItems(companies, companies.length);
      },
      error: (error) => {
        console.error('Error loading companies:', error);
      }
    });
  }

  // Open modal for adding new 
  openAddCompanyModal(content: TemplateRef<any>) {
    this.isEditMode = false;
    this.selectedCompany = null;
    this.modalService.open(content, { size: 'lg' });
  }

  // Open modal for editing existing 
  openEditCompanyModal(content: TemplateRef<any>, company: CompanyType) {
    this.isEditMode = true;
    
    // Fetch full company details by ID
    if (company.id) {
      this.companyService.getCompanyById(company.id).subscribe({
        next: (response) => {
          console.log('Company details response:', response);
          
          // Use 'Result' property as defined in your QueryRecordResponse class
          this.selectedCompany = response.Result;
          
          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading company details:', error);
        }
      });
    }
  }

  // Handle save/update from the view component
  onCompanySaved(company: Company) {
    this.modalService.dismissAll();
    this.loadCompanies(); // Reload the list
  }

  getStatusClass(status: boolean): string {
    return status ? 'bg-success-subtle text-success' : 'bg-secondary-subtle text-secondary';
  }

  getStatusText(status: boolean): string {
    return status ? 'Active' : 'Inactive';
  }

  protected readonly toTitleCase = toTitleCase;
  protected readonly LucideShuffle = LucideShuffle;
}