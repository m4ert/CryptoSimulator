import { Component, inject, signal, effect } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { SignalrService } from '../../core/services/signalr.service';
import { AuthStore } from '../../core/stores/auth.store';
import { DatePipe, DecimalPipe, CurrencyPipe } from '@angular/common';

interface WatchlistItem {
  id: string;
  coinId: string;
  targetPrice: number;
  condition: 'Above' | 'Below';
  isActive: boolean;
  createdAt: string;
}

@Component({
  selector: 'app-watchlist',
  standalone: true,
  imports: [ReactiveFormsModule, DatePipe, DecimalPipe, CurrencyPipe],
  templateUrl: './watchlist.component.html',
  styleUrl: './watchlist.component.css',
})
export class WatchlistComponent {
  http = inject(HttpClient);
  fb = inject(FormBuilder);

  items = signal<WatchlistItem[]>([]);
  isLoading = signal(false);

  alertForm = this.fb.group({
    coinId: ['BTC', Validators.required],
    condition: ['Above', Validators.required],
    targetPrice: ['', [Validators.required, Validators.min(0)]]
  });

  constructor() {
    this.loadItems();
  }

  loadItems() {
    this.isLoading.set(true);
    this.http.get<WatchlistItem[]>('/api/watchlist').subscribe({
      next: (data) => {
        this.items.set(data);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }

  addAlert() {
    if (this.alertForm.invalid) return;

    this.http.post<WatchlistItem>('/api/watchlist', this.alertForm.value).subscribe({
      next: (newItem) => {
        this.items.update(list => [newItem, ...list]);
        this.alertForm.patchValue({ targetPrice: '' });
      }
    });
  }

  deleteAlert(id: string) {
    this.http.delete(`/api/watchlist/${id}`).subscribe({
      next: () => {
        this.items.update(list => list.filter(i => i.id !== id));
      }
    });
  }
}
