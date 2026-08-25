import { Component, Input, Output, EventEmitter, OnInit, ViewChild, OnChanges, SimpleChanges } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { UOM } from '../../../types/uom';
import { UomService } from '../../../services/uom-service';


@Component({
  selector: 'app-uom-view',
  imports: [FormsModule, CommonModule],
  templateUrl: './uom-view.html',
  styleUrl: './uom-view.scss'
})
export class UomView implements OnInit, OnChanges {
  @ViewChild('uomFormRef') uomFormRef!: NgForm;

  @Input() uom: UOM | null = null;
  @Input() isEditMode: boolean = false;
  @Output() uomSaved = new EventEmitter<UOM>();
  @Output() cancel = new EventEmitter<void>();

  uomForm: UOM = new UOM();

  constructor(
    private uomService: UomService
  ) { }

  ngOnInit() {
    this.initializeForm();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['uom'] && changes['uom'].currentValue) {
      this.initializeForm();
    }
  }

  initializeForm() {
    if (this.uom) {
      // Create a copy of the company object
      this.uomForm = { ...this.uom };
    } else {
      this.uomForm = new UOM();
    }
  }

  async onSubmit() {
    if (!this.uomFormRef.valid) {
      Object.keys(this.uomFormRef.controls).forEach(key => {
        this.uomFormRef.controls[key].markAsTouched();
      });
      return;
    }

    // Create a copy of the form data
    const uomData: any = {
      Id: this.uomForm.Id,
      SequenceId: this.uomForm.SequenceId,
      MeasurementName: this.uomForm.MeasurementName,
      Description: this.uomForm.Description,
      IsActive: this.uomForm.IsActive,
    };


    if (this.isEditMode) {
      if (!this.uomForm.Id) {
        console.error('UOM ID is missing');
        return;
      }

      this.uomService.updateUOM(this.uomForm.Id, uomData).subscribe({
        next: (response) => {
          console.log('UOM updated successfully:', response);
          this.uomSaved.emit(response.Result);
        },
        error: (error) => {
          console.error('Error updating Branch:', error);
        }
      });
    } else {
      this.uomService.createUOM(uomData).subscribe({
        next: (response) => {
          this.uomSaved.emit(response.Result);
        },
        error: (error) => console.error('Error creating Branch:', error)
      });
    }
  }



  onCancel() {
    this.cancel.emit();
  }

}
