import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-pagination',
  template: `
    @if (totalPages > 1) {
      <div class="pagination">
        <button (click)="go(page - 1)" [disabled]="page <= 1">‹ Prev</button>
        <small>Page {{ page }} of {{ totalPages }}</small>
        <button (click)="go(page + 1)" [disabled]="page >= totalPages">Next ›</button>
      </div>
    }
  `,
  styles: [`
    .pagination {
      display: flex;
      justify-content: center;
      align-items: center;
      gap: 14px;
      padding: 16px;
    }
  `],
})
export class Pagination {
  @Input() page = 1;
  @Input() totalPages = 1;
  @Output() pageChange = new EventEmitter<number>();

  go(target: number): void {
    if (target >= 1 && target <= this.totalPages && target !== this.page) {
      this.pageChange.emit(target);
    }
  }
}