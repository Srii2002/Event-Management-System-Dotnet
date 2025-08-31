import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { BookService } from '../services/book.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

 
@Component({
  selector: 'app-cart',
  standalone:true,
  imports:[FormsModule,CommonModule],
  templateUrl: './cart.component.html',
  styleUrls: ['./cart.component.css']
})
export class CartComponent implements OnInit {
  booking: any;
 
  constructor(
    private bookingService: BookService,
    private route: ActivatedRoute,
    private router: Router
  ) {}
 
ngOnInit(): void {
  const bookingId = Number(this.route.snapshot.paramMap.get('id'));
  console.log("Cart page bookingId:", bookingId);
 
  this.bookingService.getBookingById(bookingId).subscribe({
    next: (res) => {
      console.log("loaded booking : ",res);
      this.booking = res;
    },
    error: (err) => {
      console.error("Failed to load booking", err);
      alert("Failed to load booking");
    }
  });
}
 
goToPayment(): void {
  this.router.navigate(['/payment', this.booking.id]);
}
}