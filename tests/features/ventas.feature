# language: es
Característica: Gestión de Ventas en Punto de Venta (POS)
  Como vendedor de la tienda SIV MAG
  Quiero registrar ventas al contado y a crédito validando caja y stock
  Para mantener el inventario y las cuentas por cobrar actualizadas

  Antecedentes:
    Dado que el vendedor ha iniciado sesión con JWT válido
    Y tiene una caja registradora abierta

  Escenario: Registrar una venta al contado exitosa con descuento de stock
    Dado que existe un producto activo "Producto Test" con stock 10 y precio 5.00
    Cuando el vendedor registra una venta en "Efectivo" de 2 unidades de "Producto Test"
    Entonces la venta se registra correctamente sin errores
    Y el stock del producto "Producto Test" se actualiza a 8 unidades

  Escenario: Rechazar venta cuando el stock es insuficiente
    Dado que existe un producto activo "Producto Test" con stock 1
    Cuando el vendedor intenta registrar una venta de 5 unidades de "Producto Test"
    Entonces el sistema lanza una excepción de stock insuficiente
    Y el stock del producto "Producto Test" se mantiene en 1 unidad

  Escenario: Registrar venta a crédito dentro del límite permitido
    Dado que existe un cliente activo con límite de crédito de 500.00
    Y existe un producto activo con stock 10 y precio 5.00
    Cuando el vendedor registra una venta a "Fiado" de 2 unidades para ese cliente
    Entonces la venta se registra correctamente
    Y la deuda actual del cliente aumenta a 10.00

  Escenario: Anular una venta al contado restaurando el stock
    Dado que existe una venta completada en "Efectivo" de 2 unidades sobre un producto con stock 8
    Cuando el vendedor anula la venta
    Entonces el estado de la venta cambia a "Cancelada"
    Y el stock del producto se restaura a 10 unidades
