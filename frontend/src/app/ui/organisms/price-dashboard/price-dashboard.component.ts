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
  templateUrl: './price-dashboard.component.html',
  styleUrl: './price-dashboard.component.css',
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
