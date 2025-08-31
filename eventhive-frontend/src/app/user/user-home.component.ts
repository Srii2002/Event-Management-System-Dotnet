import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { BookService } from '../services/book.service';
import { EventService } from '../services/event.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
 
@Component({
  selector: 'app-user-home',
  standalone:true,
  imports:[CommonModule,FormsModule],
  templateUrl: './user-home.component.html',
  styleUrls: ['./user-home.components.css']
})
export class UserHomeComponent implements OnInit {
  bookings: any[] = [];
  events: any[] = [];
  error: string = '';
 
  constructor(
    private bookService: BookService,
    private eventService: EventService,
    private router: Router
  ) {}
 
  ngOnInit(): void {
    // Load my bookings
    this.bookService.myBookings().subscribe({
      next: (res) => this.bookings = res,
      error: () => this.error = "Failed to load your bookings"
    });
 
    // Load upcoming events
    this.eventService.getEvents().subscribe({
      next: (res) => this.events = res,
      error: () => this.error = "Failed to load events"
    });
  }
 
  goToDetail(id: number) {
    this.router.navigate(['/events', id]);
  }
}
 