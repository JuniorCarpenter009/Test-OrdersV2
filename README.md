# FullStackOrdersTest

Prueba técnica full stack para procesamiento de órdenes con arquitectura distribuida, mensajería asíncrona y actualización en tiempo real.

## Descripción

Este proyecto implementa una solución full stack para simular el envío y procesamiento de órdenes.

El sistema permite:

- enviar múltiples órdenes mock desde el frontend,
- registrar las órdenes en el backend,
- procesarlas de forma asíncrona usando Azure Service Bus,
- manejar estados de procesamiento mediante una saga/state machine,
- y reflejar los cambios en tiempo real en la interfaz usando SignalR.

## Arquitectura

La solución sigue una estructura basada en Clean Architecture, separando responsabilidades por capas:

### Backend
- **FullStackOrders.Api**
  - Controllers
  - SignalR Hub
  - configuración de la aplicación
- **FullStackOrders.Application**
  - interfaces
  - DTOs
  - servicios de aplicación
- **FullStackOrders.Domain**
  - entidades
  - enums
  - reglas de dominio
- **FullStackOrders.Infrastructure**
  - EF Core
  - PostgreSQL
  - MassTransit
  - Azure Service Bus
  - Consumers
  - Saga State Machine
  - repositorios

### Frontend
- **React + TypeScript + Vite**
  - formulario para generar órdenes
  - tabla de resultados
  - conexión en tiempo real con SignalR

## Tecnologías utilizadas

### Backend
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- MassTransit
- Azure Service Bus
- SignalR

### Frontend
- React
- TypeScript
- Vite
- Axios
- @microsoft/signalr

### Testing
- xUnit
- Moq

## Flujo de procesamiento

1. El usuario indica la cantidad de órdenes a generar desde el frontend.
2. El frontend envía múltiples requests al endpoint `POST /api/orders`.
3. El backend registra cada orden inicialmente con estado `Received`.
4. Se publica un mensaje en Azure Service Bus.
5. Un consumer procesa la orden de forma asíncrona.
6. La orden cambia a:
   - `Processed`, si el procesamiento fue exitoso
   - `Failed`, si ocurrió un error simulado
7. El frontend recibe la actualización en tiempo real a través de SignalR.
8. La tabla se actualiza automáticamente mostrando el estado final y el mensaje de error si aplica.

## Estados de la orden

- **Received**
- **Processed**
- **Failed**

## Mensajes de error

Los errores del procesamiento están simulados para fines de la prueba técnica. Algunos ejemplos:

- `Inventory unavailable.`
- `Payment validation failed.`
- `Unexpected processing error.`

## Estructura del proyecto

```text
FullStackOrdersTest
├── src
│   ├── FullStackOrders.Api
│   ├── FullStackOrders.Application
│   ├── FullStackOrders.Domain
│   └── FullStackOrders.Infrastructure
└── tests
    └── FullStackOrders.Tests