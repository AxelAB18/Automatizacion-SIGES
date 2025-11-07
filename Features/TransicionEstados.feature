Feature: Validación de transiciones de estado en Nueva Compra

  Como usuario del sistema SIGES
  Quiero validar las transiciones entre los estados del flujo de Nueva Compra
  Para asegurar que el sistema gestione correctamente los cambios de estado según las acciones del usuario

  Background:
    Given el usuario ingresa al ambiente 'https://taller2025-qa.sigesonline.com/'
    When el usuario inicia sesión con usuario 'admin@plazafer.com' y contraseña 'calidad'
    And accede al módulo 'Compra'
    And accede al submódulo 'Nueva Compra'

  @TransicionEstados
  Scenario Outline: Validar transiciones entre estados del flujo de compra
    When el flujo se encuentra en el estado '<EstadoInicial>'
    And el usuario ejecuta la acción '<AccionEjecutada>'
    Then el sistema debería mostrar el resultado '<ResultadoEsperado>'

    Examples:
      | EstadoInicial | AccionEjecutada                        | ResultadoEsperado   |
      | Creada        | Rellenar algunos campos incompletos     | INCONSISTENCIA(S):  |
      | Incompleta    | Completar todos los campos válidos      |                     |
      | Creada        | Completar todos los campos válidos      |                     |