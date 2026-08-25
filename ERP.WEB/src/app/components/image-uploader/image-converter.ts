import { DomSanitizer, SafeUrl } from '@angular/platform-browser';
import { FileUploadRequest } from '../file-upload/file-upload-request';


export class ImageConverter {
    constructor(private sanitizer: DomSanitizer) { }

    public static dataURLToBase64(dataURL: string, fileName: string = ''): FileUploadRequest | null {
        //try {
        if (!dataURL || dataURL.length == 0) {
            return null;
        }

        var parts = dataURL.split(';base64,');
        var contentType = parts[0].split(":")[1];
        var fileUpload = new FileUploadRequest();
        fileUpload.FileName = fileName;
        fileUpload.FileType = contentType;
        fileUpload.FileStream = parts[1];
        return fileUpload;
        //}
        //catch (error) {
        //    console.log(error);
        //}
    }

    public static downloadFile(file: FileUploadRequest): void {
        const blob = this.ConvertBase64toBlob(file.FileStream); //new Blob([file], { type: file.type });

        const downloadLink = document.createElement('a');
        downloadLink.href = window.URL.createObjectURL(blob);
        downloadLink.download = file.FileName;
        document.body.appendChild(downloadLink);
        downloadLink.click();
        document.body.removeChild(downloadLink);
    }

    // One could simply use Canvas#toBlob method instead, but it's just to show
    // that it can be done using result of SignaturePad#toDataURL.
    public static dataURLToBlob(dataURL: string) {
        // Code taken from https://github.com/ebidel/filer.js
        var parts = dataURL.split(';base64,');
        var contentType = parts[0].split(":")[1];
        var raw = window.atob(parts[1]);
        var rawLength = raw.length;
        var uInt8Array = new Uint8Array(rawLength);

        for (var i = 0; i < rawLength; ++i) {
            uInt8Array[i] = raw.charCodeAt(i);
        }
        // const blob = new Blob([byteArray], { type: 'application/octet-stream' });
        return new Blob([uInt8Array], { type: contentType });
    }

    public static ConvertBase64toBlob(b64Data: string, sliceSize: number = 512) {
        const byteCharacters = atob(b64Data);
        return this.ConvertBinaryToBlob(byteCharacters, sliceSize);
    }

    public static ConvertBinaryToBlob(byteCharacters: string, sliceSize: number = 512) {
        const byteArrays: any[] = [];

        for (let offset = 0; offset < byteCharacters.length; offset += sliceSize) {
            const slice = byteCharacters.slice(offset, offset + sliceSize);

            const byteNumbers = new Array(slice.length);
            for (let i = 0; i < slice.length; i++) {
                byteNumbers[i] = slice.charCodeAt(i);
            }

            const byteArray = new Uint8Array(byteNumbers);
            byteArrays.push(byteArray);
        }

        const blob = new Blob(byteArrays);
        return blob;
    }

    public static convertBase64ToImageUrl(base64Image: string, imageType = 'image/jpeg'): string | null {
        if (!base64Image)
            return null;

        const byteCharacters = atob(base64Image);
        const byteNumbers = new Array(byteCharacters.length);

        for (let i = 0; i < byteCharacters.length; i++) {
            byteNumbers[i] = byteCharacters.charCodeAt(i);
        }

        const byteArray = new Uint8Array(byteNumbers);
        const blob = new Blob([byteArray], { type: imageType }); // Change the image type as per your Base64 content

        const imageUrl = URL.createObjectURL(blob);
        return imageUrl; //this.sanitizer.bypassSecurityTrustUrl(imageUrl);
    }
}
