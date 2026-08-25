import { Component, Input } from '@angular/core';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { CommonModule } from '@angular/common';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';

@Component({
    selector: 'file-preview-dialog',
    templateUrl: './file-preview-dialog.component.html',
    styleUrls: ['./file-preview-dialog.component.sass'],
    standalone: true,
    imports: [CommonModule]
})
export class FilePreviewDialogComponent {
    @Input() fileName!: string;
    @Input() fileType!: string;
    @Input() fileStream!: string;

    safeFileStream: SafeResourceUrl | null = null;
    safePdfSrc: SafeResourceUrl | null = null;

    constructor(
        private sanitizer: DomSanitizer,
        public activeModal: NgbActiveModal
    ) {}

    ngOnInit() {
        // For image and pdf file types, sanitize the fileStream
        if (this.fileType.startsWith('image/')) {
            this.safeFileStream = this.sanitizer.bypassSecurityTrustResourceUrl(`data:${this.fileType};base64,${this.fileStream}`);
        } else if (this.fileType === 'application/pdf') {
            this.safePdfSrc = this.sanitizer.bypassSecurityTrustResourceUrl(`data:application/pdf;base64,${this.fileStream}`);
        }
    }

    close(): void {
        this.activeModal.close();
    }
}
