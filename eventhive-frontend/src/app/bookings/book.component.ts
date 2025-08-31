import { Component } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { BookService } from '../services/book.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
 
@Component({
  selector: 'app-book',
  standalone: true,
  templateUrl: './book.html',
  imports:[FormsModule,CommonModule],
})
export class BookComponent {
  eventId!: number;
  quantity: number = 1;
  message: string = '';
 
  constructor(
    private route: ActivatedRoute,
    private bookService: BookService,
    private router: Router
  ) {}
 
ngOnInit(): void {
  this.route.paramMap.subscribe(params => {
    this.eventId = Number(params.get('eventId'));  // 👈 must match app.routes.ts
    console.log("EventId from route:", this.eventId);
  });
}
 
  addToCart() {
    console.log("Sending booking request:", { eventId: this.eventId, quantity: this.quantity });
 
   this.bookService.createBooking(this.eventId, this.quantity).subscribe({
  next: (res) => {
    console.log("Booking success:", res);
 
    const bookingId = res.bookingId; // from backend
    if (bookingId) {
      this.router.navigate(['/cart', bookingId]); // 👈 Go to cart first
    }
  },
  error: (err) => {
    console.error("Booking failed:", err);
    this.message = "Failed to add to cart.";
  }
});
  }
}
 