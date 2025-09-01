import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { EventService } from '../services/event.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
 
@Component({
  selector: 'app-admin-update-event',
  standalone: true,
  templateUrl: './admin-update-event.html',
  imports: [CommonModule, FormsModule],
  styleUrls:['./admin-update-event.css']
})
export class AdminUpdateEventComponent implements OnInit {
  eventId!: number;
  event: any = {
    title: '',
    description: '',
    category: '',
    location: '',
    price: 0,
    capacity: 0,
    startDate: '',
    endDate: ''
  };
  message = '';
 
  constructor(
    private route: ActivatedRoute,
    private eventService: EventService,
    private router: Router
  ) {}
 
  ngOnInit(): void {
    this.eventId = Number(this.route.snapshot.paramMap.get('id'));
 
    if (this.eventId) {
      this.eventService.getById(this.eventId).subscribe({
        next: (res) => {
          this.event = res;
        },
        error: () => {
          this.message = '❌ Failed to load event';
        }
      });
    }
  }
 
  updateEvent() {
    this.eventService.updateEvent(this.eventId, this.event).subscribe({
      next: () => {
        this.message = '✅ Event updated successfully!';
        setTimeout(() => {
          this.router.navigate(['/admin']); // back to Admin Dashboard
        }, 1200);
      },
      error: () => {
        this.message = '❌ Failed to update event';
      }
    });
  }
}
 