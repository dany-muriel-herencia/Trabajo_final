# Código Fuente — Módulo de Ventas (SIV MAG)

Esta carpeta contiene los artefactos de código fuente correspondientes a la funcionalidad **Gestión de Ventas (POS)** extraídos de la arquitectura limpia de SIV MAG:

* `backend/Features/Sales/SaleService.cs` — Servicio de aplicación transaccional (`CreateAsync`, `CancelAsync`, validaciones de caja, stock y fiados).
* `backend/Features/Sales/Request/` — DTOs de entrada (`CreateSaleRequest`, `SaleItemRequest`).
* `backend/Features/Sales/Response/` — DTOs de salida.
* `backend/Features/Sales/Validation/` — Validadores FluentValidation.
