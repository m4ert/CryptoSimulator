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
    template: `
    <article 
      class="crypto-card" 
      [class.updated]="isRecentlyUpdated()"
      [class.direction-up]="crypto().direction === 'up'"
      [class.direction-down]="crypto().direction === 'down'"
    >
      <header class="card-header">
        <div class="crypto-identity">
          <div class="symbol-badge">{{ crypto().symbol }}</div>
          <h3 class="name">{{ crypto().name }}</h3>
        </div>
        <app-change-indicator [changePercent]="crypto().changePercent" />
      </header>

      <div class="card-body">
        <app-price-badge 
          [price]="crypto().price" 
          [direction]="crypto().direction"
          [showDirection]="true"
        />
      </div>

      <footer class="card-footer">
        <time class="timestamp" [title]="crypto().timestamp">
          {{ formattedTime() }}
        </time>
      </footer>
    </article>
  `,
    styles: [`
    .crypto-card {
      position: relative;
      padding: 1.25rem;
      border-radius: 1rem;
      background: linear-gradient(
        145deg,
        rgba(255, 255, 255, 0.05),
        rgba(255, 255, 255, 0.02)
      );
      border: 1px solid rgba(255, 255, 255, 0.08);
      backdrop-filter: blur(20px);
      transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
      overflow: hidden;
    }

    .crypto-card::before {
      content: '';
      position: absolute;
      inset: 0;
      border-radius: inherit;
      padding: 1px;
      background: linear-gradient(
        135deg,
        rgba(255, 255, 255, 0.1),
        transparent
      );
      -webkit-mask: 
        linear-gradient(#fff 0 0) content-box, 
        linear-gradient(#fff 0 0);
      -webkit-mask-composite: exclude;
      mask-composite: exclude;
      pointer-events: none;
    }

    .crypto-card:hover {
      transform: translateY(-4px);
      box-shadow: 
        0 20px 40px -15px rgba(0, 0, 0, 0.3),
        0 4px 6px -2px rgba(0, 0, 0, 0.05);
      border-color: rgba(255, 255, 255, 0.12);
    }

    /* Update animation */
    .crypto-card.updated {
      animation: updatePulse 0.5s ease-out;
    }

    .crypto-card.direction-up.updated {
      animation: updatePulseUp 0.5s ease-out;
    }

    .crypto-card.direction-down.updated {
      animation: updatePulseDown 0.5s ease-out;
    }

    @keyframes updatePulse {
      0% { box-shadow: 0 0 0 0 rgba(255, 255, 255, 0.4); }
      100% { box-shadow: 0 0 0 20px rgba(255, 255, 255, 0); }
    }

    @keyframes updatePulseUp {
      0% { box-shadow: 0 0 0 0 rgba(16, 185, 129, 0.4); }
      100% { box-shadow: 0 0 0 20px rgba(16, 185, 129, 0); }
    }

    @keyframes updatePulseDown {
      0% { box-shadow: 0 0 0 0 rgba(239, 68, 68, 0.4); }
      100% { box-shadow: 0 0 0 20px rgba(239, 68, 68, 0); }
    }

    .card-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      margin-bottom: 1rem;
    }

    .crypto-identity {
      display: flex;
      align-items: center;
      gap: 0.75rem;
    }

    .symbol-badge {
      padding: 0.375rem 0.625rem;
      background: linear-gradient(135deg, #6366f1, #8b5cf6);
      border-radius: 0.5rem;
      font-size: 0.75rem;
      font-weight: 700;
      letter-spacing: 0.05em;
      color: white;
      text-shadow: 0 1px 2px rgba(0, 0, 0, 0.2);
    }

    .name {
      margin: 0;
      font-size: 1rem;
      font-weight: 600;
      color: rgba(255, 255, 255, 0.9);
    }

    .card-body {
      margin: 1rem 0;
    }

    .card-footer {
      border-top: 1px solid rgba(255, 255, 255, 0.05);
      padding-top: 0.75rem;
      margin-top: 0.75rem;
    }

    .timestamp {
      font-size: 0.7rem;
      color: rgba(255, 255, 255, 0.4);
      font-family: 'JetBrains Mono', monospace;
    }
  `]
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
