import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ApiService } from '../../../services/api';

@Component({
    selector: 'app-new-release-dialog',
    standalone: true,
    imports: [CommonModule, FormsModule, MatDialogModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatSnackBarModule],
    template: `
    <h2 mat-dialog-title>New Release</h2>
    <mat-dialog-content>
      <mat-form-field appearance="outline" style="width:100%">
        <mat-label>Release Name</mat-label>
        <input matInput [(ngModel)]="name" placeholder="e.g. Version 1.2.0" />
      </mat-form-field>

      <mat-form-field appearance="outline" style="width:100%">
        <mat-label>Date</mat-label>
        <input matInput type="date" [(ngModel)]="date" />
      </mat-form-field>

      <mat-form-field appearance="outline" style="width:100%">
        <mat-label>Additional Info (optional)</mat-label>
        <textarea matInput [(ngModel)]="additionalInfo" rows="3"></textarea>
      </mat-form-field>
    </mat-dialog-content>

    <mat-dialog-actions align="end">
      <button mat-button (click)="dialogRef.close()">Cancel</button>
      <button mat-flat-button (click)="create()" class="save-btn">Create</button>
    </mat-dialog-actions>
  `,
    styles: [`.save-btn { background: #6c63ff; color: white; }`]
})
export class NewReleaseDialog {
    name = '';
    date = '';
    additionalInfo = '';

    constructor(public dialogRef: MatDialogRef<NewReleaseDialog>, private api: ApiService, private snackbar: MatSnackBar) { }

    create() {
        if (!this.name || !this.date) return;
        this.api.createRelease({ name: this.name, date: this.date, additionalInfo: this.additionalInfo })
            .subscribe(() => {
                this.snackbar.open('Release created!', 'OK', { duration: 2000 });
                this.dialogRef.close(true);
            });
    }
}