# Épicas y Requerimientos — Módulo de Ventas (POS)

## Épica: EP-01 — Gestión de Ventas y Punto de Venta (POS)
Digitalizar el flujo de ventas al contado y a crédito en SIV MAG, garantizando control transaccional de stock, validación de caja abierta y alertas automáticas de inventario.

### Requerimientos de Usuario (RU)
* **RU-01 (Venta al contado con descuento de stock):** Como Vendedor/Cajero, necesito registrar ventas rápidas de productos al contado verificando que mi caja esté abierta, para descontar automáticamente el stock vendido.
* **RU-02 (Venta al crédito / Fiado):** Como Vendedor, necesito registrar ventas a crédito asociadas a un cliente registrado, validando que no exceda su límite de crédito disponible.
* **RU-03 (Validación de stock y alertas automáticas):** Como Vendedor/Administrador, necesito que el sistema impida vender productos sin stock suficiente o inexistentes y genere una alerta cuando un producto baje de su stock mínimo.

### Requerimientos Funcionales (RF) y No Funcionales (RNF)
* **RF-01:** Permitir crear ventas (`CreateAsync`) solo con caja abierta (`GetOpenByUserAsync`), descontando stock en una transacción atómica (`ExecuteTransactionAsync`).
* **RF-02:** Soportar `SalePaymentType.Efectivo` y `SalePaymentType.Fiado` validando `CustomerId` obligatorio, cliente activo y límite de crédito (`creditLimit`).
* **RF-03:** Validar existencia de productos (`GetByIdsAsync`), lanzar `InsufficientStockException` ante stock insuficiente y registrar alertas de stock mínimo.
* **RNF-01:** Atomicidad e integridad transaccional en base de datos.
* **RNF-02:** Seguridad mediante tokens JWT y trazabilidad por `userId`.
* **RNF-03:** Tiempo de respuesta menor a 1.5 s y compilación estricta en Angular 19+ / .NET 9.
