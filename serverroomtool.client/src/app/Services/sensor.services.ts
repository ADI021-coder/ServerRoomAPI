
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Sensor {
  id: string;
  name: string;
  type: string;
  value: number;
  unit: string;
  threshold: number;
  serverId: string;
}

@Injectable({
  providedIn: 'root'
})
export class SensorService {

  private apiUrl = '/api/sensors';

  constructor(private http: HttpClient) {}

  getSensors(): Observable<Sensor[]> {
    return this.http.get<Sensor[]>(this.apiUrl);
  }

  createSensor(sensor: Omit<Sensor, 'id'>): Observable<Sensor> {
    return this.http.post<Sensor>(this.apiUrl, sensor);
  }

  updateSensor(id: string, sensor: Omit<Sensor, 'id'>): Observable<Sensor> {
    return this.http.put<Sensor>(`${this.apiUrl}/${id}`, sensor);
  }

  deleteSensor(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
