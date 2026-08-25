import { Component, Input, OnInit, forwardRef } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { FileUploadRequest } from '../file-upload/file-upload-request';
import { ImageConverter } from './image-converter';

@Component({
    selector: 'image-uploader',
    templateUrl: './image-uploader.component.html',
    styleUrls: ['./image-uploader.component.scss'],
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule],
    providers: [
        {
            provide: NG_VALUE_ACCESSOR,
            useExisting: forwardRef(() => ImageUploaderComponent),
            multi: true,
        },
    ],
})
export class ImageUploaderComponent implements ControlValueAccessor, OnInit {
    @Input() placeholder: string = 'No file selected';
    @Input() accept: string = 'image/*';

    uploadedFileName: string = '';
    imageUrl: string | null = null;

    uploadedFile: FileUploadRequest | null = null;
    onChange: any = () => { };
    onTouched: any = () => { };

    ngOnInit(): void { }

    // Handle file selection
    onFileSelect(event: Event): void {
        const fileInput = event.target as HTMLInputElement;
        if (fileInput.files && fileInput.files.length > 0) {
            let file = fileInput.files[0];
            this.uploadedFileName = file.name;

            //// Preview image
            //this.imageUrl = URL.createObjectURL(file);
            //// Notify the form control about the change
            //this.onChange(this.file);
            //this.onTouched();

            var reader = new FileReader();
            reader.onloadend = (e) => {
                this.imageUrl = reader.result as string;
                this.uploadedFile = ImageConverter.dataURLToBase64(this.imageUrl, this.uploadedFileName);

                this.onChange(this.uploadedFile);
                this.onTouched();
            }
            reader.readAsDataURL(file);
        }
    }

    // Handle file deletion
    deleteFile(): void {
        this.uploadedFile = null;
        this.uploadedFileName = '';
        this.imageUrl = null;

        // Notify form control
        this.onChange(null);
        this.onTouched();
    }

    // Open Bootstrap modal to view the image
    openImageModal(): void {
        if (this.imageUrl) {
            // Use Bootstrap's modal API
            const modalElement = document.getElementById('imagePreviewModal');
            if (modalElement) {
                const modal = new (window as any).bootstrap.Modal(modalElement);
                modal.show();
            }
        }
    }

    // Implement ControlValueAccessor methods
    writeValue(value: FileUploadRequest): void {
        if (value) {
            this.uploadedFile = value;
            this.uploadedFileName = value.FileName;
            this.imageUrl = ImageConverter.convertBase64ToImageUrl(value.FileStream, value.FileType); // URL.createObjectURL(value);
        } else {
            this.deleteFile();
        }
    }

    registerOnChange(fn: any): void {
        this.onChange = fn;
    }

    registerOnTouched(fn: any): void {
        this.onTouched = fn;
    }
}
