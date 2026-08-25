import { Component, Input, Output, EventEmitter, OnInit, ViewChild, OnChanges, SimpleChanges } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Product } from '../../../types/product';
import { ProductService } from '../../../services/product-service';
import { Branch, BranchSearchOption } from '../../../../company/types/branch';
import { BranchService } from '../../../../company/services/branch-service';
import { ProductBrand, ProductBrandSearchOption } from '../../../types/product-brand';
import { ProductBrandService } from '../../../services/product-brand-service';
import { ProductCategory, ProductCategorySearchOption } from '../../../types/product-category';
import { ProductCategoryService } from '../../../services/product-category-service';
import { UOM, UOMSearchOption } from '../../../types/uom';
import { UomService } from '../../../services/uom-service';
import { FilePondModule, registerPlugin } from 'ngx-filepond';
import FilePondPluginImagePreview from 'filepond-plugin-image-preview';
import FilePondPluginFileValidateType from 'filepond-plugin-file-validate-type';
import { FilePond, FilePondFile } from 'filepond';

// Register plugins
registerPlugin(FilePondPluginImagePreview, FilePondPluginFileValidateType);

@Component({
  selector: 'app-product-view',
  imports: [FormsModule, CommonModule, FilePondModule],
  templateUrl: './product-view.html',
  styleUrl: './product-view.scss'
})
export class ProductView implements OnInit, OnChanges {
  @ViewChild('productFormRef') productFormRef!: NgForm;
  @ViewChild('filePond') filePond: any;

  @Input() product: Product | null = null;
  @Input() isEditMode: boolean = false;
  @Output() productSaved = new EventEmitter<Product>();
  @Output() cancel = new EventEmitter<void>();

  productForm: Product = new Product();
  branches: Branch[] = [];
  categories: ProductCategory[] = [];
  brands: ProductBrand[] = [];
  measurements: UOM[] = [];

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

  constructor(
    private productService: ProductService,
    private branchService: BranchService,
    private categoryService: ProductCategoryService,
    private brandService: ProductBrandService,
    private uomService: UomService
  ) { }

  ngOnInit() {
    this.initializeForm();
    this.loadActiveBranches();
    this.loadActiveCategories();
    this.loadActiveBrands();
    this.loadActiveUOMs();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['product'] && changes['product'].currentValue) {
      this.initializeForm();
    }
  }

  initializeForm() {
    if (this.product) {
      // Create a copy of the company object
      this.productForm = { ...this.product };

      // Set existing logo URL for FilePond
      if (this.product.ImageURL) {
        this.existingLogoUrl = this.getFullLogoUrl(this.product.ImageURL);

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
      this.productForm = new Product();
      this.pondFiles = [];
      this.existingLogoUrl = null;
    }
  }
  loadActiveBranches() {
    const searchOption = new BranchSearchOption('BranchName', 'asc');
    this.branchService.getBranches(searchOption).subscribe({
      next: (response) => {
        this.branches = response.Records.filter(c => c.IsActive === true);
      },
      error: (err) => console.error('Error loading branches', err)
    });
  }
  loadActiveCategories() {
    const searchOption = new ProductCategorySearchOption('CategoryName', 'asc');
    this.categoryService.getProductCategories(searchOption).subscribe({
      next: (response) => {
        this.categories = response.Records.filter(c => c.IsActive === true);
      },
      error: (err) => console.error('Error loading categories', err)
    });
  }
  loadActiveBrands() {
    const searchOption = new ProductBrandSearchOption('BrandName', 'asc');
    this.brandService.getProductBrands(searchOption).subscribe({
      next: (response) => {
        this.brands = response.Records.filter(c => c.IsActive === true);
      },
      error: (err) => console.error('Error loading brands', err)
    });
  }
  loadActiveUOMs() {
    const searchOption = new UOMSearchOption('MeasurementName', 'asc');
    this.uomService.getUOMs(searchOption).subscribe({
      next: (response) => {
        this.measurements = response.Records.filter(c => c.IsActive === true);
      },
      error: (err) => console.error('Error loading UOM', err)
    });
  }
  onCategoryChange() {
    const selected = this.categories.find(c => c.Id === this.productForm.ProductCategoryId);
    if (selected) {
      this.productForm.CategoryName = selected.CategoryName;
    }
  }
  onBranchChange() {
    const selected = this.branches.find(c => c.Id === this.productForm.BranchId);
    if (selected) {
      this.productForm.BranchName = selected.BranchName;
    }
  }
  onBrandChange() {
    const selected = this.brands.find(c => c.Id === this.productForm.ProductBrandId);
    if (selected) {
      this.productForm.BrandName = selected.BrandName;
    }
  }
  onMeasurementChange() {
    const selected = this.measurements.find(c => c.Id === this.productForm.UnitMeasurementId);
    if (selected) {
      this.productForm.MeasurementName = selected.MeasurementName;
    }
  }

  getFullLogoUrl(logoPath: string): string {
    if (!logoPath) return '';
    // Adjust this based on your API URL structure
    return logoPath.startsWith('http') ? logoPath : `/api/${logoPath}`;
  }

  async onSubmit() {
  if (!this.productFormRef.valid) {
    Object.keys(this.productFormRef.controls).forEach(key => {
      this.productFormRef.controls[key].markAsTouched();
    });
    return;
  }

  // Create a copy of the form data
  const productData: any = {
    Id: this.productForm.Id,
    BranchId: this.productForm.BranchId,
    UnitMeasurementId: this.productForm.UnitMeasurementId,
    ProductCategoryId: this.productForm.ProductCategoryId,
    ProductBrandId: this.productForm.ProductBrandId,
    ProductName: this.productForm.ProductName,
    ShortName: this.productForm.ShortName,
    Code: this.productForm.Code,
    BuyingPrice: this.productForm.BuyingPrice,
    SellingPrice: this.productForm.SellingPrice,
    VAT: this.productForm.VAT,
    IsActive: this.productForm.IsActive,
    LogoPath: this.productForm.ImageURL
  };

  // If there's a new file, convert it to Base64
  if (this.uploadedFile) {
    try {
      const base64Logo = await this.fileToBase64(this.uploadedFile);
      productData.LogoBase64 = base64Logo;
      productData.LogoFileName = this.uploadedFile.name;
      productData.LogoContentType = this.uploadedFile.type;
    } catch (error) {
      console.error('Error converting file to base64:', error);
    }
  }

  if (this.isEditMode) {
    if (!this.productForm.Id) {
      console.error('Product ID is missing');
      return;
    }

    this.productService.updateProduct(this.productForm.Id, productData).subscribe({
      next: (response) => {
        console.log('Product updated successfully:', response);
        this.productSaved.emit(response.Result);
      },
      error: (error) => {
        console.error('Error updating product:', error);
      }
    });
  } else {
    this.productService.createProduct(productData).subscribe({
      next: (response) => {
        console.log('Product created successfully:', response);
        this.productSaved.emit(response.Result);
      },
      error: (error) => {
        console.error('Error creating product:', error);
      }
    });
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
      this.productForm.ImageURL = '';
      this.existingLogoUrl = null;
    }
  }

  onFileRemoved(event: any) {
    console.log('File removed');
    this.uploadedFile = null;
    this.productForm.ImageURL = '';
    this.existingLogoUrl = null;
    this.pondFiles = [];
  }

  // Helper method to check if we have a logo
  hasLogo(): boolean {
    return !!(this.uploadedFile || this.existingLogoUrl || this.productForm.ImageURL);
  }

  // Clean up on destroy
  ngOnDestroy() {
    // Any cleanup needed
  }
}