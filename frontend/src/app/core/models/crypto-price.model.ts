/**
 * Cryptocurrency price data from the API/SignalR.
 * Matches CryptoPriceDto from the backend.
 */
export interface CryptoPrice {
    symbol: string;
    name: string;
    price: number;
    currency: string;
    timestamp: string;
    changePercent: number | null;
    direction: 'up' | 'down' | 'unchanged';
}

/**
 * Batch of price updates from SignalR.
 * Matches PriceBatchDto from the backend.
 */
export interface PriceBatch {
    prices: CryptoPrice[];
    serverTime: string;
}

/**
 * Connection status for the SignalR hub.
 */
export type ConnectionStatus = 'disconnected' | 'connecting' | 'connected' | 'reconnecting' | 'error';
