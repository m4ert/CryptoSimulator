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
    template: `
    <div class="watchlist-container">
      <div class="header">
        <h2>Your Watchlist</h2>
        <p class="subtitle">Get notified when prices hit your targets</p>
      </div>

      <!-- Add New Alert Form -->
      <div class="add-alert-card">
        <h3>Add Alert</h3>
        <form [formGroup]="alertForm" (ngSubmit)="addAlert()">
          <div class="form-row">
            <div class="form-group">
              <label>Coin</label>
              <select formControlName="coinId">
                <option value="BTC">Bitcoin (BTC)</option>
                <option value="ETH">Ethereum (ETH)</option>
                <option value="SOL">Solana (SOL)</option>
                <option value="ADA">Cardano (ADA)</option>
                <option value="DOT">Polkadot (DOT)</option>
              </select>
            </div>
            
            <div class="form-group">
              <label>Condition</label>
              <select formControlName="condition">
                <option value="Above">Price goes above</option>
                <option value="Below">Price goes below</option>
              </select>
            </div>
            
            <div class="form-group">
              <label>Target Price ($)</label>
              <input type="number" formControlName="targetPrice" placeholder="50000">
            </div>

            <button type="submit" [disabled]="alertForm.invalid">Add Alert</button>
          </div>
        </form>
      </div>

      <!-- List of Alerts -->
      <div class="alerts-list">
        @if (isLoading()) {
          <div class="loading">Loading alerts...</div>
        } @else if (items().length === 0) {
          <div class="empty-state">No alerts set yet. Add one above!</div>
        } @else {
          @for (item of items(); track item.id) {
            <div class="alert-item">
              <div class="alert-info">
                <span class="coin">{{ item.coinId }}</span>
                <span class="condition">
                  {{ item.condition === 'Above' ? '↑' : '↓' }} 
                  {{ item.condition }} 
                  {{ item.targetPrice | currency }}
                </span>
                <span class="status" [class.active]="item.isActive">
                  {{ item.isActive ? 'Active' : 'Triggered' }}
                </span>
              </div>
              <button class="delete-btn" (click)="deleteAlert(item.id)">
                ×
              </button>
            </div>
          }
        }
      </div>
    </div>
  `,
    styles: [`
    .watchlist-container {
      max-width: 800px;
      margin: 0 auto;
      padding: 2rem 1rem;
    }
    
    .header {
      margin-bottom: 2rem;
    }
    
    h2 {
      margin: 0;
      color: #fff;
    }
    
    .subtitle {
      color: #8892b0;
      margin-top: 0.5rem;
    }
    
    /* Add Alert Card */
    .add-alert-card {
      background: rgba(30, 30, 40, 0.6);
      border: 1px solid rgba(255, 255, 255, 0.1);
      border-radius: 12px;
      padding: 1.5rem;
      margin-bottom: 2rem;
    }
    
    h3 {
      margin: 0 0 1rem;
      font-size: 1.1rem;
      color: #e6f1ff;
    }
    
    .form-row {
      display: grid;
      grid-template-columns: 1fr 1fr 1fr auto;
      gap: 1rem;
      align-items: end;
    }
    
    .form-group label {
      display: block;
      margin-bottom: 0.5rem;
      font-size: 0.85rem;
      color: #8892b0;
    }
    
    select, input {
      width: 100%;
      padding: 0.6rem;
      border-radius: 6px;
      border: 1px solid rgba(255, 255, 255, 0.1);
      background: rgba(0, 0, 0, 0.2);
      color: #fff;
    }
    
    button[type="submit"] {
      padding: 0.6rem 1.5rem;
      border: none;
      border-radius: 6px;
      background: #64ffda;
      color: #0a192f;
      font-weight: 600;
      cursor: pointer;
    }
    
    button:disabled {
      opacity: 0.5;
      cursor: not-allowed;
    }
    
    /* Alerts List */
    .alert-item {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 1rem;
      margin-bottom: 0.5rem;
      background: rgba(17, 34, 64, 0.4);
      border-radius: 8px;
      border: 1px solid rgba(255, 255, 255, 0.05);
    }
    
    .alert-info {
      display: flex;
      align-items: center;
      gap: 1.5rem;
    }
    
    .coin {
      font-weight: bold;
      color: #fff;
      width: 50px;
    }
    
    .condition {
      color: #cbd5e1;
    }
    
    .status {
      font-size: 0.8rem;
      padding: 0.2rem 0.6rem;
      border-radius: 12px;
      background: rgba(255, 255, 255, 0.1);
      color: #8892b0;
    }
    
    .status.active {
      background: rgba(100, 255, 218, 0.1);
      color: #64ffda;
    }
    
    .delete-btn {
      background: none;
      border: none;
      color: #8892b0;
      font-size: 1.5rem;
      cursor: pointer;
      padding: 0 0.5rem;
      line-height: 1;
    }
    
    .delete-btn:hover {
      color: #ff5050;
    }

    .loading, .empty-state {
      text-align: center;
      padding: 2rem;
      color: #8892b0;
    }
  `]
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
