Feature: Validación de valores límite del número de documento
  Como usuario del sistema SIGES
  Quiero verificar los valores límite de los campos DNI y RUC
  Para asegurar que el sistema maneje correctamente entradas fuera y dentro del rango

  Background:
    Given el usuario ingresa al ambiente 'https://taller2025-qa.sigesonline.com/'
    When el usuario inicia sesión con usuario 'admin@plazafer.com' y contraseña 'calidad'
    And accede al módulo 'Compra'
    And accede al submódulo 'Nueva Compra'

  @ValoresLimiteDNI
  Scenario Outline: Validación de valores límite del DNI
    When selecciona tipo de documento 'Boleta Electrónica'
    And ingresa número de documento '<dni>'
    Then el sistema muestra el mensaje esperado '<resultado>'

    Examples:
      | dni       | resultado                                                        |
      | 1234567   | Ocurrió un problema, que no se pudo determinar el tipo de documento |
      | 14517972  | Flujo normal, se determina el usuario                            |
      | 759180000 | Ocurrió un problema, que no se pudo determinar el tipo de documento |

  @ValoresLimiteRUC
  Scenario Outline: Validación de valores límite del RUC
    When selecciona tipo de documento 'Factura Electrónica'
    And ingresa número de documento '<ruc>'
    Then el sistema muestra el mensaje esperado '<resultado>'

    Examples:
      | ruc         | resultado                                                        |
      | 1234567890 | Ocurrió un problema, que no se pudo determinar el tipo de documento |
      | 20538856674 | Flujo normal, se determina la empresa o razón social             |
      | 123456789012| Ocurrió un problema, que no se pudo determinar el tipo de documento |
