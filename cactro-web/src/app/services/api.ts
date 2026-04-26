import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../environments/environment.development';
import { Observable } from 'rxjs';

// Interfaces
export interface Step {
    stepIndex: number;
    stepName: string;
    isCompleted: boolean;
}

export interface Release {
    id: number;
    name: string;
    date: string;
    additionalInfo?: string;
    status: 'planned' | 'ongoing' | 'done';
    steps: Step[];
}

export interface CreateReleaseDto {
    name: string;
    date: string;
    additionalInfo?: string;
}

export interface UpdateReleaseDto {
    name: string;
    date: string;
    additionalInfo?: string;
    steps: { stepIndex: number; isCompleted: boolean }[];
}

@Injectable({ providedIn: 'root' })
export class ApiService {
    private baseUrl = environment.apiUrl;

    constructor(private http: HttpClient) { }

    // Test
    ping(): Observable<string> {
        return this.http.get<string>(`${this.baseUrl}/releases/ping`);
    }

    // Get all releases
    getAllReleases(): Observable<Release[]> {
        return this.http.get<Release[]>(`${this.baseUrl}/releases`);
    }

    // Get single release
    getReleaseById(id: number): Observable<Release> {
        return this.http.get<Release>(`${this.baseUrl}/releases/${id}`);
    }

    // Create release
    createRelease(dto: CreateReleaseDto): Observable<Release> {
        return this.http.post<Release>(`${this.baseUrl}/releases`, dto);
    }

    // Update release
    updateRelease(id: number, dto: UpdateReleaseDto): Observable<Release> {
        return this.http.put<Release>(`${this.baseUrl}/releases/${id}`, dto);
    }

    // Delete release
    deleteRelease(id: number): Observable<void> {
        return this.http.delete<void>(`${this.baseUrl}/releases/${id}`);
    }
}