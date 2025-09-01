import { Component, OnInit } from '@angular/core';
import { EventService } from '../services/event.service';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
 
@Component({
  selector: 'app-admin-home',
  standalone:true,
  imports:[CommonModule,FormsModule],
  templateUrl: './admin-home.component.html',
  styleUrls: ['./admin-home.component.css']
})
export class AdminHomeComponent implements OnInit {
  events: any[] = [];
 
  constructor(private eventService: EventService, private router: Router) {}
 
  ngOnInit(): void {
    this.loadEvents();
  }
 
  // Load all events
  loadEvents(): void {
    this.eventService.getEvents().subscribe({
      next: (data) => {
        this.events = data;
      },
      error: (err) => {
        console.error('Failed to load events', err);
      }
    });
  }
 
  // Navigate to add event
  goToAddEvent(): void {
    this.router.navigate(['/admin/events/create']);
  }
 
  // Navigate to bookings
  goToBookings(): void {
    this.router.navigate(['/admin/bookings']);
  }
 
  
  // Navigate to update event
  goToUpdateEvent(id: number): void {
    this.router.navigate(['/admin/events/update', id]);
  }
 
  // Delete event
deleteEvent(id: number) {
  if (confirm("Are you sure you want to delete this event?")) {
    this.eventService.deleteEvent(id).subscribe({
      next: (res) => {
        console.log("Delete success:", res);
        alert(res.message || "Event deleted successfully");
        this.events = this.events.filter(ev => ev.id !== id); // instant UI update
      },
      error: (err) => {
        console.error("Delete failed:", err);
        alert("Failed to delete event. Check console for details.");
      }
    });
  }
}
 

}
 