
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Rack {
  id: string;
  name: string;
  location: string | null;
}

@Injectable({
  providedIn: 'root'
})
export class RackService {

  private apiUrl = '/api/racks';

  constructor(private http: HttpClient) {}

  getRacks(): Observable<Rack[]> {
    return this.http.get<Rack[]>(this.apiUrl);
  }

  createRack(rack: Omit<Rack, 'id'>): Observable<Rack> {
    return this.http.post<Rack>(this.apiUrl, rack);
  }

  updateRack(id: string, rack: Omit<Rack, 'id'>): Observable<Rack> {
    return this.http.put<Rack>(`${this.apiUrl}/${id}`, rack);
  }

  deleteRack(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
