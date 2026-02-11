import { Component, inject, computed, DestroyRef } from '@angular/core';
import { PriceStateService } from '../../../core/services/price-state.service';
import { CryptoCardComponent } from '../../molecules/crypto-card/crypto-card.component';
import { ConnectionStatusComponent } from '../../atoms/connection-status/connection-status.component';
import { HubConnectionState } from '@microsoft/signalr';
import { ConnectionStatus } from '../../../core/models/crypto-price.model';
import { SignalrService } from '@core/services/signalr.service';

/**
 * Main dashboard organism displaying all crypto prices.
 */
@Component({
  selector: 'app-price-dashboard',
  standalone: true,
  imports: [CryptoCardComponent, ConnectionStatusComponent],
  template: `
    <div class="dashboard">
      <!-- Header Section -->
      <header class="dashboard-header">
        <div class="header-content">
          <div class="title-section">
            <h1 class="title">
              <span class="title-icon">📈</span>
              Crypto Price Monitor
            </h1>
            <p class="subtitle">Real-time cryptocurrency prices powered by SignalR</p>
          </div>
          
          <div class="status-section">
            <app-connection-status [status]="connectionStatus()" />
            <span class="price-count">
              {{ priceCount() }} cryptos tracked
            </span>
          </div>
        </div>

        <!-- Gradient line below header -->
        <div class="header-gradient"></div>
      </header>

      <!-- Main Content -->
      <main class="dashboard-content">
        @if (prices().length === 0) {
          <div class="empty-state">
            <div class="loader"></div>
            <p>Waiting for price data...</p>
          </div>
        } @else {
          <div class="price-grid">
            @for (crypto of prices(); track crypto.symbol) {
              <app-crypto-card 
                [crypto]="crypto"
                [isRecentlyUpdated]="isRecentlyUpdated(crypto.symbol)"
              />
            }
          </div>
        }
      </main>

      <!-- Footer -->
      <footer class="dashboard-footer">
        <p class="tech-stack">
          Built with <strong>.NET Aspire</strong> • <strong>SignalR</strong> • <strong>Angular Signals</strong> • <strong>Zoneless</strong>
        </p>
      </footer>
    </div>
  `,
  styles: [`
    .dashboard {
      min-height: 100vh;
      display: flex;
      flex-direction: column;
    }

    /* Header */
    .dashboard-header {
      position: sticky;
      top: 0;
      z-index: 100;
      background: rgba(15, 15, 35, 0.8);
      backdrop-filter: blur(20px);
      border-bottom: 1px solid rgba(255, 255, 255, 0.05);
    }

    .header-content {
      max-width: 1400px;
      margin: 0 auto;
      padding: 1.5rem 2rem;
      display: flex;
      justify-content: space-between;
      align-items: center;
      flex-wrap: wrap;
      gap: 1rem;
    }

    .title {
      margin: 0;
      font-size: 1.75rem;
      font-weight: 700;
      background: linear-gradient(135deg, #ffffff, #a5b4fc);
      -webkit-background-clip: text;
      -webkit-text-fill-color: transparent;
      background-clip: text;
      display: flex;
      align-items: center;
      gap: 0.5rem;
    }

    .title-icon {
      font-size: 1.5rem;
    }

    .subtitle {
      margin: 0.25rem 0 0 0;
      font-size: 0.875rem;
      color: rgba(255, 255, 255, 0.5);
    }

    .status-section {
      display: flex;
      align-items: center;
      gap: 1rem;
    }

    .price-count {
      font-size: 0.75rem;
      color: rgba(255, 255, 255, 0.4);
      padding: 0.375rem 0.75rem;
      background: rgba(255, 255, 255, 0.05);
      border-radius: 9999px;
    }

    .header-gradient {
      height: 2px;
      background: linear-gradient(
        90deg,
        transparent,
        rgba(99, 102, 241, 0.5),
        rgba(139, 92, 246, 0.5),
        rgba(236, 72, 153, 0.5),
        transparent
      );
    }

    /* Content */
    .dashboard-content {
      flex: 1;
      max-width: 1400px;
      margin: 0 auto;
      padding: 2rem;
      width: 100%;
      box-sizing: border-box;
    }

    .price-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
      gap: 1.5rem;
    }

    /* Empty State */
    .empty-state {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      min-height: 400px;
      color: rgba(255, 255, 255, 0.5);
      gap: 1rem;
    }

    .loader {
      width: 48px;
      height: 48px;
      border: 3px solid rgba(99, 102, 241, 0.3);
      border-top-color: #6366f1;
      border-radius: 50%;
      animation: spin 1s linear infinite;
    }

    @keyframes spin {
      to { transform: rotate(360deg); }
    }

    /* Footer */
    .dashboard-footer {
      margin-top: auto;
      padding: 1.5rem 2rem;
      text-align: center;
      border-top: 1px solid rgba(255, 255, 255, 0.05);
      background: rgba(0, 0, 0, 0.2);
    }

    .tech-stack {
      margin: 0;
      font-size: 0.75rem;
      color: rgba(255, 255, 255, 0.4);
    }

    .tech-stack strong {
      color: rgba(255, 255, 255, 0.6);
      font-weight: 500;
    }

    /* Responsive */
    @media (max-width: 640px) {
      .header-content {
        flex-direction: column;
        text-align: center;
      }

      .status-section {
        flex-direction: column;
      }

      .dashboard-content {
        padding: 1rem;
      }

      .price-grid {
        grid-template-columns: 1fr;
      }
    }
  `]
})
export class PriceDashboardComponent {
  // Inject the Signals-based state service
  private readonly priceState = inject(PriceStateService);
  private readonly signalR = inject(SignalrService);
  private readonly destroyRef = inject(DestroyRef);

  constructor() {

    this.signalR.startConnection();

    this.destroyRef.onDestroy(() => {
      this.signalR.stopConnection();
      console.log('SignalR disposed');
    });
  }

  // Expose signals directly to the template
  // These are readonly computed signals from the service
  readonly prices = this.priceState.prices;
  readonly priceCount = this.priceState.priceCount;
  readonly connectionStatus = computed<ConnectionStatus>(() => {
    const rawStatus = this.priceState.connectionStatus(); // This is HubConnectionState

    switch (rawStatus) {
      case HubConnectionState.Connected: return 'connected';
      case HubConnectionState.Connecting: return 'connecting';
      case HubConnectionState.Reconnecting: return 'reconnecting';
      default: return 'disconnected';
    }
  });

  /**
   * Checks if a symbol was recently updated.
   * 
   * TODO: Create a per-symbol signal
   * using computed(() => this.priceState.isRecentlyUpdated(symbol))
   * for better performance. Here we call the method directly for simplicity.
   */
  isRecentlyUpdated(symbol: string): boolean {
    return this.priceState.isRecentlyUpdated(symbol);
  }
}
