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
import { BranchService } from '../../../services/branch-service';
import { Branch, BranchSearchOption } from '../../../types/branch';
import { BranchView } from '../branch-view/branch-view';

type BranchType = {
  id?: string;
  sequenceId: number;
  companyId: string;
  companyName: string;
  branchName: string;
  address: string;
  phoneNumber: string;
  optionalPhoneNumber: string;
  email: string;
  isActive: boolean;
  selected?: boolean;
}

@Component({
  selector: 'app-branch-list',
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
    BranchView
  ],
  providers: [TableService, BranchService],
  templateUrl: './branch-list.html',
  styleUrl: './branch-list.scss'
})
export class BranchList implements OnInit {
  private modalService = inject(NgbModal);
  private branchService = inject(BranchService);

  selectedBranch: Branch | null = null;
  isEditMode: boolean = false;

  statusType = 'All'
  filterByCountry = 'All'
  selectAll = false;

  LucideGlobe = LucideGlobe
  LucideSearch = LucideSearch

  records$: Observable<BranchType[]>
  total$: Observable<number>;

  @ViewChildren(NgbdSortableHeader) headers!: QueryList<NgbdSortableHeader<BranchType>>;
  public tableService = inject(TableService<BranchType>)

  constructor(public pipe: DecimalPipe) {
    this.records$ = this.tableService.items$
    this.total$ = this.tableService.total$
  }

  ngOnInit(): void {
    this.loadBranches();
  }

  loadBranches(): void {
    const searchOption = new BranchSearchOption('BranchName', 'asc');
    
    this.branchService.getBranches(searchOption).subscribe({
      next: (response) => {
        console.log('API Response:', response);
        
        const branches: BranchType[] = response.Records.map((branch: Branch) => ({
          id: branch.Id,
          sequenceId: branch.SequenceId,
          companyId: branch.CompanyId,
          companyName: branch.CompanyName,
          branchName : branch.BranchName,
          address: branch.Address,
          phoneNumber: branch.PhoneNumber,
          optionalPhoneNumber: branch.OptionalPhoneNumber,
          email: branch.Email,
          isActive: branch.IsActive,
          selected: false
        }));
        
        this.tableService.setItems(branches, branches.length);
      },
      error: (error) => {
        console.error('Error loading branches:', error);
      }
    });
  }

  // Open modal for adding new 
  openAddBranchModal(content: TemplateRef<any>) {
    this.isEditMode = false;
    this.selectedBranch = null;
    this.modalService.open(content, { size: 'lg' });
  }

  // Open modal for editing existing 
  openEditBranchModal(content: TemplateRef<any>, branch: BranchType) {
    this.isEditMode = true;
    
    // Fetch full  details by ID
    if (branch.id) {
      this.branchService.getBranchById(branch.id).subscribe({
        next: (response) => {
          console.log('Branch details response:', response);
          
          // Use 'Result' property as defined in your QueryRecordResponse class
          this.selectedBranch = response.Result;
          
          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading branch details:', error);
        }
      });
    }
  }

  // Handle save/update from the view component
  onBranchSaved(branch: Branch) {
    this.modalService.dismissAll();
    this.loadBranches(); // Reload the list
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