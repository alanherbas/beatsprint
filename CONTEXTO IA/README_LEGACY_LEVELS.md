# Catálogo Legacy

Hay 15 entradas configurables `Legacy_01`–`Legacy_15`, visibles en un selector de 3 columnas y 5 filas. **Las quince canciones oficiales están pendientes**. No se inventan títulos, artistas ni duración oficial, y no se presenta freak_it como quince canciones diferentes.

Cada `GameLevel` contiene ID, número, seed, dificultad, extensión estimada, módulos permitidos, track, perfil de análisis, tema opcional, persecución y deadline. `MusicTrackData` conserva AudioClip, título/artista, BPM y offset. Los módulos iniciales favorecen suelo ancho, rampas, gaps y slide; los intermedios incorporan bordes, bifurcaciones, paredes y pads; los últimos incorporan cadenas y cables.

Para probar el catálogo sin las pistas oficiales usa **Prueba con freak_it — PROVISIONAL**. El botón oficial permanece desactivado sin audio definitivo. Las pruebas tienen su propio registro `.preview`: pueden desbloquear la prueba siguiente, pero no otorgan victoria oficial ni moneda Legacy. Legacy 01 requiere terminar las cuatro lecciones.

Para incorporar una canción autorizada: crea/asigna su MusicTrackData, BPM/offset, análisis si está disponible, duración objetivo y tema; desactiva `Provisional Audio`. Revisa su receta, capacidad física y presupuesto Music Deadline. Incrementa `revision` si cambias reglas de autoría y solicita una nueva generación. No se sobrescriben archivos de recetas históricas.

Las recetas se conservan por fingerprint y no cambian al morir o repetir. La validación mantiene separados el testigo de finalización y el de todas las NOVAS. Sigue siendo una aproximación geométrica/física; no sustituye pruebas humanas. Las cantidades de NOVAS provienen de la receta y no de un total fijo.

Las quince pruebas ya tienen un `developmentRecipe` explícito bajo `GameData/DevelopmentRecipes`. `Tools → Beatsprint → Phase 08 → Bake Explicit Development Recipes` genera assets por fingerprint y cambia las referencias de desarrollo sin sobrescribir recetas anteriores. Si modificas la autoría de un preview, vuelve a ejecutar ese bake y aumenta su revisión. Sus cantidades de NOVAS aparecen en el detalle del selector. Una prueba sólo puede desbloquear otra prueba: un nivel con canción oficial exige completar oficialmente su predecesor.

Los primeros tres modos/escenas del runner y Parkour_Prototype siguen disponibles como prototipos. Este catálogo no sustituye sus recetas.
