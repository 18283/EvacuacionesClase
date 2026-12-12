# Simulacro de Evacuación — FICCT

Proyecto de Unity (Unity 6 / URP + Input System + AI Navigation) que simula una evacuación en el edificio de la FICCT. Escena principal: `Assets/Scenes/Escenario.unity`.

---

## Controles

| Acción | Control | Implementado en |
|---|---|---|
| Moverse | `WASD` (Input System) | `Assets/Scripts/ControladorPrimeraPersona.cs` / `Assets/InputSystem_Actions.inputactions` |
| Mirar | Mouse | `Assets/Scripts/ControladorPrimeraPersona.cs` |
| Correr | `Shift` (Input System) | `Assets/Scripts/ControladorPrimeraPersona.cs` |
| Agacharse / levantarse | `C` | `Assets/Scripts/ControladorPrimeraPersona.cs` |
| Activar alarma | `F` (acércate al pulsador) | `Assets/Scripts/Emergencia/PulsadorAlarma.cs` |
| Ayudar a personas heridas / guiar a la persona desorientada | `E` | `Assets/Scripts/Emergencia/PersonaEvacuando.cs` |
| Recoger / devolver extintor | `G` | `Assets/Scripts/Emergencia/ControlExtintor.cs`, `Assets/Scripts/Emergencia/ExtintorPickup.cs` |
| Rociar con extintor | Clic izquierdo | `Assets/Scripts/Emergencia/ControlExtintor.cs` |
| Reiniciar tras morir | `R` | `Assets/Scripts/Emergencia/SaludJugador.cs` |
| Reiniciar desde resultados | Botón “Reiniciar” | `Assets/Scripts/Emergencia/GestorResultados.cs` |

> El simulacro **no inicia automáticamente**: hay que activar la alarma con `F`.

---

## Misiones

1. **Activar la alarma:** acércate al pulsador y pulsa `F`. Esto inicia la emergencia, enciende fuegos, apaga los focos y hace que las personas evacúen.
2. **Persona desorientada (`Persona_8`, Piso 1):** antes de la alarma camina normal; al sonar la alarma se queda quieta hasta que te acercas y la guías con `E`. Luego te sigue al punto de encuentro.
3. **Personas heridas (`Persona_11` Piso 2, `Persona_21` Piso 3, `Persona_31` Piso 4):** aparecen tiradas en el pasillo tras la alarma. Acércate, pulsa `E` y síguelas hasta el punto de encuentro.
4. **Extintor (opcional pero útil):** recoge un extintor con `G`, apaga fuegos pequeños con clic izquierdo y devuélvelo cerca de su lugar original con `G`. Los fuegos grandes no se apagan.

Al terminar el tiempo límite (**10 minutos** desde que suena la alarma) aparece la pantalla de resultados con:
- Tiempo de evacuación.
- Personas salvadas (`/4`: desorientada + 3 heridas).
- Misiones de apoyo cumplidas.
- Éxito / Fracaso (éxito con **3 o 4** personas salvadas).
- Botón para reiniciar.

---

## Dónde está implementado cada requerimiento

### 1. Ambiente de la FICCT

| Requerimiento | Implementación |
|---|---|
| Edificio de 4 pisos, varias aulas, laboratorio, escalera y patio/punto de encuentro | Escena `Assets/Scenes/Escenario.unity`: pisos PB–P4 (bases Y `0, 4.5, 9, 13.5, 18`), aulas `Aula_1..6`, `Aula_11..16`, `Aula_21..26`, `Aula_31..36` y aulas del Piso 4, `Escalera_Emergencia`, `Escalera_L`, `PuntoEncuentro` (patio, fuera del edificio). |
| Computadoras en las aulas | Prefab `Assets/Prefabs/Computadora.prefab` (Monitor, Teclado, Mouse); instancias en aulas desde `Aula_31` en adelante, sobre las mesas. |
| Al menos dos salidas, una de emergencia | Salida principal: `Pared_Puerta_80m_Este_P0` (este, planta baja). Salidas de emergencia: `Pared_PuertaEmergencia_80m_Oeste_P0..P4` (oeste, PB + 4 pisos). |
| Colisiones coherentes (no atravesar paredes ni salirse) | Colliders de paredes/muebles en la escena; límite de escenario en `Assets/Scripts/LimiteEscenario.cs`; NavMesh horneado del edificio y rampas/escaleras. |

### 2. Más personas en movimiento

| Requerimiento | Implementación |
|---|---|
| Al menos 20 personas con NavMesh en distintas aulas/pisos | 20 `NavMeshAgent` (`Persona_1..8`, `Persona_11..14`, `Persona_21..24`, `Persona_31..34`), 4 por piso. Script: `Assets/Scripts/Emergencia/PersonaEvacuando.cs`. |
| Actividad propia antes de la alarma | `PersonaEvacuando` tiene modo de deambulación por pasillos/aulas, restringido a su piso (`velocidad` y puntos de ruta variados). |
| Al sonar la alarma evacúan al punto de encuentro | `GestorEmergencia.IniciarEmergencia()` (`Assets/Scripts/Emergencia/GestorEmergencia.cs`) dispara el evento que cambia a todas las personas a modo evacuación. |
| Velocidades y rutas variadas | Velocidades por agente en `PersonaEvacuando`; rutas de deambulación y evacuación diferentes; `RecalcularRutaAhora()` + ruta alternativa por puerta trasera cuando se bloquea la salida. |
| Al menos una persona desorientada o que espera guía | `Persona_8` (Piso 1): se queda quieta al sonar la alarma y solo sigue al jugadortras interactuar con `E` (`requiereGuia` / `esperandoGuia` en `PersonaEvacuando.cs`). |

### 3. Misiones extra

| Requerimiento | Implementación |
|---|---|
| Al menos 3 personas atrapadas/heridas, interactuar con `E` y que sigan al jugador | `Persona_11`, `Persona_21`, `Persona_31` en `Assets/Scenes/Escenario.unity`; lógica en `PersonaEvacuando.cs` (`estaHerida`, tecla `E`, seguir al jugador). |
| Misión adicional: activar pulsador de alarma | `Assets/Scripts/Emergencia/PulsadorAlarma.cs` (tecla `F`), objeto `PulsadorAlarma` en la escena. |
| Pantalla de resultados con tiempo, salvadas, misiones, éxito/fracaso y reinicio | `Assets/Scripts/Emergencia/GestorResultados.cs` + `PanelResultados` en la escena. Límite `600s`, conteo de 4 misiones, botón de reinicio. |

### 4. Nuevas implementaciones

| Requerimiento | Implementación |
|---|---|
| Extintor: recoger, raycast + partículas, solo fuegos pequeños; grandes obligan a evacuar | `Assets/Prefabs/` extintor, `Assets/Scripts/Emergencia/ExtintorPickup.cs`, `Assets/Scripts/Emergencia/ControlExtintor.cs` (`G`, clic izquierdo, `Raycast`, `ParticleSystem`), `Assets/Scripts/Emergencia/Fuego.cs` (`IntentarApagar()`: grande = aviso “Evacúa”). |
| Propagación de fuego y humo con temporizadores/corrutinas | `Assets/Scripts/Emergencia/GestorFuego.cs` (pequeños cada 35 s, grandes cada 75 s, fuegos de entrada a los 35 s) y `Assets/Scripts/Emergencia/Fuego.cs`; humo en `Assets/Scripts/Emergencia/HumoAmbiente.cs`. |
| Humo: perder vida más rápido de pie que agachado | `Assets/Scripts/Emergencia/SaludJugador.cs`: `0.8/s` de pie, `0.2/s` agachado (escalado por densidad y solo dentro de límites del edificio); `ControladorPrimeraPersona.EstaAgachado`. |
| Ruta bloqueada: salida bloqueada por fuego; NavMesh recalcula usando `NavMeshObstacle` con carve | `Assets/Scripts/Emergencia/Fuego.cs` (`NavMeshObstacle.carving = true`, `bloqueaSalidaPrincipal` en `Fuego_PB_2`/`Fuego_PB_3`); `Assets/Scripts/Emergencia/PersonaEvacuando.cs` (`RecalcularRutaAhora()`, `ActivarRutaAlternativaGlobal()`, ruta por puerta trasera y exterior). |
| Señalización con Shader Graph: cambia de color/parpadea (normal, emergencia, bloqueada) | `Assets/Shaders/SenalSalida.shadergraph` (Shader Graph URP, propiedad `ColorSenal`), `Assets/Materials/Mat_SenalSalida.mat`, `Assets/Prefabs/SenalSalida.prefab`, `Assets/Scripts/Emergencia/SenalSalida.cs` (verde/rojo/amarillo + parpadeo). |
| Al empezar la emergencia se cortan las luces normales y quedan solo las de emergencia | `Assets/Scripts/Emergencia/GestorSenalesSalida.cs`: apaga los `Light` bajo `Focos` al iniciar la emergencia; las señales de salida permanecen encendidas con su color/estado. |

---

## Cómo probar

1. Abrir `Assets/Scenes/Escenario.unity`.
2. Play desde el inicio.
3. Antes de `F`: focos encendidos, señales en verde, personas deambulando por su piso.
4. Acercarte al pulsador y pulsar `F`.
5. Ver: focos apagados, señales en rojo, fuegos, humo y personas evacuando.
6. Cuando el fuego bloquea la entrada principal, las señales de esa salida pasan a amarillo y las personas salen por las puertas traseras rodeando el edificio hasta `PuntoEncuentro`.
7. Al terminar el tiempo, revisar `PanelResultados` y reiniciar.


## Video y Ejecutable
[Carpeta en Google Drive (Video demostrativo y Ejecutable .zip)](https://drive.google.com/drive/folders/14aZjqxBCXuXINtqb1IpTVk7AdE4v_TiD?usp=drive_link)
