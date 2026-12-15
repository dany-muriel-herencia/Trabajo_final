# Sprint 01 — Núcleo de Ventas al Contado y Control de Stock

* **Sprint Goal:** Implementar y validar el núcleo del Punto de Venta (POS) permitiendo ventas al contado con descuento transaccional de stock y bloqueo ante stock insuficiente.
* **Duración:** 2 semanas
* **Capacidad comprometida:** 8 Story Points (`HU-001`, `HU-003`)

## Sprint Backlog

| ID | Historia | Tarea Técnica | Responsable | Estimación | Estado |
| :--- | :--- | :--- | :--- | :---: | :---: |
| **T-01** | HU-001 | Implementar `SaleService.CreateAsync` con `ExecuteTransactionAsync` | Willian Arturo Salazar Quispe | 6 h | Done |
| **T-02** | HU-001 | Construir interfaz POS en Angular (`features/ventas`) | Dany Muriel Herencia | 8 h | Done |
| **T-03** | HU-003 | Validar stock en dominio (`InsufficientStockException`) y alertas | Willian Arturo Salazar Quispe | 4 h | Done |
| **T-04** | HU-001 / HU-003 | Escribir pruebas unitarias en `SaleServiceTests.cs` y `ventas.feature` | Jhon Andrioly Zenteno Sosa | 5 h | Done |
| **T-05** | HU-001 / HU-003 | Code Review, validación OpenAPI y aprobación de PR | Adrian Eliel Socualaya Feliciano | 3 h | Done |
