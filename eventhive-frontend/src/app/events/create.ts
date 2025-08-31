import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EventService } from '../services/event.service';
 
@Component({
  selector: 'app-event-create',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './create.html'
})
export class CreateComponent {
  event: any = {
    title: '',
    description: '',
    category: '',
    startUtc: '',
    endUtc: '',
    location: '',
    price: 0,
    capacity: 0,
    isPublished: true
  };
 
  message = '';
 
  constructor(private eventService: EventService) {}
 
  create() {
    this.eventService.createEvent(this.event).subscribe({
      next: () => this.message = '✅ Event created successfully',
      error: () => this.message = '❌ Failed to create event'
    });
  }
}