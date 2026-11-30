# ESTADO DEL PROYECTO: PLAGA — SURVIVOR MILITAR

> **Documento vivo del proyecto (Actualizado — Cierre de Sprint 3 e Integración Total):**
> Describe la visión de diseño, la arquitectura técnica consolidada, el estado real de implementación bajo la metodología ágil **SUM** (Scrum adaptado a videojuegos) y la culminación del **Escenario 3 (Cámara de la Reina)** junto con la **lógica de transición narrativa** de la campaña completa.

---

## 1. Visión y Sentido del Juego
- **Título:** Plaga (Survivor Militar)
- **Género:** *Horde Survival / Bullet Heaven* 2D con vista superior (*top-down*), un jugador.
- **Motor y Entorno:** Unity 2022.3 LTS (C#), Git (`main`).
- **Contexto:** Proyecto académico (UNSA — Desarrollo de Software para Juegos), desarrollado por un equipo de 2 personas bajo metodología ágil **SUM**.
- **Fantasía y Jugabilidad Core:**
  - Inspirado en *20 Minutes Till Dawn*, el jugador encarna a un soldado de élite de contención biológica con **apuntado y disparo manual**, esquivas tácticas, gestión de munición y recarga activa.
  - El soldado debe sobrevivir a oleadas de insectos y arácnidos mutantes en una instalación militar invadida, recolectar **biomaterial (XP)** para subir de nivel y seleccionar mejoras de combate táctico en tiempo real.
  - La campaña progresa a través de **3 escenarios conectados por balizas de evacuación táctica**, culminando en el nido más profundo para derrotar a **La Reina Mutante**.
  - Entre partidas, el biomaterial extraído se invierte en el **Cuartel General** en mejoras base permanentes (blindaje, potencia de fuego, agilidad).

---

## 2. Arquitectura Técnica Consolidada
- **Convenciones de Código:** Todo el código del proyecto (clases, métodos, variables y comentarios) está escrito en **español** siguiendo `PascalCase` para tipos/métodos y `camelCase` para variables.
- **Singletons Principales:**
  - `GameManager.Instancia`: Control del estado global (`juegoTerminado`, flujo de `GameOver()` y pausa).
  - `HUDManager.Instancia`: Actualización reactiva de interfaz (vida con amortiguación suave, escudo, bajas, arma activa, munición, barra de XP, viñeta de daño, objetivo de misión en tiempo real y panel de comunicaciones tácticas de historia).
  - `GestorEscenarios.Instancia`: Control de fases, objetivos de supervivencia, temporizadores de evacuación y transiciones de escena.
  - `AudioManager.Instancia`: Sintetizador de audio procedural en memoria (*zero external dependencies*) que genera dinámicamente disparos de las 4 armas, granadas, rugidos de jefe, sirenas de alerta, fanfarrias de subida de nivel y victoria militar. Persiste entre escenas con `DontDestroyOnLoad`.
  - `GuardadoPersistente.Instancia`: Persistencia local (`PlayerPrefs`) de biomaterial, victorias y niveles de mejoras permanentes. Aplica automáticamente las bonificaciones al jugador en cada carga de escena (`SceneManager.sceneLoaded`).
  - `GameOverUI.Instancia` & `VictoriaUI.Instancia`: Pantallas de finalización de incursión con desglose de estadísticas, epílogo de la historia y navegación hacia el Cuartel General.
- **UI y Flujo de Menús:**
  - `MenuPrincipalUI.cs`: Gestión de la pantalla inicial y navegación hacia la incursión o el Cuartel General.
  - `PanelCuartelUI.cs`: Interfaz de meta-progresión para gastar biomaterial en mejoras permanentes.
  - `MenuPausaUI.cs`: Control de pausa en partida (`Esc`), reanudación y retorno al menú.
- **Contratos y Optimización:**
  - `IDanable`: Interfaz unificada de daño implementada por todos los enemigos (`MovimientoEnemigo`, `MovimientoAvispa`, `JefeReina`), consumida por proyectiles, escopeta, lanzallamas y granadas.
  - `PoolObjetos` & `IObjetoPooleable`: Sistema de *Object Pooling* para proyectiles y efectos, sosteniendo >= 30 FPS estables.
- **Física, Cámara y Animación:**
  - Entidades operan con `Rigidbody2D` (`gravityScale = 0f`, `freezeRotation = true`).
  - Sistema de animación de sprites procedural (`SpriteAnimador.cs` y `AnimadorJugador.cs`) para movimiento direccional de 8 vías, patrulla, ataque y animaciones de muerte de arañas, avispas y soldado.
  - Seguimiento suave de cámara con sacudida táctica (`ScreenShake`) en explosiones, alertas y ataques de jefe.

---

## 3. Estructura de la Campaña y Progresión Narrativa

La campaña de *Plaga* está estructurada en **3 Escenarios interconectados** que guían al jugador desde la superficie hasta el corazón de la colmena alienígena:

| Escenario | Escena Unity | Misión / Historia | Mecánica de Paso de Nivel | Amenazas Clave |
|---|---|---|---|---|
| **Escenario 1: Superficie Militar** | `Nivel1.unity` | *"FASE 1: PERÍMETRO MILITAR"*<br>El complejo de superficie ha caído bajo el ataque del enjambre. El soldado debe resistir en el exterior hasta que el comando desbloquee la compuerta de descenso a las galerías. | Sobrevivir **90 segundos**. Al cumplirse el tiempo, la sirena militar suena y se activa la **Baliza de Extracción (verde)**. Al pisarla, el soldado desciende a la colonia. | Arañas terrestres (Seeker/Wander) y Avispas voladoras a distancia. |
| **Escenario 2: Colonia Subterránea** | `Nivel2_Colonia.unity` | *"FASE 2: LA COLONIA SUBTERRÁNEA"*<br>El soldado desciende a los túneles infestados. El enjambre es más denso y agresivo. Debe abrirse paso hasta que los sensores detecten la brecha a la cámara principal. | Sobrevivir **120 segundos**. Al completarse, se abre la baliza de entrada a la cámara central. Al cruzarla, el soldado entra al nido de la Reina. | Enjambres densos de arañas, avispas con tiro predictivo y mayor frecuencia de oleadas. |
| **Escenario 3: Cámara de la Reina (Nivel Final)** | `Nivel3_CamaraReina.unity` | *"FASE FINAL: ANIQUILACIÓN BIOLÓGICA"*<br>El soldado llega a la arena cerrada del nido central. No hay extracción previa: las salidas están selladas por biomasa. La única opción es erradicar a la Reina. | **Derrotar a La Reina Mutante**. Al llegar su salud a 0, la Reina muere, los esbirros se dispersan y se despliega la pantalla de **Victoria Definitiva con Epílogo Militar**. | **La Reina Mutante** (embestidas, ráfaga radial de aguijones e invocación de esbirros) + 8 spawners perimetrales. |

---

## 4. Lógica de Transición e Historia del Juego

### A. Comunicación Táctica y Briefings de Misión (`HUDManager` + `GestorEscenarios`)
- Al comenzar cada nivel, el sistema emite una **transmisión de comando (`[COMM-LINK]`)** en la parte superior del HUD con sonido de alerta (`AudioManager.PlayAlerta`):
  - **Nivel 1:** *"Infección biológica en superficie. Resiste las oleadas de arañas y avispas hasta que el comando desbloquee la compuerta de descenso a las galerías."*
  - **Nivel 2:** *"Has descendido a los nidos subterráneos. La feromona del enjambre es crítica. Sobrevive hasta localizar la brecha hacia la cámara central de la Reina."*
  - **Nivel 3:** *"¡ALERTA MÁXIMA! Contacto visual con La Reina Mutante. Las salidas están bloqueadas por biomasa. ¡DESTRUYE A LA REINA PARA ERRADICAR LA PLAGA!"*
- En el HUD, un indicador muestra el estado en vivo:
  - En niveles 1 y 2: `OBJETIVO: RESISTIR ASEDIO — EXTRACCIÓN EN MM:SS`.
  - En nivel 3: `OBJETIVO PRIORITARIO: ¡ELIMINA A LA REINA MUTANTE!` con la barra de vida colosal del jefe.

### B. Cómo se pasa de Nivel (`ZonaExtraccion.cs`)
- La **Zona de Extracción** inicia bloqueada e invisible al inicio de los niveles 1 y 2 para evitar evacuaciones prematuras.
- Al llegar el temporizador a 0:
  1. Suena la alarma militar de evacuación (`PlayAlerta`).
  2. La pantalla realiza un leve temblor táctico (`ScreenShake`).
  3. Se activa la **Baliza de Extracción**, desplegando un halo militar procedural parpadeante con retícula táctica y rotación continua.
  4. El HUD notifica: `¡BALIZA DE EXTRACCIÓN ACTIVA! [DIRÍGETE A LA ZONA VERDE]`.
  5. Cuando el jugador entra en el radio de la baliza:
     - Suena el efecto de compuerta/teletransporte (`AudioManager.PlayTransicion`).
     - Se muestra el aviso: *"Despliegue confirmado. Descendiendo al siguiente sector..."*.
     - Se carga limpiamente el siguiente nivel de la campaña conservando estáticamente el nivel alcanzado, la XP y las cartas de mejora elegidas en `ControladorExperiencia.cs` y `GestorMejoras.cs`.

### C. Cómo Acaba el Juego: Desenlace y Epílogo Militar (`VictoriaUI.cs` y `GameOverUI.cs`)
- En el **Nivel 3**, el combate contra **La Reina Mutante** es a muerte:
  - Al agotarse su salud (650 HP), la Reina ruge, detona una onda expansiva con temblor de pantalla (`ScreenShake`), desactiva todos los spawners perimetrales de la arena, neutraliza a los esbirros restantes y suelta 8 fragmentos de `BiomaterialXP` con un total de **500 XP**.
  - Suena la fanfarria militar de victoria (`AudioManager.PlayVictoria`).
  - Se abre la pantalla final de **Victoria Militar con Epílogo Narrativo**:
    - **Título:** *"¡AMENAZA BIOLÓGICA ERRADICADA!"*
    - **Epílogo:** *"La Reina Mutante ha sido destruida en el nido central. Sin su liderazgo psíquico, el enjambre se dispersa y la plaga ha sido erradicada. El equipo de extracción aérea te ha evacuado con honores militares. ¡La humanidad está a salvo gracias a tu valentía, soldado!"*
    - **Estadísticas de la Misión:** Tiempo total en combate, bajas totales confirmadas, rango militar alcanzado y biomaterial extraído.
    - **Acciones:**
      1. **VOLVER AL CUARTEL GENERAL (MENÚ):** Lleva al soldado al Menú Principal para acceder al Cuartel General (`PanelCuartelUI`) e invertir su biomaterial en blindaje, potencia balística y agilidad permanentes.
      2. **REPETIR CAMPAÑA:** Reinicia la incursión desde el Nivel 1.
      3. **SALIR DEL JUEGO:** Cierra la aplicación.
- En caso de derrota (`GameOverUI.cs`), se incluye el botón **"VOLVER A LA BASE (MENÚ)"** además de reiniciar escena, permitiendo conservar y gastar el biomaterial obtenido.

---

## 5. Progreso Detallado por Historias de Usuario (SUM)

### Iteración 1: Núcleo Jugable — **[COMPLETADO 100%]**
- [x] **HU-01:** Movimiento libre en 8 direcciones con aceleración suave (`MovimientoJugador.cs`).
- [x] **HU-02:** Apuntado manual al cursor y disparo (`DisparoJugador.cs`).
- [x] **HU-03:** Puntos de spawn perimetrales con escalado progresivo (+15% cada 20s) (`PuntoDeSpawn.cs`).
- [x] **HU-04:** Enemigos básicos (arañas) con estados Seeking, Wandering y Combined (`MovimientoEnemigo.cs`).
- [x] **HU-05:** Sistema de vida del jugador y pantalla de Game Over con opción de volver al cuartel (`VidaJugador.cs`, `GameOverUI.cs`).
- [x] **HU-06:** HUD táctico militar: vida con barra de daño suave, contador de bajas, temporizador y munición (`HUDManager.cs`).

### Iteración 2: Profundidad de Combate y Progresión — **[COMPLETADO 100%]**
- [x] **HU-07:** Arsenal de 4 armas conmutables (`1: Pistola`, `2: Escopeta`, `3: Rifle`, `4: Lanzallamas`) con HUD reactivo de armas activas/inactivas.
- [x] **HU-08:** Ganancia de biomaterial (XP) al matar enemigos y escalado de niveles (`BiomaterialXP.cs`, `ControladorExperiencia.cs`).
- [x] **HU-09:** Pausa táctica al subir de nivel con selección entre 3 cartas aleatorias (Daño, Velocidad, Vida, Alcance, Cadencia) (`GestorMejoras.cs`, `PanelMejorasUI.cs`, `TarjetaMejoraUI.cs`).
- [x] **HU-10:** Enemigo avispa con vuelo, mantenimiento de distancia de combate y disparo predictivo con compensación de velocidad (`MovimientoAvispa.cs`, `ProyectilAvispa.cs`).
- [x] **HU-11:** Granadas militares explosivas con daño radial y Screen Shake (`Granada.cs`, `LanzadorGranadas.cs`).

### Iteración 3: Escenarios, Cierre y Meta-progresión — **[COMPLETADO 100%]**
- [x] **HU-12:** Habilidades defensivas tácticas del soldado: escudo energético absorbente y regeneración (`HabilidadesJugador.cs`).
- [x] **HU-13:** Progresión de 3 escenarios con briefings narrativos y balizas de evacuación (`GestorEscenarios.cs`, `ZonaExtraccion.cs`).
- [x] **HU-14:** Jefe Final (**La Reina Mutante**) con embestida, ataque radial de 8 proyectiles, invocación de enjambres y barra de salud dedicada (`JefeReina.cs`, `Nivel3_CamaraReina.unity`).
- [x] **HU-15:** Meta-progresión persistente: Menú Principal, Cuartel General con compra de mejoras permanentes guardadas en `PlayerPrefs` (`MenuPrincipalUI.cs`, `PanelCuartelUI.cs`, `GuardadoPersistente.cs`).
- [x] **HU-16:** Pantalla de Victoria con epílogo militar narrativo, estadísticas finales y retorno al Cuartel (`VictoriaUI.cs`).

---

## 6. Verificación Técnica y Configuración de Escenas (`EditorBuildSettings`)
- **Compilación de Scripts:** Los 35 scripts en `Assets/Scripts/` validados con **0 errores de compilación**.
- **Registro en `ProjectSettings/EditorBuildSettings.asset`:**
  1. `Index 0:` `Assets/Scenes/MenuPrincipal.unity` (Menú Principal y Cuartel General)
  2. `Index 1:` `Assets/Scenes/Nivel1.unity` (Escenario 1: Superficie Militar)
  3. `Index 2:` `Assets/Scenes/Nivel2_Colonia.unity` (Escenario 2: Colonia Subterránea)
  4. `Index 3:` `Assets/Scenes/Nivel3_CamaraReina.unity` (Escenario 3: Cámara de la Reina y Nivel Final)

---

## 7. Próximos Pasos de Validación y Entrega
1. **Ejecutar prueba de juego (*Playtest*) completa:**
   - Iniciar desde `MenuPrincipal.unity` y validar el menú de pausa (`MenuPausaUI.cs`).
   - Iniciar Incursión (`Nivel1`), comprobar briefing `[COMM-LINK]`, resistir 90s hasta la activación de la baliza verde y entrar en ella.
   - En `Nivel2_Colonia`, comprobar la transmisión de la colonia, resistir 120s hasta abrir la brecha y entrar a la baliza.
   - En `Nivel3_CamaraReina`, combatir contra La Reina Mutante hasta derrotarla, verificar rugido/victoria, soltura de 500 XP y pantalla de epílogo.
   - Presionar **"VOLVER AL CUARTEL GENERAL"** y comprobar que el biomaterial ganado se puede gastar en `PanelCuartelUI`.
2. **Sincronizar en Git (`main`):**
   - Confirmar que los cambios de escenas y scripts consolidados estén respaldados en el repositorio remoto antes de generar el ejecutable final (`Build`).