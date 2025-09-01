import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
 
@Injectable({
  providedIn: 'root'
})
export class BookService {
  private apiUrl = `${environment.apiUrl}/bookings`;
 
  constructor(private http: HttpClient) {}
 
createBooking(eventId: number, quantity: number) {
  return this.http.post<any>(`${this.apiUrl}`, { eventId, quantity });
}
 
 
  // ✅ Get current logged-in user's bookings
  myBookings(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/mine`);
  }
 
  // ✅ Admin: Get all bookings
  getAllBookings(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/all`);
  }
 
  // ✅ Get booking by ID (needed for payment)
  getBookingById(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }
 
  // ✅ Admin: Get revenue by category
  getRevenueByCategory(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/revenue`);
  }
  searchBookings(user: string, ev: string): Observable<any[]> {
  let params: any = {};
  if (user) params.user = user;
  if (ev) params.ev = ev;
 
  return this.http.get<any[]>(`${this.apiUrl}/search`, { params });
}
 
  // ✅ NEW: Mark booking as paid (after successful payment)
  markAsPaid(bookingId: number): Observable<any> {
  return this.http.put<any>(`${this.apiUrl}/${bookingId}/pay`, {});
}
}
 