import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReleaseList } from './release-list/release-list';
import { ReleaseDetail } from './release-detail/release-detail';
import { ApiService, Release } from '../../services/api';

@Component({
  selector: 'app-release-check',
  standalone: true,
  imports: [CommonModule, ReleaseList, ReleaseDetail],
  templateUrl: './release-check.html',
  styleUrl: './release-check.css',
})
export class ReleaseCheck {
  selectedRelease: Release | null = null;

  onViewRelease(release: Release) {
    this.selectedRelease = release;
  }

  onBack() {
    this.selectedRelease = null;
  }

  onReleaseDeleted() {
    this.selectedRelease = null;
  }
}