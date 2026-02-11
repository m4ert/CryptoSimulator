import { Injectable, inject, signal, computed } from '@angular/core';
import { HubConnection, HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr';
import { CryptoPrice } from '../models/crypto-price.model';
import { AuthStore } from '../stores/auth.store';
import { ToastService } from './toast.service';

@Injectable({
    providedIn: 'root'
})
export class SignalrService {
    private hubConnection: HubConnection | undefined;

    // Use Signals for state management
    readonly latestPriceUpdate = signal<CryptoPrice | null>(null);
    readonly prices = signal<Map<string, CryptoPrice>>(new Map());
    readonly connectionStatus = signal<HubConnectionState>(HubConnectionState.Disconnected);

    readonly isConnected = computed(() => 
        this.connectionStatus() === HubConnectionState.Connected
    );

    private authStore = inject(AuthStore);
    private toastService = inject(ToastService);

    constructor() {
        // Re-connect if user logs in
        // In a real app we'd use an effect() to watch auth state
        // For now, we'll start when the service is created (app init) but we need logic to reconnect on login
    }

    public async startConnection(url: string = '/hubs/prices') {
        if (this.hubConnection?.state === HubConnectionState.Connected) return;

        const token = this.authStore.accessToken();
        if (!token) {
            console.warn('SignalR: No access token available. Connection might fail or be restricted.');
        }

        this.hubConnection = new HubConnectionBuilder()
            .withUrl(`http://localhost:5200${url}`, {
                accessTokenFactory: () => this.authStore.accessToken() || ''
            })
            .withAutomaticReconnect()
            .build();

        this.hubConnection.onclose((error) => {
            this.connectionStatus.set(HubConnectionState.Disconnected);
            console.error('SignalR Connection closed', error);
        });

        this.hubConnection.onreconnecting(() => {
            this.connectionStatus.set(HubConnectionState.Reconnecting);
        });

        this.hubConnection.onreconnected(() => {
            this.connectionStatus.set(HubConnectionState.Connected);
        });

        this.registerHandlers();

        try {
            await this.hubConnection.start();
            this.connectionStatus.set(HubConnectionState.Connected);
            console.log('SignalR Connected');
        } catch (err) {
            this.connectionStatus.set(HubConnectionState.Disconnected);
            console.error('Error while starting SignalR connection: ' + err);
        }
    }

    public stopConnection() {
        if (this.hubConnection) {
            this.hubConnection.stop();
            this.connectionStatus.set(HubConnectionState.Disconnected);
        }
    }

    private registerHandlers() {
        if (!this.hubConnection) return;

        this.hubConnection.on('ReceivePriceUpdate', (price: CryptoPrice) => {
            this.prices.update(currentMap => {
                this.latestPriceUpdate.set(price);
                
                // Create a new map for immutability to trigger signal updates
                const newMap = new Map(currentMap);
                newMap.set(price.symbol, price);
                return newMap;
            });
        });

        // Handle User-Specific Alerts
        this.hubConnection.on('AlertTriggered', (alert: any) => {
            const message = `Alert: ${alert.coinId} is ${alert.condition} $${alert.targetPrice} (Current: $${alert.currentPrice})`;
            this.toastService.show(message, 'warning');
        });
    }
}
