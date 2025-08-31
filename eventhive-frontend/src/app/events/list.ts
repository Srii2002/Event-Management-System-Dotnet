import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { EventService } from '../services/event.service';
 
@Component({
  selector: 'app-event-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './list.html'
})
export class ListComponent implements OnInit {
  events: any[] = [];
 
  constructor(private eventService: EventService) {}
 
  ngOnInit() {
    this.loadEvents();
  }
 
  loadEvents() {
    this.eventService.getEvents().subscribe(res => {
      this.events = res;
    });
  }
}