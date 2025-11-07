Feature: Validación mediante tablas de decisión en Nueva Compra

  Como usuario del sistema SIGES
  Quiero validar las combinaciones lógicas de las condiciones de registro de compra
  Para asegurar que el sistema muestre las inconsistencias o el flujo correcto

  Background:
    Given el usuario ingresa al ambiente 'https://taller2025-qa.sigesonline.com/'
    When el usuario inicia sesión con usuario 'admin@plazafer.com' y contraseña 'calidad'
    And accede al módulo 'Compra'
    And accede al submódulo 'Nueva Compra'

  @TablasDecision
  Scenario Outline: Validación de combinaciones lógicas mediante tablas de decisión
    When selecciona tipo de documento DNI '<C1_DNI>'
    And selecciona tipo de documento RUC '<C2_RUC>'
    And define la serie '<C3_Serie>'
    And define el número de comprobante '<C4_NumComprobante>'
    And selecciona producto '<C5_Producto>'
    And define el importe '<C6_Importe>'
    Then el sistema muestra el mensaje esperado para tabla de decisión '<Acciones esperadas>'

    Examples:
      | C1_DNI | C2_RUC | C3_Serie | C4_NumComprobante | C5_Producto | C6_Importe | Acciones esperadas   |
      | F | F | F | F | F | F | INCONSISTENCIA(S):    |
      | F | F | F | F | V | F | INCONSISTENCIA(S):    |
      | F | F | F | F | V | V | INCONSISTENCIA(S):    |
      | F | V | F | F | F | F | INCONSISTENCIA(S):    |
      | F | V | V | F | F | F | INCONSISTENCIA(S):    |
      | F | V | F | V | F | F | INCONSISTENCIA(S):    |
      | F | V | V | V | F | F | INCONSISTENCIA(S):    |
      | F | V | F | F | V | F | INCONSISTENCIA(S):    |
      | F | V | V | F | V | F | INCONSISTENCIA(S):    |
      | F | V | F | V | V | F | INCONSISTENCIA(S):    |
      | F | V | V | V | V | F | INCONSISTENCIA(S):    |
      | F | V | F | F | V | V | INCONSISTENCIA(S):    |
      | F | V | V | F | V | V | INCONSISTENCIA(S):    |
      | F | V | F | V | V | V | INCONSISTENCIA(S):    |
      | F | V | V | V | V | V |           |
      | V | F | F | F | F | F | INCONSISTENCIA(S):    |
      | V | F | V | F | F | F | INCONSISTENCIA(S):    |
      | V | F | F | V | F | F | INCONSISTENCIA(S):    |
      | V | F | V | V | F | F | INCONSISTENCIA(S):    |
      | V | F | F | F | V | F | INCONSISTENCIA(S):    |
      | V | F | V | F | V | F | INCONSISTENCIA(S):    |
      | V | F | F | V | V | F | INCONSISTENCIA(S):    |
      | V | F | V | V | V | F | INCONSISTENCIA(S):    |
      | V | F | F | F | V | V | INCONSISTENCIA(S):    |
      | V | F | V | F | V | V | INCONSISTENCIA(S):    |
      | V | F | F | V | V | V | INCONSISTENCIA(S):    |
      | V | F | V | V | V | V |           |
