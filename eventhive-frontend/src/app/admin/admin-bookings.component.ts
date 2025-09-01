import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BookService } from '../services/book.service';
import { FormsModule } from '@angular/forms';
 
@Component({
  selector: 'app-admin-bookings',
  standalone: true,
  imports: [CommonModule,FormsModule],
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
     this.loadBookings();
  }
  searchUser: string = '';
searchEvent: string = '';
 
searchBookings() {
  this.bookService.searchBookings(this.searchUser, this.searchEvent).subscribe({
    next: res => this.bookings = res,
    error: err => console.error("Failed to search bookings", err)
  });
}

 
loadBookings() {
  this.bookService.getAllBookings().subscribe({
    next: res => this.bookings = res,
    error: err => console.error("Failed to load bookings", err)
  });
}
}
 