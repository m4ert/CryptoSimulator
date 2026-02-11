import { Injectable, signal, computed, effect, inject } from '@angular/core';
import { SignalrService } from './signalr.service';
import { CryptoPrice } from '../models/crypto-price.model';

/**
 * State service managing all cryptocurrency prices.
 * Uses Signals for reactive, Zoneless-compatible state.
 */
@Injectable({
    providedIn: 'root'
})
export class PriceStateService {
    private readonly signalR = inject(SignalrService);

    /**
     * Internal mutable signal holding the price map.
     */
    private readonly pricesMap = signal<Map<string, CryptoPrice>>(new Map());

    /**
     * Tracks which symbols have recent updates (for animation).
     */
    private readonly recentUpdates = signal<Set<string>>(new Set());

    /**
     * All current prices as an array, sorted by symbol.
     */
    readonly prices = computed(() => {
        const map = this.pricesMap();
        return Array.from(map.values()).sort((a, b) =>
            a.symbol.localeCompare(b.symbol)
        );
    });

    /**
     * Total number of cryptocurrencies being tracked.
     */
    readonly priceCount = computed(() => this.pricesMap().size);

    /**
     * Symbols that have been updated recently (last 500ms).
     * Used for triggering update animations.
     */
    readonly recentlyUpdatedSymbols = computed(() => this.recentUpdates());

    /**
     * Whether any prices have updates that went up.
     */
    readonly hasGainers = computed(() =>
        this.prices().some(p => p.direction === 'up')
    );

    /**
     * Whether any prices have updates that went down.
     */
    readonly hasLosers = computed(() =>
        this.prices().some(p => p.direction === 'down')
    );

    /**
     * Connection status forwarded from SignalR service.
     */
    readonly connectionStatus = computed(() => this.signalR.connectionStatus());

    /**
     * Whether we're connected to the price feed.
     */
    readonly isConnected = computed(() => this.signalR.isConnected());

    constructor() {
        // Effect: When SignalR sends a price update, update our state
        effect(() => {
            const update = this.signalR.latestPriceUpdate();
            if (update) {
                this.updatePrice(update);
            }
        });
    }

    /**
     * Updates a single price in the state.
     */
    private updatePrice(price: CryptoPrice): void {
        // Create new Map with the update (immutable pattern)
        this.pricesMap.update(map => {
            const newMap = new Map(map);
            newMap.set(price.symbol, price);
            return newMap;
        });

        // Mark as recently updated (for animations)
        this.markAsRecentlyUpdated(price.symbol);
    }

    /**
     * Marks a symbol as recently updated, then clears after delay.
     * Used for triggering CSS animations.
     */
    private markAsRecentlyUpdated(symbol: string): void {
        // Add to recent updates
        this.recentUpdates.update(set => {
            const newSet = new Set(set);
            newSet.add(symbol);
            return newSet;
        });

        // Clear after animation duration
        setTimeout(() => {
            this.recentUpdates.update(set => {
                const newSet = new Set(set);
                newSet.delete(symbol);
                return newSet;
            });
        }, 500);
    }

    /**
     * Gets the price for a specific symbol.
     */
    getPriceBySymbol(symbol: string): CryptoPrice | undefined {
        return this.pricesMap().get(symbol);
    }

    /**
     * Checks if a symbol was recently updated (for animations).
     */
    isRecentlyUpdated(symbol: string): boolean {
        return this.recentUpdates().has(symbol);
    }
}
