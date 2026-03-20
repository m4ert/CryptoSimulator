import { Component, input, computed } from '@angular/core';
import { DecimalPipe } from '@angular/common';

/**
 * Displays a cryptocurrency price with direction indicator.
 */
@Component({
  selector: 'app-price-badge',
  standalone: true,
  imports: [DecimalPipe],
  templateUrl: './price-badge.component.html',
  styleUrl: './price-badge.component.css',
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
