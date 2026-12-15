# Matriz de Trazabilidad de Pruebas — Módulo de Ventas (POS)

| Req. Usuario | Req. Funcional | Historia | Escenario BDD (Gherkin) | Caso de Prueba Automatizado (`SaleServiceTests.cs`) | Resultado Esperado |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **RU-01** | **RF-01** | **HU-001** | Venta al contado exitosa con descuento de stock | `CreateAsync_WithValidRequest_ShouldCreateSale` | Crea la venta, descuenta `Stock` (10 -> 8) y llama a `SaveChangesAsync`. |
| **RU-02** | **RF-02** | **HU-002** | Venta a crédito dentro del límite permitido | `CreateAsync_WithFiado_ShouldUpdateCustomerDebt` | Registra la venta `Fiado` y actualiza `CurrentDebt` del cliente. |
| **RU-02** | **RF-02** | **HU-002** | Rechazo de venta a crédito sin cliente asociado | `CreateAsync_WithFiadoAndNoCustomer_ShouldThrow` | Lanza `DomainException` indicando cliente obligatorio. |
| **RU-02** | **RF-02** | **HU-002** | Rechazo de venta a crédito para cliente inactivo | `CreateAsync_WithInactiveCustomer_ShouldThrow` | Lanza `DomainException` indicando cliente inactivo. |
| **RU-03** | **RF-03** | **HU-003** | Rechazo de venta por stock insuficiente | `CreateAsync_WithInsufficientStock_ShouldThrow` | Lanza `InsufficientStockException` y mantiene el stock. |
| **RU-03** | **RF-03** | **HU-003** | Rechazo de venta con producto inexistente | `CreateAsync_WithNonExistentProduct_ShouldThrow` | Lanza `NotFoundException`. |
| **RU-01 / RU-03** | **RF-01 / RF-03** | **HU-001 / HU-003** | Anulación de venta restaura stock | `CancelAsync_ShouldRestoreStock` | Restaura el `Stock` (8 -> 10) y cambia estado a `SaleStatus.Cancelada`. |
| **RU-02** | **RF-02** | **HU-002** | Anulación de venta fiada revierte deuda | `CancelAsync_WithFiado_ShouldRevertCustomerDebt` | Revierte `CurrentDebt` del cliente a `0`. |
| **RU-03** | **RF-03** | **HU-003** | Rechazo al anular una venta ya cancelada | `CancelAsync_AlreadyCancelled_ShouldThrow` | Lanza `InvalidEntityStateException`. |
| **RU-03** | **RF-03** | **HU-003** | Rechazo al anular una venta inexistente | `CancelAsync_WithNonExistentSale_ShouldThrow` | Lanza `NotFoundException`. |
