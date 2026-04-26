import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ApiService, Release } from '../../../services/api';

@Component({
    selector: 'app-release-detail',
    standalone: true,
    imports: [CommonModule, FormsModule, MatCheckboxModule, MatButtonModule, MatIconModule, MatInputModule, MatFormFieldModule, MatSnackBarModule],
    templateUrl: './release-detail.html',
    styleUrl: './release-detail.css'
})
export class ReleaseDetail implements OnInit {
    @Input() release!: Release;
    @Output() onBack = new EventEmitter<void>();
    @Output() onDeleted = new EventEmitter<void>();

    name = '';
    date = '';
    additionalInfo = '';
    steps: { stepIndex: number; stepName: string; isCompleted: boolean }[] = [];

    constructor(private api: ApiService, private snackbar: MatSnackBar) { }

    ngOnInit() {
        this.name = this.release.name;
        this.date = this.release.date.substring(0, 10);
        this.additionalInfo = this.release.additionalInfo ?? '';
        this.steps = this.release.steps.map(s => ({ ...s }));
    }

    save() {
        this.api.updateRelease(this.release.id, {
            name: this.name,
            date: this.date,
            additionalInfo: this.additionalInfo,
            steps: this.steps.map(s => ({ stepIndex: s.stepIndex, isCompleted: s.isCompleted }))
        }).subscribe(() => {
            this.snackbar.open('Saved!', 'OK', { duration: 2000 });
        });
    }

    delete() {
        this.api.deleteRelease(this.release.id).subscribe(() => {
            this.onDeleted.emit();
        });
    }
}