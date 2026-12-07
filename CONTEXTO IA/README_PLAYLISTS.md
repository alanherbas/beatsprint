# Playlists

En **Mi música → Playlists** puedes crear, abrir, renombrar y borrar listas. Cada una tiene ID estable, nombre, fechas UTC, canciones ordenadas y modo lineal/aleatorio. Los títulos no se utilizan como claves.

**Añadir canciones** permite seleccionar varias filas. Una canción aparece como máximo una vez por playlist. **Quitar** elimina solo su pertenencia; los controles ↑/↓ cambian el orden y son utilizables mediante navegación de botones. El drag & drop queda como mejora futura; no es necesario para reordenar.

**Borrar playlist** requiere confirmación y conserva las canciones. **Eliminar de biblioteca**, desde Canciones, tiene una confirmación distinta, elimina sus relaciones con todas las playlists y conserva el archivo musical original.

`PlaylistService` valida nombres de 1–64 caracteres y guarda cada operación mediante `SaveService`. Si falla el guardado se restaura el estado anterior. La carga depura miembros inexistentes, duplicados y modos inválidos. No hay miembros duplicados ni claves basadas en nombres.

## Sesión de juego

Lineal conserva el orden de la lista. Aleatorio crea una permutación local al comenzar; consultarla no vuelve a sortearla y no repite canciones dentro del ciclo. Se guarda una instantánea en `GameFlowController`, independiente de la semilla del recorrido. Cerrar la aplicación termina esa sesión de reproducción; la playlist y su modo permanecen guardados.

Al ganar aparecen resultados y **Siguiente canción**. No se cambia audio durante el parkour ni se hace crossfade a mitad de una acción. Reintentar conserva la canción y la receta actual. Al volver al menú se puede recuperar la playlist; **Continuar** permite pasar a la siguiente disponible. **Jugar playlist** inicia una nueva sesión.

Una canción ausente se omite sin bloquear las demás; se puede reparar desde Canciones. Un fallo de preparación vuelve a la biblioteca y permite continuar. Una lista vacía no inicia gameplay. El reloj musical, la Chase Zone y Music Deadline conservan sus responsabilidades normales.

Las estadísticas Free se acumulan por ID de canción: intentos, muertes, mejor estilo, NOVAS y Mastered. No conceden moneda Legacy ni desbloqueos oficiales. Las recetas siguen siendo por canción, BPM, offset, configuración y semilla.

Pruebas: [Checks.txt](../TestResults/Phase082/Checks.txt) y los informes standalone de esta fase. Las pruebas de resultados identifican explícitamente los fixtures de meta; no equivalen a recorrer físicamente cada nivel.
