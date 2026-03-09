import { Component, OnInit, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PricingService, PricingRecord } from '../../services/pricing.service';

@Component({
  selector: 'app-pricing-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './pricing-list.component.html',
  styleUrl: './pricing-list.component.css',
})
export class PricingListComponent implements OnInit {
  storeId = signal('');
  sku = signal('');
  productNameFilter = signal('');
  minPriceFilter = signal<number | null>(null);
  maxPriceFilter = signal<number | null>(null);

  editingId = signal<number | null>(null);
  editPrice = signal<number>(0);

  currentPage = signal(1);
  pageSize = 10;

  paginatedPrices = computed(() => this.pricingService.prices());

  totalPages = computed(() => {
    return Math.ceil(this.pricingService.totalCount() / this.pageSize) || 1;
  });

  constructor(public pricingService: PricingService) { }

  ngOnInit() {
    this.fetchPrices();
  }

  onSearch() {
    this.currentPage.set(1);
    this.fetchPrices();
  }

  fetchPrices() {
    this.pricingService.loadPrices(
      this.storeId(),
      this.sku(),
      this.productNameFilter(),
      this.minPriceFilter(),
      this.maxPriceFilter(),
      this.currentPage(),
      this.pageSize
    );
  }


  nextPage() {
    if (this.currentPage() < this.totalPages()) {
      this.currentPage.update(p => p + 1);
      this.fetchPrices();
    }
  }

  prevPage() {
    if (this.currentPage() > 1) {
      this.currentPage.update(p => p - 1);
      this.fetchPrices();
    }
  }

  startEdit(record: PricingRecord) {
    this.editingId.set(record.id);
    this.editPrice.set(record.price);
  }

  cancelEdit() {
    this.editingId.set(null);
  }

  saveEdit(record: PricingRecord) {
    const updated = { ...record, price: this.editPrice() };
    this.pricingService.updatePrice(record.id, updated).subscribe({
      next: () => this.cancelEdit(),
      error: (err) => {
        if (err.status === 409) {
          alert('Concurrency Warning: This record has been updated by another user. Please refresh your search.');
        } else {
          alert('Failed to update price');
        }
      }
    });
  }
}
