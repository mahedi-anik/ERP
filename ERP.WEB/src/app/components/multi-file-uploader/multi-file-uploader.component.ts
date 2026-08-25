import { Component, Input, OnInit, forwardRef } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { FilePreviewDialogComponent } from '../file-preview-dialog/file-preview-dialog.component';
import { FileUploadRequest } from '../file-upload/file-upload-request';
import { ImageConverter } from '../image-uploader/image-converter';

@Component({
    selector: 'multi-file-uploader',
    templateUrl: './multi-file-uploader.component.html',
    styleUrls: ['./multi-file-uploader.component.scss'],
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule],
    providers: [
        {
            provide: NG_VALUE_ACCESSOR,
            useExisting: forwardRef(() => MultiFileUploaderComponent),
            multi: true,
        },
    ],
})
export class MultiFileUploaderComponent implements ControlValueAccessor, OnInit {
    @Input() placeholder: string = 'No file selected';
    @Input() accept: string = ''; // Accept all file types (leave it empty or undefined)

    //uploadedFileName: string = '';
    //imageUrl: string | null = null;
    //dropdownVisible: boolean = false;

    uploadedFiles: FileUploadRequest[] = [];


    constructor(private modalService: NgbModal) { }

    onChange: any = () => { };
    onTouched: any = () => { };

    ngOnInit(): void { }

    onFileSelected(event: any): void {
        const files: FileList = event.target.files;
        if (files && files.length > 0) {
            this.handleFiles(files);
        }
    }

    onDrop(event: DragEvent): void {
        event.preventDefault();
        const files: FileList = event.dataTransfer!.files;
        if (files && files.length > 0) {
            this.handleFiles(files);
        }
    }

    onDragOver(event: DragEvent): void {
        event.preventDefault();
    }

    handleFiles(files: FileList): void {
        for (let i = 0; i < files.length; i++) {
            const file: File = files[i];
            this.fileToBase64String(file);
        }
    }

    fileToBase64String(file: File) {
        const reader = new FileReader();
        reader.readAsDataURL(file);
        reader.onload = () => {
            // The result will be a base64 string
            const base64String = reader.result as string;
            this.addFilestreamToList(file.name, base64String);
        };
    }

    addFilestreamToList(fileName: string, base64String: string) {
        let uploadedFile = ImageConverter.dataURLToBase64(base64String, fileName);
        if (uploadedFile) {
            this.uploadedFiles.push(uploadedFile);
        }
    }

    downloadFile(file: FileUploadRequest): void {
        ImageConverter.downloadFile(file);
    }

    removeFile(file: FileUploadRequest): void {
        const index = this.uploadedFiles.indexOf(file);
        if (index !== -1) {
            this.uploadedFiles.splice(index, 1);
        }
    }

    openPreview(file: FileUploadRequest) {
        const modalRef = this.modalService.open(FilePreviewDialogComponent, {
            size: 'lg',
            centered: true
        });
        modalRef.componentInstance.fileName = file.FileName;
        modalRef.componentInstance.fileType = file.FileType;
        modalRef.componentInstance.fileStream = file.FileStream;
    }

    // Implement ControlValueAccessor methods
    writeValue(value: FileUploadRequest[]): void {
        if (value) {
            this.uploadedFiles = value;
            //this.uploadedFileName = value.FileName;
            //this.imageUrl = ImageConverter.convertBase64ToImageUrl(value.FileStream, value.FileType); // URL.createObjectURL(value);
        }
        //else {
        //    this.deleteFile();
        //}
    }

    registerOnChange(fn: any): void {
        this.onChange = fn;
    }

    registerOnTouched(fn: any): void {
        this.onTouched = fn;
    }
}
