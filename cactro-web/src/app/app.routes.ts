import { Routes } from '@angular/router';
import { ReleaseCheck } from './pages/release-check/release-check';

export const routes: Routes = [
    { path: '', redirectTo: 'release-check', pathMatch: 'full' },
    { path: 'release-check', component: ReleaseCheck }
];
