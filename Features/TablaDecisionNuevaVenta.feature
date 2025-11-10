Feature: TablaDecisionNuevaVenta
  Como usuario del sistema SIGES
  Quiero validar el flujo de registro de una nueva venta
  Para verificar que el sistema maneje correctamente las combinaciones válidas e inconsistentes

  Background:
    Given el usuario ingresa al ambiente 'https://taller2025-qa.sigesonline.com/'
    When el usuario inicia sesión con usuario 'admin@plazafer.com' y contraseña 'calidad'
    And accede al módulo 'Venta'
    And accede al submódulo 'Nueva Venta'

  @Validar100Casos
  Scenario Outline: Validación de combinaciones de condiciones
    When selecciona tipo de documento <TipoDocDNI> y <TipoDocRUC>
    And define cantidad de producto <CantProd>
    And verifica stock del producto <Stock>
    And verifica importe total <Importe>
    And selecciona entrega <EntregaInmediata> <EntregaDiferida>
    And selecciona tipo de pago <TipoPago>
    And selecciona medio de pago <MedioEF> <MedioDEPCU> <MedioTCRE>
    Then el sistema muestra <AccionEsperada>

    Examples:
      | N° | TipoDocDNI | TipoDocRUC | CantProd | Stock | Importe | EntregaInmediata | EntregaDiferida | TipoPago | MedioEF | MedioDEPCU | MedioTCRE | AccionEsperada |
      | 1 | V | F | F | V | F | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 2 | V | F | V | F | V | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 3 | V | F | V | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 4 | V | F | V | V | V | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 5 | V | F | V | F | F | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 6 | V | F | F | V | V | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 7 | V | F | V | V | V | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 8 | V | F | F | F | F | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 9 | V | F | F | V | F | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 10 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 11 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 12 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 13 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 14 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 15 | V | F | F | V | V | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 16 | V | F | F | V | V | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 17 | V | F | V | V | F | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 18 | V | F | F | V | V | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 19 | V | F | V | F | F | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 20 | V | F | V | F | V | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 21 | V | F | V | F | V | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 22 | V | F | V | F | F | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 23 | V | F | F | F | F | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 24 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 25 | V | F | V | V | V | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 26 | V | F | F | V | V | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 27 | V | F | V | F | V | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 28 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 29 | V | F | V | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 30 | V | F | V | F | V | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 31 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 32 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 33 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 34 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 35 | V | F | F | F | F | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 36 | V | F | V | F | V | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 37 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 38 | V | F | V | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 39 | V | F | V | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 40 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 41 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 42 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 43 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 44 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 45 | V | F | V | V | V | V | F | V | V | F | F |  |
      | 46 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 47 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 48 | V | F | F | F | F | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 49 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 50 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 51 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 52 | V | F | V | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 53 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 54 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 55 | V | F | V | F | V | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 56 | V | F | V | F | V | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 57 | V | F | V | F | V | V | F | V | V | F | F | INCONSISTENCIA(S) |
      | 58 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 59 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 60 | V | F | V | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 61 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 62 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 63 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 64 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 65 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 66 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 67 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 68 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 69 | V | F | V | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 70 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 71 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 72 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 73 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 74 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 75 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 76 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 77 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 78 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 79 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 80 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 81 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 82 | V | F | V | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 83 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 84 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 85 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 86 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 87 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 88 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 89 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 90 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 91 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 92 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 93 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 94 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 95 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 96 | V | F | F | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 97 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 98 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 99 | V | F | F | V | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
      | 100 | V | F | V | F | F | V | F | F | V | F | F | INCONSISTENCIA(S) |
