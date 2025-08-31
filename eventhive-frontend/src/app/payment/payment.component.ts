import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { BookService } from '../services/book.service';
 
@Component({
  selector: 'app-payment',
  templateUrl: './payment.component.html',
  styleUrls: ['./payment.component.css']
})
export class PaymentComponent implements OnInit {
  bookingId!: number;
  message: string = "";
 
  constructor(
    private route: ActivatedRoute,
    private bookingService: BookService,
    private router: Router
  ) {}
 
  ngOnInit(): void {
    this.bookingId = Number(this.route.snapshot.paramMap.get('id'));
    console.log("Payment page for bookingId:", this.bookingId);
  }
 
  makePayment(): void {
    this.bookingService.markAsPaid(this.bookingId).subscribe({
      next: (res) => {
        console.log("Payment success:", res);
        this.message = "Payment successful!";
        alert("Payment successful ✅");
        this.router.navigate(['/user-home']); // Redirect user dashboard
      },
      error: (err) => {
        console.error("Payment failed:", err);
        this.message = "Payment failed. Try again.";
        alert("❌ Payment failed, please retry");
      }
    });
  }
}
 