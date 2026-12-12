# Registro técnico — 10.1b — 10/12/2026

- Autoridad: GDD Maestro v2.2, §26. DOCX solo leído; SHA-256 esperado `53E4B4F1A2961B5E450B11DEDF6F147187713B506043FDFBB8E85EF268078C1B`.
- Sustituido el fondo duplicado de 10.1 por atenuación de la reproducción original. No se pausa/reinicia/busca el transporte al abrir/cerrar desde gameplay.
- Compensación temporal de lectura exclusiva del Tutorial; plazo y gracia protegidos, snapshot de checkpoint coherente. Otros modos conservan compensación cero.
- Tarjeta 0.28 s con fade/escala/desplazamiento; música 0.4 s hasta 30 % del ajuste personal, transiciones interrumpibles sin corutinas.
- Inicio de barrera ligado a la explicación, no a una etapa posterior; ventaja segura tutorial y aceleración existente desde cero. Reabrir no recoloca frontera.
- Objetivo NOVAS con cinco IDs posteriores a activación y deduplicación entre reintentos. Reserva de cinco IDs posteriores hasta enseñar la mecánica; sin mover geometría ni cambiar recompensas.
- Redacción para jugadores; tres etapas y quince lecciones conservadas.
- Verificación y limitaciones: [informe](README_PHASE_101B.md), [aceptación manual](CHECKLIST_MANUAL_PHASE_101B.md), [evidencia](../TestResults/Phase101b/).
- No se modifica GDD, no se inicia overhaul visual y no se declara aprobación del autor.

Verificación final: 71 + 60 + 84 = 215 comprobaciones automáticas aprobadas; build Windows sin errores (7 warnings). Play Mode interactivo, audición, recorrido de quince lecciones y aprobación del autor pendientes. Evidencia final en CoreFinal, AudioRegression e IntegrationFinal. El visual de frontera puede finalizar su fade durante lectura sin consumir progreso; el feedback evita integrar el intervalo leído al volver al control.
