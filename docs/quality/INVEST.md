# Evaluación de Criterios de Calidad INVEST

| Historia | **I**ndependiente | **N**egociable | **V**aliosa | **E**stimable | **S**mall (Pequeña) | **T**esteable |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **HU-001** | Sí, opera sobre `SaleService` con `MockUnitOfWork`. | Sí, los medios de pago al contado pueden ampliarse. | Sí, habilita el flujo principal de ingresos. | Sí (5 SP). | Sí, acotada a 1 Sprint. | Sí, verificable con `SaleServiceTests` y Gherkin. |
| **HU-002** | Sí, flujo propio de crédito sobre cliente existente. | Sí, el `creditLimit` es configurable por cliente. | Sí, digitaliza el control de fiados evitando pérdidas. | Sí (5 SP). | Sí, enfocada en validación y deuda. | Sí, comprobable con casos límite. |
| **HU-003** | Sí, encapsulada en `DeductStock` y `Alert`. | Sí, `minStock` es editable por producto. | Sí, protege la consistencia del inventario. | Sí (3 SP). | Sí, validaciones puntuales. | Sí, verificable con `InsufficientStockException`. |
