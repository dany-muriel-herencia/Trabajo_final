# Actores del Sistema — Módulo de Ventas (POS)

| Actor | Descripción | Responsabilidades en Ventas |
| :--- | :--- | :--- |
| **Vendedor / Cajero** | Operador principal del Punto de Venta (POS) con sesión JWT y caja registradora abierta. | Registrar ventas al contado (`Efectivo`), registrar ventas a crédito (`Fiado`) para clientes activos y anular ventas erróneas. |
| **Administrador** | Responsable de la gestión general de la tienda, inventario y límites de crédito. | Configurar `minStock` de productos, habilitar clientes con `creditLimit`, supervisar alertas de stock bajo y auditar ventas. |
| **Cliente** | Persona registrada en el sistema con historial de compras y línea de crédito opcional. | Realizar compras al contado o a crédito (`Fiado`) dentro de su límite de crédito autorizado. |
