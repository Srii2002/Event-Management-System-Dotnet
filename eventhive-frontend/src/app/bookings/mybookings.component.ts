import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BookService } from '../services/book.service';   // ✅ updated path
import { FormsModule } from '@angular/forms';
 
@Component({
  selector: 'app-mybookings',
  standalone: true,
  templateUrl: './mybookings.html',
  imports: [CommonModule,FormsModule]
})
export class MyBookingsComponent implements OnInit {
  bookings: any[] = [];
 
  constructor(private bookService: BookService) {}
 
  ngOnInit(): void {
    this.bookService.myBookings().subscribe({
      next: res => this.bookings = res,
      error: () => this.bookings = []
    });
  }
}
 