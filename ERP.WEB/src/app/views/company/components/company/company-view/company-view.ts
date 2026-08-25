import { Component, Input, Output, EventEmitter, OnInit, ViewChild, OnChanges, SimpleChanges } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Company } from '../../../types/company';
import { CompanyService } from '../../../services/company-service';
import { FilePondModule, registerPlugin } from 'ngx-filepond';
import FilePondPluginImagePreview from 'filepond-plugin-image-preview';
import FilePondPluginFileValidateType from 'filepond-plugin-file-validate-type';
import { FilePond, FilePondFile } from 'filepond';

// Register plugins
registerPlugin(FilePondPluginImagePreview, FilePondPluginFileValidateType);

@Component({
  selector: 'app-company-view',
  imports: [FormsModule, CommonModule, FilePondModule],
  templateUrl: './company-view.html',
  styleUrl: './company-view.scss'
})
export class CompanyView implements OnInit, OnChanges {
  @ViewChild('companyFormRef') companyFormRef!: NgForm;
  @ViewChild('filePond') filePond: any;

  @Input() company: Company | null = null;
  @Input() isEditMode: boolean = false;
  @Output() companySaved = new EventEmitter<Company>();
  @Output() cancel = new EventEmitter<void>();

  companyForm: Company = new Company();
  
  pondFiles: any[] = [];
  uploadedFile: File | null = null;
  existingLogoUrl: string | null = null;

  filePondConfig = {
    allowMultiple: false,
    acceptedFileTypes: ['image/png', 'image/jpeg', 'image/jpg', 'image/gif', 'image/webp'],
    maxFileSize: '2MB',
    labelIdle: 'Drag & drop logo or <span class="filepond--label-action">Browse</span>',
    imagePreviewHeight: 150,
    imageCropAspectRatio: '1:1',
    stylePanelLayout: 'compact circle',
    styleLoadIndicatorPosition: 'center bottom',
    styleProgressIndicatorPosition: 'right bottom',
    styleButtonRemoveItemPosition: 'center bottom',
    styleButtonProcessItemPosition: 'center bottom',
    server: {
      load: (source: string, load: (file: File | Blob) => void) => {
        // Load existing logo for preview when in edit mode
        if (source && source !== 'null' && source !== '') {
          fetch(source)
            .then(res => res.blob())
            .then(blob => {
              load(blob);
            })
            .catch(err => {
              console.error('Error loading logo:', err);
              load(null as any);
            });
        } else {
          load(null as any);
        }
      }
    }
  };

  constructor(private companyService: CompanyService) { }

  ngOnInit() {
    this.initializeForm();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['company'] && changes['company'].currentValue) {
      this.initializeForm();
    }
  }

  initializeForm() {
    if (this.company) {
      // Create a copy of the company object
      this.companyForm = { ...this.company };
      
      // Set existing logo URL for FilePond
      if (this.company.LogoPath) {
        this.existingLogoUrl = this.getFullLogoUrl(this.company.LogoPath);
        
        // For FilePond to load existing image, we need to set it as a file source
        if (this.existingLogoUrl) {
          this.pondFiles = [
            {
              source: this.existingLogoUrl,
              options: {
                type: 'local'
              }
            }
          ];
        }
      } else {
        this.pondFiles = [];
        this.existingLogoUrl = null;
      }
    } else {
      this.companyForm = new Company();
      this.pondFiles = [];
      this.existingLogoUrl = null;
    }
  }

  getFullLogoUrl(logoPath: string): string {
    if (!logoPath) return '';
    // Adjust this based on your API URL structure
    return logoPath.startsWith('http') ? logoPath : `/api/${logoPath}`;
  }

  async onSubmit() {
  if (!this.companyFormRef.valid) {
    Object.keys(this.companyFormRef.controls).forEach(key => {
      this.companyFormRef.controls[key].markAsTouched();
    });
    return;
  }

  // Create a copy of the form data
  const companyData: any = {
    Id: this.companyForm.Id,
    CompanyName: this.companyForm.CompanyName,
    Address: this.companyForm.Address,
    PhoneNumber: this.companyForm.PhoneNumber,
    OptionalPhoneNumber: this.companyForm.OptionalPhoneNumber || '',
    Email: this.companyForm.Email,
    Website: this.companyForm.Website || '',
    TaxId: this.companyForm.TaxId,
    IsActive: this.companyForm.IsActive,
    LogoPath: this.companyForm.LogoPath
  };

  // If there's a new file, convert it to Base64
  if (this.uploadedFile) {
    try {
      const base64Logo = await this.fileToBase64(this.uploadedFile);
      companyData.LogoBase64 = base64Logo;
      companyData.LogoFileName = this.uploadedFile.name;
      companyData.LogoContentType = this.uploadedFile.type;
    } catch (error) {
      console.error('Error converting file to base64:', error);
    }
  }

  if (this.isEditMode) {
    if (!this.companyForm.Id) {
      console.error('Company ID is missing');
      return;
    }

    this.companyService.updateCompany(this.companyForm.Id, companyData).subscribe({
      next: (response) => {
        console.log('Company updated successfully:', response);
        this.companySaved.emit(response.Result);
      },
      error: (error) => {
        console.error('Error updating company:', error);
      }
    });
  } else {
    
  }
}

// Helper method to convert File to Base64
fileToBase64(file: File): Promise<string> {
  return new Promise((resolve, reject) => {
    const reader = new FileReader();
    reader.readAsDataURL(file);
    reader.onload = () => resolve(reader.result as string);
    reader.onerror = error => reject(error);
  });
}

  onCancel() {
    this.cancel.emit();
  }

  onFilePondInit() {
    console.log('FilePond initialized');
  }

  onFileAdded(event: any) {
    console.log('File added event:', event);
    
    // Handle FilePond file add event
    if (event && event.file) {
      // Get the actual file from FilePond
      if (event.file instanceof File) {
        this.uploadedFile = event.file;
      } else if (event.file.file) {
        // Some versions of FilePond have the file in event.file.file
        this.uploadedFile = event.file.file;
      }
      
      // Clear existing logo path since we're uploading a new one
      this.companyForm.LogoPath = '';
      this.existingLogoUrl = null;
    }
  }

  onFileRemoved(event: any) {
    console.log('File removed');
    this.uploadedFile = null;
    this.companyForm.LogoPath = '';
    this.existingLogoUrl = null;
    this.pondFiles = [];
  }

  // Helper method to check if we have a logo
  hasLogo(): boolean {
    return !!(this.uploadedFile || this.existingLogoUrl || this.companyForm.LogoPath);
  }

  // Clean up on destroy
  ngOnDestroy() {
    // Any cleanup needed
  }
}