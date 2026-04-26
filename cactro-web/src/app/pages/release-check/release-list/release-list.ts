import { Component, EventEmitter, OnInit, Output, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ApiService, Release } from '../../../services/api';
import { NewReleaseDialog } from '../new-release-dialog/new-release-dialog';

@Component({
    selector: 'app-release-list',
    standalone: true,
    imports: [CommonModule, MatTableModule, MatButtonModule, MatIconModule, MatDialogModule, MatSnackBarModule],
    templateUrl: './release-list.html',
    styleUrl: './release-list.css'
})

export class ReleaseList implements OnInit {
    @Output() onView = new EventEmitter<Release>();

    releases: Release[] = [];
    displayedColumns = ['name', 'date', 'status', 'actions'];

    constructor(
        private api: ApiService,
        private dialog: MatDialog,
        private snackbar: MatSnackBar,
        private cdr: ChangeDetectorRef
    ) { }

    ngOnInit() {
        this.loadReleases();
    }

    loadReleases() {
        this.api.getAllReleases().subscribe(data => {
            this.releases = data;
            this.cdr.detectChanges(); // fix NG0100
        });
    }

    openNewRelease() {
        const ref = this.dialog.open(NewReleaseDialog, { width: '400px' });
        ref.afterClosed().subscribe(result => {
            if (result) this.loadReleases();
        });
    }

    view(release: Release) {
        this.onView.emit(release);
    }

    delete(id: number) {
        this.api.deleteRelease(id).subscribe(() => {
            this.snackbar.open('Release deleted', 'OK', { duration: 2000 });
            this.loadReleases();
        });
    }

    formatDate(date: string) {
        return new Date(date).toLocaleDateString('en-US', { year: 'numeric', month: 'long', day: 'numeric' });
    }

}