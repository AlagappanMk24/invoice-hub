import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface ApiRecord<T> {
  id: string;
  data: T;
  createdAt: string;
  updatedAt: string;
}

@Injectable({ providedIn: 'root' })
export class FeatureApiClient {
  private readonly http = inject(HttpClient);
  private readonly apiRoot = `${environment.apiBaseUrl}/api/v1`;

  list<T>(resource: string, search?: string): Observable<ApiRecord<T>[]> {
    let params = new HttpParams();
    if (search?.trim()) params = params.set('search', search.trim());
    return this.http.get<ApiRecord<T>[]>(`${this.apiRoot}/${resource}`, { params });
  }

  get<T>(resource: string, id: string): Observable<ApiRecord<T>> {
    return this.http.get<ApiRecord<T>>(`${this.apiRoot}/${resource}/${encodeURIComponent(id)}`);
  }

  create<T>(resource: string, data: T): Observable<ApiRecord<T>> {
    return this.http.post<ApiRecord<T>>(`${this.apiRoot}/${resource}`, { data });
  }

  update<T>(resource: string, id: string, data: T): Observable<ApiRecord<T>> {
    return this.http.put<ApiRecord<T>>(`${this.apiRoot}/${resource}/${encodeURIComponent(id)}`, { data });
  }

  remove(resource: string, id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiRoot}/${resource}/${encodeURIComponent(id)}`);
  }

  getSettings<T>(resource: string): Observable<ApiRecord<T>> {
    return this.http.get<ApiRecord<T>>(`${this.apiRoot}/${resource}`);
  }

  updateSettings<T>(resource: string, data: T): Observable<ApiRecord<T>> {
    return this.http.put<ApiRecord<T>>(`${this.apiRoot}/${resource}`, { data });
  }
}
