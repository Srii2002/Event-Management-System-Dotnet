import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
 
@Injectable({
  providedIn: 'root'
})
export class EventService {
  private apiUrl = `${environment.apiUrl}/events`;   // backend /api/events
  private bookingUrl = `${environment.apiUrl}/bookings`;
 
  constructor(private http: HttpClient) {}
 
  // Get all events
  getEvents(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }
 
  // Get event by ID
  getById(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }
 
  // Create new event
  createEvent(event: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, event);
  }
 
  // Update event
  updateEvent(id: number, event: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}`, event);
  }
 
deleteEvent(id: number): Observable<any> {
  return this.http.delete<any>(`${this.apiUrl}/${id}`);
}
 
  // Admin: get all bookings
  getAllBookings(): Observable<any[]> {
    return this.http.get<any[]>(`${this.bookingUrl}/all`);
  }
 
  // Admin: revenue
  getRevenueByCategory(): Observable<any[]> {
    return this.http.get<any[]>(`${this.bookingUrl}/revenue`);
  }
}
 