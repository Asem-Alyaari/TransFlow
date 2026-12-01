import { Component, inject, OnInit } from '@angular/core';
import { OperationsService } from '../services/operations.service';

@Component({
  selector: 'lib-operations',
  template: ` <p>operations works!</p> `,
  styles: [],
})
export class OperationsComponent implements OnInit {
  private service = inject(OperationsService);

  ngOnInit(): void {
    this.service.sample().subscribe(console.log);
  }
}
