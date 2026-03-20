import { Component, input, computed } from '@angular/core';
import { ConnectionStatus } from '../../../core/models/crypto-price.model';

@Component({
  selector: 'app-connection-status',
  standalone: true,
  templateUrl: './connection-status.component.html',
  styleUrl: './connection-status.component.css',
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
