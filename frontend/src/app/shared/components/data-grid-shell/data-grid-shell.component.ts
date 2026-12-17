import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LucideDownload, LucideSearch, LucideChevronLeft, LucideChevronRight } from '@lucide/angular';
import { DataGridFilterOption } from '../../models/data-grid.model';

@Component({
  selector: 'app-data-grid-shell',
  standalone: true,
  imports: [CommonModule, FormsModule, LucideDownload, LucideSearch, LucideChevronLeft, LucideChevronRight],
  templateUrl: './data-grid-shell.component.html',
  styleUrls: ['./data-grid-shell.component.css'],
})
export class DataGridShellComponent {
  @Input() title = '';
  @Input() description = '';
  @Input() searchTerm = '';
  @Input() searchPlaceholder = 'Search records...';
  @Input() statusFilter = 'all';
  @Input() statusOptions: readonly DataGridFilterOption[] = [];
  @Input() resultCount = 0;
  @Input() page = 1;
  @Input() totalPages = 1;
  @Input() exportLabel = 'Export CSV';

  @Output() readonly searchTermChange = new EventEmitter<string>();
  @Output() readonly statusFilterChange = new EventEmitter<string>();
  @Output() readonly exportRequested = new EventEmitter<void>();
  @Output() readonly pageChange = new EventEmitter<number>();

  previousPage(): void {
    if (this.page > 1) this.pageChange.emit(this.page - 1);
  }

  nextPage(): void {
    if (this.page < this.totalPages) this.pageChange.emit(this.page + 1);
  }
}
