import { Component, input, computed } from '@angular/core';
import { ConnectionStatus } from '../../../core/models/crypto-price.model';

@Component({
    selector: 'app-connection-status',
    standalone: true,
    template: `
    <div class="connection-status" [class]="statusClass()">
      <span class="pulse" [class.animate]="shouldAnimate()"></span>
      <span class="text">{{ statusText() }}</span>
    </div>
  `,
    styles: [`
    .connection-status {
      display: inline-flex;
      align-items: center;
      gap: 0.5rem;
      padding: 0.375rem 0.75rem;
      border-radius: 9999px;
      font-size: 0.75rem;
      font-weight: 500;
      text-transform: uppercase;
      letter-spacing: 0.05em;
    }

    .pulse {
      width: 8px;
      height: 8px;
      border-radius: 50%;
      position: relative;
    }

    .pulse.animate::before {
      content: '';
      position: absolute;
      inset: -4px;
      border-radius: 50%;
      animation: pulse 2s infinite;
      opacity: 0;
    }

    @keyframes pulse {
      0% { transform: scale(0.5); opacity: 0.8; }
      100% { transform: scale(2); opacity: 0; }
    }

    /* Status variants */
    .status-connected {
      background: rgba(16, 185, 129, 0.15);
      color: #10b981;
    }
    .status-connected .pulse {
      background: #10b981;
    }
    .status-connected .pulse::before {
      background: #10b981;
    }

    .status-connecting,
    .status-reconnecting {
      background: rgba(251, 191, 36, 0.15);
      color: #fbbf24;
    }
    .status-connecting .pulse,
    .status-reconnecting .pulse {
      background: #fbbf24;
      animation: blink 1s infinite;
    }

    .status-disconnected,
    .status-error {
      background: rgba(239, 68, 68, 0.15);
      color: #ef4444;
    }
    .status-disconnected .pulse,
    .status-error .pulse {
      background: #ef4444;
    }

    @keyframes blink {
      0%, 100% { opacity: 1; }
      50% { opacity: 0.3; }
    }
  `]
})
export class ConnectionStatusComponent {
    readonly status = input.required<ConnectionStatus>();

    readonly statusClass = computed(() => `status-${this.status()}`);

    readonly statusText = computed(() => {
        const status = this.status();
        return status.charAt(0).toUpperCase() + status.slice(1);
    });

    readonly shouldAnimate = computed(() =>
        this.status() === 'connected'
    );
}
