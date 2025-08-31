import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { EventService } from '../services/event.service';
 
@Component({
  selector: 'app-detail',
  standalone: true,
  templateUrl: './detail.html',
  imports: [CommonModule]
})
export class DetailComponent implements OnInit {
  event: any;
 
  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private eventService: EventService
  ) {}
 
  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.eventService.getById(id).subscribe(res => this.event = res);
  }
 
  bookTickets() {
    if (this.event?.id) {
      this.router.navigate(['/book', this.event.id]);
    }
  }
}