# Plan de Pruebas — Módulo de Ventas (POS)

* **Responsable QA:** Jhon Andrioly Zenteno Sosa
* **Objetivo:** Garantizar la integridad transaccional, reglas de negocio y manejo de excepciones del Módulo de Ventas (POS) de SIV MAG antes de integrar cualquier cambio a `main`.

## Alcance
* **En alcance:** Creación de ventas al contado (`Efectivo`) y a crédito (`Fiado`), descuento y restauración de stock, validación de cliente activo/existente, incremento y reversión de deuda (`CurrentDebt`), anulación de ventas (`CancelAsync`) y validación del contrato OpenAPI.
* **Fuera de alcance (pruebas unitarias):** Persistencia física en motor SQL Server/PostgreSQL (aislada con `MockUnitOfWork` usando Moq).

## Niveles y Herramientas
1. **Pruebas Unitarias (.NET 9 + xUnit + FluentAssertions + Moq):** `SaleServiceTests.cs` y `SaleTests.cs`.
2. **Pruebas de Aceptación (BDD / Gherkin):** `tests/features/ventas.feature`.
3. **Validación de Contrato API:** `@redocly/cli lint docs/openapi.yaml`.
4. **Compilación Frontend:** `pnpm --dir frontend build` (Angular 19+).

## Criterios de Entrada y Salida
* **Entrada:** Historia cumple DoR, rama `feature/HU-xx` creada y solución compila sin errores.
* **Salida:** 100 % de pruebas unitarias aprobadas (`dotnet test`), escenarios Gherkin válidos y pipeline de GitHub Actions en verde.
