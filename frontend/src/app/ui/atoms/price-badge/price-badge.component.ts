import { Component, input, computed } from '@angular/core';
import { DecimalPipe } from '@angular/common';

/**
 * Displays a cryptocurrency price with direction indicator.
 */
@Component({
    selector: 'app-price-badge',
    standalone: true,
    imports: [DecimalPipe],
    template: `
    <div class="price-badge" [class]="directionClass()">
      <span class="currency">{{ currency() }}</span>
      <span class="amount">{{ price() | number:'1.2-4' }}</span>
      @if (showDirection() && direction() !== 'unchanged') {
        <span class="direction-icon">{{ directionIcon() }}</span>
      }
    </div>
  `,
    styles: [`
    .price-badge {
      display: inline-flex;
      align-items: baseline;
      gap: 0.25rem;
      font-family: 'JetBrains Mono', 'Fira Code', monospace;
      font-size: 1.5rem;
      font-weight: 600;
      padding: 0.5rem 1rem;
      border-radius: 0.5rem;
      background: rgba(255, 255, 255, 0.05);
      backdrop-filter: blur(10px);
      transition: all 0.3s ease;
    }

    .currency {
      font-size: 0.875rem;
      color: rgba(255, 255, 255, 0.6);
      font-weight: 400;
    }

    .amount {
      color: #ffffff;
    }

    .direction-icon {
      font-size: 1rem;
      margin-left: 0.25rem;
    }

    /* Direction-based styling */
    .price-up {
      background: linear-gradient(135deg, rgba(16, 185, 129, 0.2), rgba(16, 185, 129, 0.1));
      border: 1px solid rgba(16, 185, 129, 0.3);
    }

    .price-up .amount {
      color: #10b981;
    }

    .price-up .direction-icon {
      color: #10b981;
    }

    .price-down {
      background: linear-gradient(135deg, rgba(239, 68, 68, 0.2), rgba(239, 68, 68, 0.1));
      border: 1px solid rgba(239, 68, 68, 0.3);
    }

    .price-down .amount {
      color: #ef4444;
    }

    .price-down .direction-icon {
      color: #ef4444;
    }

    .price-unchanged {
      border: 1px solid rgba(255, 255, 255, 0.1);
    }
  `]
})
export class PriceBadgeComponent {
    // Signal-based inputs
    readonly price = input.required<number>();
    readonly currency = input<string>('$');
    readonly direction = input<'up' | 'down' | 'unchanged'>('unchanged');
    readonly showDirection = input<boolean>(true);

    // Computed signals for derived values
    readonly directionClass = computed(() => `price-${this.direction()}`);

    readonly directionIcon = computed(() => {
        switch (this.direction()) {
            case 'up': return '↑';
            case 'down': return '↓';
            default: return '';
        }
    });
}
