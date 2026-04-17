export type OrderStatus = 'Received' | 'Processed' | 'Failed';

export interface OrderDto {
  id: string;
  correlationId: string;
  orderNumber: string;
  total: number;
  status: OrderStatus;
  errorMessage?: string | null;
  createdAtUtc: string;
  updatedAtUtc: string;
}

export interface OrderStatusUpdateDto {
  orderId: string;
  correlationId: string;
  orderNumber: string;
  total: number;
  status: OrderStatus;
  errorMessage?: string | null;
  updatedAtUtc: string;
}

export interface CreateOrderRequest {
  orderNumber: string;
  total: number;
}