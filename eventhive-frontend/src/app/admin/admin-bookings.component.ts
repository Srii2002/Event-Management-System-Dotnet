import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BookService } from '../services/book.service';
 
@Component({
  selector: 'app-admin-bookings',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-bookings.html'
})
export class AdminBookingsComponent implements OnInit {
  bookings: any[] = [];
  error = '';
 
  constructor(private bookService: BookService) {}
 
  ngOnInit(): void {
    this.bookService.getAllBookings().subscribe({
      next: (res) => this.bookings = res,
      error: () => this.error = '⚠️ Failed to load bookings'
    });
  }
}
 