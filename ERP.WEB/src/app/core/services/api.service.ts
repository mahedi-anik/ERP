import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, retry } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { AlertService } from './alert.service';

@Injectable({
    providedIn: 'root'
})
export class ApiService {
    private baseUrl = `${environment.apiUrl}/api`;
    private readonly gid = environment.gid; // Add this from your AuthService

    constructor(
        private http: HttpClient,
        private notificationService: AlertService
    ) { }

    // Helper method to get the auth token
    private getToken(): string | null {
        return localStorage.getItem(this.gid + 'token');
    }

    // Helper method to create headers with auth token
    private createHeaders(contentType?: string): HttpHeaders {
        let headers = new HttpHeaders();

        // Add content type if provided
        if (contentType) {
            headers = headers.set('Content-Type', contentType);
        }

        // Add authorization token if available
        const token = this.getToken();
        if (token) {
            headers = headers.set('Authorization', `Bearer ${token}`);
        }

        return headers;
    }

    // Centralized error handling
    private handleError(error: HttpErrorResponse) {
        let errorMessage = '';

        // Handle 401 Unauthorized specifically
        if (error.status === 401) {
            errorMessage = 'Your session has expired. Please log in again.';
            this.notificationService.showErrorAlert('Authentication Error', errorMessage);
            // You might want to redirect to login page here
            // window.location.href = '/auth/login';
        }
        else if (error.error instanceof ErrorEvent || error.error?.message) {
            // Client-side or network error
            errorMessage = `${error.error.message}`;
        }
        else if (error.error?.Message) {
            // Client-side or network error
            errorMessage = `${error.error.Message}`;
        }
        else {
            // Server-side error
            errorMessage = `${error.status} - ${error.message}`;
        }

        // Don't show duplicate error for 401 if you're redirecting
        if (error.status !== 401) {
            this.notificationService.showErrorAlert('Error', errorMessage);
        }

        return throwError(() => new Error(errorMessage));
    }

    // GET request with auth token
    get<T>(endpoint: string, params?: any): Observable<T> {
        const url = `${this.baseUrl}/${endpoint}`;
        const headers = this.createHeaders();

        // Convert params object to HttpParams if it exists
        let httpParams = new HttpParams();
        if (params) {
            Object.keys(params).forEach(key => {
                if (params[key] !== undefined && params[key] !== null) {
                    httpParams = httpParams.set(key, params[key]);
                }
            });
        }

        return this.http.get<T>(url, {
            params: httpParams,
            headers
        }).pipe(
            retry(1), // Retry failed request once
            catchError((error) => this.handleError(error))
        );
    }

    // POST request (with JSON body) and auth token
    post<T>(endpoint: string, payload: any): Observable<T> {
        const url = `${this.baseUrl}/${endpoint}`;
        const headers = this.createHeaders('application/json');

        return this.http.post<T>(url, payload, { headers })
            .pipe(
                catchError((error) => this.handleError(error))
            );
    }

    // POST request for form URL-encoded data with auth token
    postFormUrlEncodedData<T>(endpoint: string, formData: any): Observable<T> {
        let body = new HttpParams();

        // Convert form data object to URL-encoded string
        for (const key in formData) {
            if (formData.hasOwnProperty(key)) {
                body = body.set(key, formData[key]);
            }
        }

        const url = `${this.baseUrl}/${endpoint}`;
        const headers = this.createHeaders('application/x-www-form-urlencoded');

        return this.http.post<T>(url, body.toString(), { headers })
            .pipe(
                catchError((error) => this.handleError(error))
            );
    }

    // PUT request (with JSON body) and auth token
    put<T>(endpoint: string, payload: any): Observable<T> {
        const url = `${this.baseUrl}/${endpoint}`;
        const headers = this.createHeaders('application/json');

        return this.http.put<T>(url, payload, { headers })
            .pipe(
                catchError((error) => this.handleError(error))
            );
    }

    // DELETE request with auth token
    delete<T>(endpoint: string): Observable<T> {
        const url = `${this.baseUrl}/${endpoint}`;
        const headers = this.createHeaders();

        return this.http.delete<T>(url, { headers })
            .pipe(
                catchError((error) => this.handleError(error))
            );
    }

    //  file downloads
   // Add this method to your ApiService class
getFile(endpoint: string, params?: any): Observable<Blob> {
    const url = `${this.baseUrl}/${endpoint}`;
    const headers = this.createHeaders();
    
    // Remove Accept header that expects JSON
    headers.delete('Accept');
    
    let httpParams = new HttpParams();
    if (params) {
        Object.keys(params).forEach(key => {
            if (params[key] !== undefined && params[key] !== null && params[key] !== '') {
                httpParams = httpParams.set(key, params[key].toString());
            }
        });
    }
    
    console.log('File Download Request URL:', `${url}?${httpParams.toString()}`);
    
    return this.http.get(url, {
        params: httpParams,
        headers: headers,
        responseType: 'blob'  // Important: This tells Angular to expect binary data
    }).pipe(
        catchError((error) => this.handleFileError(error))
    );
}

// Add error handler for file downloads
private handleFileError(error: HttpErrorResponse) {
    console.error('File download error:', error);
    
    let errorMessage = '';
    
    if (error.status === 400) {
        // Try to read the error response as text
        if (error.error instanceof Blob) {
            // If error is blob, read it as text to get the error message
            const reader = new FileReader();
            reader.onload = (e: any) => {
                const errorText = e.target.result;
                try {
                    const errorJson = JSON.parse(errorText);
                    errorMessage = errorJson.title || errorJson.message || 'Bad Request';
                } catch {
                    errorMessage = errorText;
                }
                this.notificationService.showErrorAlert('Error', errorMessage);
            };
            reader.readAsText(error.error);
        } else {
            errorMessage = error.error?.title || error.error?.message || 'Invalid request';
            this.notificationService.showErrorAlert('Error', errorMessage);
        }
    } else if (error.status === 401) {
        errorMessage = 'Your session has expired. Please log in again.';
        this.notificationService.showErrorAlert('Authentication Error', errorMessage);
    } else {
        errorMessage = `${error.status} - ${error.message}`;
        this.notificationService.showErrorAlert('Error', errorMessage);
    }
    
    return throwError(() => new Error(errorMessage));
}

}