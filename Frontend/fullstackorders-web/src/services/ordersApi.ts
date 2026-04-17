import axios from 'axios';
import type { CreateOrderRequest, OrderDto } from '../types/order';

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? 'https://localhost:7035',
});

export async function createOrder(payload: CreateOrderRequest): Promise<OrderDto> {
  const response = await api.post<OrderDto>('/api/orders', payload);
  return response.data;
}

export async function getOrders(): Promise<OrderDto[]> {
  const response = await api.get<OrderDto[]>('/api/orders');
  return response.data;
}