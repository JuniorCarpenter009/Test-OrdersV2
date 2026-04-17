import * as signalR from '@microsoft/signalr';
import type { OrderStatusUpdateDto } from '../types/order';

let connection: signalR.HubConnection | null = null;

export async function startOrdersHub(
  onOrderUpdated: (update: OrderStatusUpdateDto) => void
) {
  if (connection) {
    return connection;
  }

  const baseUrl = import.meta.env.VITE_API_URL ?? 'https://localhost:7035';

  connection = new signalR.HubConnectionBuilder()
    .withUrl(`${baseUrl}/hubs/orders`)
    .withAutomaticReconnect()
    .build();

  connection.on('orderUpdated', (payload: OrderStatusUpdateDto) => {
    onOrderUpdated(payload);
  });

  await connection.start();

  return connection;
}

export async function stopOrdersHub() {
  if (!connection) return;

  await connection.stop();
  connection = null;
}