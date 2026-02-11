import { Component, input, computed } from '@angular/core';
import { DecimalPipe } from '@angular/common';

/**
 * Displays price change percentage with color and icon.
 */
@Component({
    selector: 'app-change-indicator',
    standalone: true,
    imports: [DecimalPipe],
    template: `
    @if (changePercent() !== null) {
      <div class="change-indicator" [class]="indicatorClass()">
        <span class="icon">{{ icon() }}</span>
        <span class="value">{{ absChange() | number:'1.2-2' }}%</span>
      </div>
    } @else {
      <div class="change-indicator neutral">
        <span class="value">—</span>
      </div>
    }
  `,
    styles: [`
    .change-indicator {
      display: inline-flex;
      align-items: center;
      gap: 0.25rem;
      padding: 0.25rem 0.5rem;
      border-radius: 9999px;
      font-size: 0.75rem;
      font-weight: 600;
      font-family: 'JetBrains Mono', monospace;
    }

    .positive {
      background: rgba(16, 185, 129, 0.15);
      color: #10b981;
    }

    .negative {
      background: rgba(239, 68, 68, 0.15);
      color: #ef4444;
    }

    .neutral {
      background: rgba(156, 163, 175, 0.15);
      color: #9ca3af;
    }

    .icon {
      font-size: 0.625rem;
    }
  `]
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
