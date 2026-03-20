import { Component, input, computed } from '@angular/core';
import { CryptoPrice } from '../../../core/models/crypto-price.model';
import { PriceBadgeComponent } from '../../atoms/price-badge/price-badge.component';
import { ChangeIndicatorComponent } from '../../atoms/change-indicator/change-indicator.component';

/**
 * Card displaying cryptocurrency price information.
 * Combines multiple atoms into a cohesive molecule.
 */
@Component({
  selector: 'app-crypto-card',
  standalone: true,
  imports: [PriceBadgeComponent, ChangeIndicatorComponent],
  templateUrl: './crypto-card.component.html',
  styleUrl: './crypto-card.component.css',
})
export class CryptoCardComponent {
  readonly crypto = input.required<CryptoPrice>();
  readonly isRecentlyUpdated = input<boolean>(false);

  readonly formattedTime = computed(() => {
    const timestamp = this.crypto().timestamp;
    try {
      const date = new Date(timestamp);
      return date.toLocaleTimeString('en-US', {
        hour: '2-digit',
        minute: '2-digit',
        second: '2-digit',
        hour12: false
      });
    } catch {
      return 'N/A';
    }
  });
}
