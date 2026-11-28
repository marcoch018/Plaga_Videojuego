# CONTEXTO DEL PROYECTO: PLAGA — SURVIVOR MILITAR

> **Propósito de este documento:** Proveer contexto técnico, funcional y metodológico completo y conciso del proyecto **Plaga** para que un agente de desarrollo pueda analizar el estado actual, mantener coherencia arquitectónica e implementar las funcionalidades restantes de forma directa y sin errores.

---

## 1. Resumen del Proyecto
* **Nombre:** Plaga (Survivor Militar)
* **Género:** Survivor-like / Horde Survival 2D con vista superior (*top-down*), un jugador.
* **Motor / Lenguaje:** Unity 2D (C#).
* **Contexto:** Proyecto académico (UNSA - Desarrollo de Software para Juegos), desarrollado por un equipo de 2 personas bajo la metodología ágil **SUM** (Scrum adaptado a videojuegos).
* **Concepto Core:** El jugador controla a un soldado de élite con **apuntado y disparo manual** (estilo *20 Minutes Till Dawn*) que debe sobrevivir a oleadas progresivas de insectos mutantes en distintos escenarios, recolectar recursos para subir de nivel y elegir mejoras, hasta lograr la extracción o derrotar al jefe final (**La Reina**).

---

## 2. Arquitectura y Convenciones del Código Actual
* **Idioma del código:** Español para nombres de clases, métodos, variables y comentarios (`MovimientoJugador`, `DisparoJugador`, `RecibirDano`, `vidaMaxima`).
* **Singletons activos:**
  * `GameManager.Instancia` (`bool juegoTerminado`, `GameOver()`).
  * `HUDManager.Instancia` (`SetVida()`, `AddBaja()`, `SetArma()`, `SetIconoArma()`, `SetMunicion()`, `SetXP()`, `SetArmaActiva()`, `MostrarDano()`, `MostrarDanoFatal()`).
  * `GameOverUI.Instancia` (`Mostrar()`, `Reiniciar()`, `Salir()`).
* **Física 2D:** Personajes y enemigos usan `Rigidbody2D` (`gravityScale = 0f`, `freezeRotation = true`). Proyectiles usan `Rigidbody2D` Kinematic con `Collider2D.isTrigger = true`.
* **Scripts existentes (`Assets/Scripts/`):**
  * `MovimientoJugador.cs`: Movimiento suave en 8 direcciones (`Input.GetAxisRaw`).
  * `DisparoJugador.cs`: Apuntado al cursor, rotación/volteo del arma y jugador, munición (30) y 4 armas en arreglos paralelos (`0: Pistola`, `1: Escopeta`, `2: Rifle`, `3: Lanzallamas`).
  * `Proyectil.cs` & `AreaDano.cs`: Dañan a `MovimientoEnemigo` y `MovimientoAvispa`.
  * `MovimientoEnemigo.cs`: IA básica (Larvas/Escarabajos) con comportamientos `Seeking`, `Wandering` y `Combined` + ataque por contacto (`OnCollisionStay2D`).
  * `MovimientoAvispa.cs` & `ProyectilAvispa.cs`: Enemigo volador con patrulla por `PuntoDeSpawn`, mantenimiento de distancia y disparo predictivo hacia el jugador.
  * `VidaJugador.cs`, `PuntoDeSpawn.cs`, `HUDManager.cs`, `GameManager.cs`, `GameOverUI.cs`.

---

## 3. Estado del Backlog por Iteraciones (Metodología SUM)

### Iteración 1: Núcleo Jugable — **[COMPLETADA 100%]**
* [x] **HU-01:** Movimiento libre en 8 direcciones (`MovimientoJugador.cs`).
* [x] **HU-02:** Apuntado y disparo manual hacia el ratón (`DisparoJugador.cs`).
* [x] **HU-03:** Generación progresiva de oleadas (`PuntoDeSpawn.cs`). *(Verificar escalado de +15% cada 20s según RF-03).*
* [x] **HU-04:** Enemigos básicos (Larvas) con persecución directa `Seek` (`MovimientoEnemigo.cs`).
* [x] **HU-05:** Sistema de vida del jugador y Game Over al llegar a 0 (`VidaJugador.cs`, `GameManager.cs`).
* [x] **HU-06:** HUD básico en pantalla: vida, bajas, arma, munición y tiempo (`HUDManager.cs`).

### Iteración 2: Profundidad de Combate y Progresión — **[COMPLETADA 100%]**
* [x] **HU-07 (Alta):** Cambio entre Pistola (1), Escopeta (2), Rifle (3) y Lanzallamas (4).
  * *Resuelto:* Llamada a `HUDManager.Instancia?.SetArmaActiva(i)` integrada y duración de `AreaDano` ajustada a `0.16f`.
* [x] **HU-10 (Media):** Avispas con ataque a distancia predictivo (`MovimientoAvispa.cs`).
* [x] **HU-08 (Alta):** Ganar experiencia (XP) al derrotar enemigos y subir de nivel (`BiomaterialXP.cs`, `ControladorExperiencia.cs`, integración con `HUDManager.SetXP()`).
* [x] **HU-09 (Alta):** Al subir de nivel, pausar combate (`Time.timeScale = 0f`) y mostrar panel UI con **3 opciones de mejora aleatoria** (Daño, Velocidad de movimiento, Vida máxima, Alcance, Cadencia) (`GestorMejoras.cs`, `PanelMejorasUI.cs`, `TarjetaMejoraUI.cs`, `MejorasUIGenerator.cs`).
* [x] **HU-11 (Media):** Uso de **granadas de área** con clic derecho o tecla G (`Granada.cs`, `LanzadorGranadas.cs`).

### Iteración 3: Contenido, Cierre y Meta-progresión — **[COMPLETADA 100%]**
* [x] **HU-12 (Media):** Habilidades especiales activables o pasivas: regeneración continua de salud y escudo energético táctico (`HabilidadesJugador.cs`).
* [x] **HU-13 (Media):** Progresión de escenarios y extracción táctica (`GestorEscenarios.cs`).
* [x] **HU-14 (Alta):** Enfrentamiento contra jefe final (**La Reina**), con patrones de embestida, ráfaga de aguijones radiales, invocación de enjambres y barra de vida (`JefeReina.cs`).
* [x] **HU-15 (Baja):** Progresión persistente entre partidas con guardado de biomaterial y mejoras base permanentes (`GuardadoPersistente.cs`).
* [x] **HU-16 (Media):** Pantalla de **Victoria** militar al derrotar a La Reina o lograr la extracción con estadísticas y botones de reinicio/salida (`VictoriaUI.cs`, `VictoriaUIGenerator.cs`).

---

## 4. Deuda Técnica y Optimizaciones Prioritarias
1. **Unificar interfaz de daño (`IDanable`):** **[RESUELTO]** Se creó la interfaz `IDanable.cs` e implementó en `MovimientoEnemigo.cs`, `MovimientoAvispa.cs` y `JefeReina.cs`. `Proyectil.cs`, `AreaDano.cs` y `Granada.cs` dañan a través de `IDanable`.
2. **Rendimiento / Object Pooling (`RNF-01`):** **[RESUELTO]** Implementado `PoolObjetos.cs` con interfaz `IObjetoPooleable` para sostener >= 30 FPS sin picos de GC Alloc.

---

## 5. Instrucciones Obligatorias para el Agente
Cuando se te solicite implementar una característica o resolver un problema en este proyecto, sigue estrictamente estas reglas:

1. **Respeta la base existente:** No reescribas ni rompas los Singletons (`HUDManager`, `GameManager`, `GameOverUI`) ni los campos públicos ya serializados en los prefabs de Unity (`DisparoJugador`, `MovimientoEnemigo`, `MovimientoAvispa`).
2. **Convención de nombres:** Mantén todo el código nuevo en **español** (clases en `PascalCase`, variables y métodos en `camelCase` o `PascalCase` coherente con el proyecto).
3. **Entrega completa (Código + Editor):** Dado que no tienes acceso directo al editor visual de Unity, cada vez que entregues un script nuevo o modificado, **incluye al final una guía breve y puntual de configuración en el Inspector de Unity** (qué GameObject crear, qué componentes añadir, qué prefabs o referencias de UI arrastrar y qué Tags/Layers verificar).
4. **Priorización SUM:** Enfócate primero en completar los pendientes de la **Iteración 2** (`HU-08`, `HU-09`, `HU-11` y refactorización a `IDanable`) antes de pasar a los elementos de la **Iteración 3** (`HU-12` a `HU-16`).
5. **Código limpio y autocontenido:** Entrega scripts C# completos listos para copiar y pegar sin fragmentos omitidos (`// ... resto del código`), asegurando manejo nulo (`?.` o comprobaciones `!= null`) para evitar `NullReferenceException`.