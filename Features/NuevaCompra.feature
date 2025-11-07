Feature: NuevaCompra

  Como usuario del sistema SIGES
  Quiero registrar una nueva compra
  Para verificar que el flujo de registro funcione correctamente

  Background:
    Given el usuario ingresa al ambiente 'https://taller2025-qa.sigesonline.com/'
    When el usuario inicia sesión con usuario 'admin@plazafer.com' y contraseña 'calidad'
    And accede al módulo 'Compra'
    And accede al submódulo 'Nueva Compra'

  @RegistrarNuevaCompra
  Scenario: Registro de una nueva compra con Boleta
    When selecciona tipo de documento 'Boleta Electrónica'
    And define cantidad de serie 'B001'
    And define cantidad de número de documento '000123'
    And selecciona concepto de producto 'ada'
    And ingresa cantidad de producto '10'
    And selecciona tipo de compra ExoneradoIGV='V', G='F', NG='F', GNG='F'
    Then la compra se guarda correctamente

  @RegistrarNuevaCompraFactura
  Scenario: Registro de una nueva compra con Factura
    When selecciona tipo de documento 'Factura Electrónica'
    And define cantidad de serie 'F001'
    And define cantidad de número de documento '000987'
    And selecciona concepto de producto 'ada'
    And ingresa cantidad de producto '5'
    And selecciona tipo de compra ExoneradoIGV='F', G='F', NG='V', GNG='F'
    Then la compra se guarda correctamente