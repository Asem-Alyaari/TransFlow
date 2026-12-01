import { Component, inject, OnInit } from '@angular/core';
import { FleetService } from '../services/fleet.service';

@Component({
  selector: 'lib-fleet',
  template: ` <p>fleet works!</p> `,
  styles: [],
})
export class FleetComponent implements OnInit {
  private service = inject(FleetService);

  ngOnInit(): void {
    this.service.sample().subscribe(console.log);
  }
}
