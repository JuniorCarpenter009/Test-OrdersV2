import { useEffect, useMemo, useState } from 'react';
import { createOrder, getOrders } from './services/ordersApi';
import { startOrdersHub, stopOrdersHub } from './services/ordersHub';
import type { OrderDto, OrderStatusUpdateDto } from './types/order';

function App() {
  const [quantity, setQuantity] = useState<number>(1);
  const [orders, setOrders] = useState<OrderDto[]>([]);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [pageError, setPageError] = useState<string | null>(null);

  useEffect(() => {
    void loadOrders();

    void startOrdersHub(handleOrderUpdated).catch(() => {
      setPageError('No fue posible conectar la actualización en tiempo real.');
    });

    return () => {
      void stopOrdersHub();
    };
  }, []);

  async function loadOrders() {
    try {
      const data = await getOrders();
      setOrders(data);
    } catch {
      setPageError('No fue posible cargar las órdenes existentes.');
    }
  }

  function handleOrderUpdated(update: OrderStatusUpdateDto) {
    setOrders((current) => {
      const index = current.findIndex(
        (x) => x.id === update.orderId || x.correlationId === update.correlationId
      );

      if (index === -1) {
        const newOrder: OrderDto = {
          id: update.orderId,
          correlationId: update.correlationId,
          orderNumber: update.orderNumber,
          total: update.total,
          status: update.status,
          errorMessage: update.errorMessage,
          createdAtUtc: update.updatedAtUtc,
          updatedAtUtc: update.updatedAtUtc,
        };

        return [newOrder, ...current];
      }

      const updated = [...current];
      updated[index] = {
        ...updated[index],
        correlationId: update.correlationId,
        orderNumber: update.orderNumber,
        total: update.total,
        status: update.status,
        errorMessage: update.errorMessage,
        updatedAtUtc: update.updatedAtUtc,
      };

      return updated;
    });
  }

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setPageError(null);
    setIsSubmitting(true);

    try {
      const requests = Array.from({ length: quantity }, (_, index) => {
        const payload = {
          orderNumber: buildOrderNumber(index),
          total: buildRandomTotal(),
        };

        return createOrder(payload);
      });

      const results = await Promise.allSettled(requests);

      const acceptedOrders = results
        .filter((result): result is PromiseFulfilledResult<OrderDto> => result.status === 'fulfilled')
        .map((result) => result.value);

      if (acceptedOrders.length > 0) {
        setOrders((current) => mergeOrders(acceptedOrders, current));
      }

      const rejectedCount = results.filter((x) => x.status === 'rejected').length;
      if (rejectedCount > 0) {
        setPageError(`${rejectedCount} órdenes no pudieron enviarse al backend.`);
      }
    } catch {
      setPageError('Ocurrió un error enviando las órdenes.');
    } finally {
      setIsSubmitting(false);
    }
  }

  const summary = useMemo(() => {
    const received = orders.filter((x) => x.status === 'Received').length;
    const processed = orders.filter((x) => x.status === 'Processed').length;
    const failed = orders.filter((x) => x.status === 'Failed').length;

    return { received, processed, failed, total: orders.length };
  }, [orders]);

  return (
    <div className="page">
      <div className="container">
        <header className="hero">
          <div>
            <p className="eyebrow">Full Stack Developer Test</p>
            <h1>Procesamiento de Órdenes</h1>
            <p className="subtitle">
              Envía órdenes mock al backend y mira cómo cambian en tiempo real.
            </p>
          </div>
        </header>

        <section className="card">
          <form onSubmit={handleSubmit} className="form">
            <div className="field">
              <label htmlFor="quantity">Cantidad de órdenes</label>
              <input
                id="quantity"
                type="number"
                min={1}
                max={100}
                value={quantity}
                onChange={(e) => setQuantity(Number(e.target.value))}
                disabled={isSubmitting}
              />
            </div>

            <button type="submit" disabled={isSubmitting || quantity < 1}>
              {isSubmitting ? 'Enviando...' : 'Enviar órdenes'}
            </button>
          </form>

          <div className="summary">
            <div className="summary-card">
              <span>Total</span>
              <strong>{summary.total}</strong>
            </div>
            <div className="summary-card">
              <span>Received</span>
              <strong>{summary.received}</strong>
            </div>
            <div className="summary-card">
              <span>Processed</span>
              <strong>{summary.processed}</strong>
            </div>
            <div className="summary-card">
              <span>Failed</span>
              <strong>{summary.failed}</strong>
            </div>
          </div>

          {pageError && <div className="error-banner">{pageError}</div>}
        </section>

        <section className="card">
          <div className="table-header">
            <h2>Resultados</h2>
            <span>{orders.length} registros</span>
          </div>

          <div className="table-wrapper">
            <table>
              <thead>
                <tr>
                  <th>Número de orden</th>
                  <th>Total</th>
                  <th>Estado actual</th>
                  <th>Mensaje de error</th>
                </tr>
              </thead>
              <tbody>
                {orders.length === 0 ? (
                  <tr>
                    <td colSpan={4} className="empty-state">
                      Aún no hay órdenes enviadas.
                    </td>
                  </tr>
                ) : (
                  orders.map((order) => (
                    <tr key={order.id}>
                      <td>{order.orderNumber}</td>
                      <td>{formatCurrency(order.total)}</td>
                      <td>
                        <span className={`badge ${order.status.toLowerCase()}`}>
                          {order.status}
                        </span>
                      </td>
                      <td>{order.errorMessage || '-'}</td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>
        </section>
      </div>
    </div>
  );
}

function buildOrderNumber(index: number) {
  const now = Date.now();
  const suffix = `${index + 1}`.padStart(3, '0');
  return `ORD-${now}-${suffix}`;
}

function buildRandomTotal() {
  const value = Math.random() * 5000 + 100;
  return Number(value.toFixed(2));
}

function formatCurrency(value: number) {
  return new Intl.NumberFormat('es-DO', {
    style: 'currency',
    currency: 'DOP',
    maximumFractionDigits: 2,
  }).format(value);
}

function mergeOrders(incoming: OrderDto[], current: OrderDto[]) {
  const map = new Map<string, OrderDto>();

  for (const item of current) {
    map.set(item.id, item);
  }

  for (const item of incoming) {
    map.set(item.id, item);
  }

  return Array.from(map.values()).sort(
    (a, b) => new Date(b.updatedAtUtc).getTime() - new Date(a.updatedAtUtc).getTime()
  );
}

export default App;