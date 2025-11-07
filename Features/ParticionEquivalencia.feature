Feature: Validación por partición de equivalencia de documentos en Nueva Compra

  Como usuario del sistema SIGES
  Quiero validar las particiones de equivalencia de los campos DNI y RUC
  Para asegurar que el sistema gestione correctamente las entradas válidas e inválidas

  Background:
    Given el usuario ingresa al ambiente 'https://taller2025-qa.sigesonline.com/'
    When el usuario inicia sesión con usuario 'admin@plazafer.com' y contraseña 'calidad'
    And accede al módulo 'Compra'
    And accede al submódulo 'Nueva Compra'

  @EquivalenciaDNI
  Scenario Outline: Validación de particiones equivalentes del DNI
    When selecciona tipo de documento para equivalencia '<Boleta Electrónica>'
    And ingresa número de documento para equivalencia '<dni>'
    Then el sistema muestra el mensaje esperado para equivalencia '<resultado>'

    Examples:
      | dni        | resultado                                                        |
      | 1234567    | Ocurrio un Problema |
      | 84v493n7   | Ocurrio un Problema |
      | 75918000   |                            |

  @EquivalenciaRUC
  Scenario Outline: Validación de particiones equivalentes del RUC
    When selecciona tipo de documento para equivalencia '<Factura Electrónica>'
    And ingresa número de documento para equivalencia '<ruc>'
    Then el sistema muestra el mensaje esperado para equivalencia '<resultado>'

    Examples:
      | ruc          | resultado                                                        |
      | 1234567891   | Ocurrio un Problema |
      | 20s84c5231b  | Ocurrio un Problema |
      | 20494074169  |                     |
