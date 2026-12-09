
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Server {
  id: string;
  name: string;
  rackId: string;
}

@Injectable({
  providedIn: 'root'
})
export class ServerService {

  private apiUrl = '/api/servers';

  constructor(private http: HttpClient) {}

  getServers(): Observable<Server[]> {
    return this.http.get<Server[]>(this.apiUrl);
  }

  createServer(server: Omit<Server, 'id'>): Observable<Server> {
    return this.http.post<Server>(this.apiUrl, server);
  }

  updateServer(id: string, server: Omit<Server, 'id'>): Observable<Server> {
    return this.http.put<Server>(`${this.apiUrl}/${id}`, server);
  }

  deleteServer(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
