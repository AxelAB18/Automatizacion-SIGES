Feature: NuevaVenta

  Como usuario del sistema SIGES
  Quiero registrar una nueva venta
  Para verificar que el flujo de registro funcione correctamente

  Background:
    Given el usuario ingresa al ambiente 'https://taller2025-qa.sigesonline.com/'
    When el usuario inicia sesión con usuario 'admin@plazafer.com' y contraseña 'calidad'
    And accede al módulo 'Venta'
    And accede al submódulo 'Nueva Venta'

  @RegistrarNuevaVentaBoleta
  Scenario: Registro de una nueva venta con Boleta Electrónica (Efectivo)
    When selecciona tipo de documento de venta 'Boleta Electrónica'
    And selecciona concepto de producto de venta 'ada'
    And ingresa importe de producto '15.00'
    And ingresa cliente con DNI '75918001'
    And selecciona tipo del pago de venta 'CO'
    And selecciona medio de pago 'EF'
    And agrega valor entregado '15.00'
    Then la venta se guarda correctamente

  @RegistrarNuevaVentaFactura
  Scenario: Registro de una nueva venta con Factura Electrónica (Tarjeta de Crédito)
   When selecciona tipo de documento de venta 'Factura Electrónica'
    And selecciona concepto de producto de venta 'ada'
    And ingresa importe de producto '30.00'
    And ingresa cliente con RUC '20494099153'
    And selecciona tipo del pago de venta 'CO'
    And selecciona medio de pago 'TCRE'
    And selecciona banco 'BANCO DE CREDITO DEL PERU'
    And agrega información de pago 'Operación 456123 - CANCELADO'
    Then la venta se guarda correctamente