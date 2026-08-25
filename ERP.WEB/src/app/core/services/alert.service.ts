import { Injectable } from '@angular/core';
import { ToastrService } from 'ngx-toastr';

@Injectable({
	providedIn: 'root',
})
export class AlertService {
	defaultOptions = { timeOut: 4000, progressBar: true };

	constructor(private toastr: ToastrService) {
	}

	showSuccessAlert(message: string, title: string = 'Success') {
		this.toastr.success(message, title, this.defaultOptions);
	}

	showErrorAlert(message: string, title: string = 'Error') {
		this.toastr.error(message, title, this.defaultOptions);
	}

	showInfoAlert(message: string, title: string = 'Info') {
		this.toastr.info(message, title, this.defaultOptions);
	}

	showWarningAlert(message: string, title: string = 'Warning') {
		this.toastr.warning(message, title, this.defaultOptions);
	}
}
