import { ErrorHandler, Injectable, NgZone, inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';

@Injectable()
export class GlobalErrorHandler implements ErrorHandler {
    handleError(error: any) {
        console.error('An error occurred:', error);

        // TODO:
        // toastService.showError(error.message || 'An unexpected error occurred');
    }
}
