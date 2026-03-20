import { Component, input, computed } from '@angular/core';
import { DecimalPipe } from '@angular/common';

/**
 * Displays price change percentage with color and icon.
 */
@Component({
  selector: 'app-change-indicator',
  standalone: true,
  imports: [DecimalPipe],
  templateUrl: './change-indicator.component.html',
  styleUrl: './change-indicator.component.css',
})
export class ChangeIndicatorComponent {
  readonly changePercent = input<number | null>(null);

  readonly indicatorClass = computed(() => {
    const change = this.changePercent();
    if (change === null) return 'neutral';
    if (change > 0) return 'positive';
    if (change < 0) return 'negative';
    return 'neutral';
  });

  readonly icon = computed(() => {
    const change = this.changePercent();
    if (change === null) return '';
    if (change > 0) return '▲';
    if (change < 0) return '▼';
    return '•';
  });

  readonly absChange = computed(() => {
    const change = this.changePercent();
    return change !== null ? Math.abs(change) : 0;
  });
}
