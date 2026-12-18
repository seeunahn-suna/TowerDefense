# Faro Norte

Tower Defense en 3D · Módulo 20 · Unity 2022.3.62f3 · Git LFS

Protege el faro de tres oleadas que desembarcan en el muelle. Cada enemigo que alcanza el faro y termina su ataque le quita uno de sus cuatro puntos de vida.

![La isla, las cinco torres y el camino del puerto al faro](Documentacion/FaroNorte.jpg)

## Cómo jugar

1. Instala Git LFS y ejecuta `git lfs install`. Clona el repositorio con `git clone https://github.com/seeunahn-suna/TowerDefense.git`. Si ya lo clonaste sin LFS, ejecuta `git lfs pull` en la carpeta del repositorio.
2. En Unity Hub abre la carpeta **My project** con Unity 2022.3.62f3.
3. Abre [FaroNorte.unity](My%20project/Assets/Scenes/FaroNorte.unity) y pulsa **Play**. La escena de plantilla `SampleScene` sigue vacía.
4. Pulsa **Iniciar oleada** o la barra espaciadora. Puedes probar la formación inicial o cambiarla antes de cada oleada. Elige una ficha y luego pulsa la base que quieras sustituir.
5. Usa **1x / 2x** para cambiar el ritmo. Pulsa **Esc** o el botón de pausa para continuar o reiniciar. Si el faro sobrevive a la tercera oleada, ganas.

## Torres y proyectiles

Cada [prefab](My%20project/Assets/Defensa/Prefabs) tiene su propio cabezal y puntos de disparo. La torre apunta al enemigo más avanzado dentro de su alcance. Las tres primeras formas siguen la lección de EBAC. Las dos últimas son propuestas para este escenario.

| Torre | Ataque | Uso |
|---|---|---|
| Cañón | Lanza un proyectil dirigido de 10 puntos. | Daño sostenido en la entrada. |
| Gemela | Dispara dos proyectiles de 6 puntos desde bocas independientes. | Concentrar el fuego en una curva. |
| Radar | La antena parabólica emite un láser de 13 puntos. | Cubrir dos tramos a distancia. |
| Glaciar | Un cristal estalla en un radio de 2,5 unidades. Inflige 4 puntos y reduce la velocidad un 58 % durante 2,2 segundos. | Mantener a varios invasores dentro del alcance de las demás torres. |
| Bobina | El arco eléctrico salta hasta dos veces, con daño de 8, 7 y 6 puntos. | Castigar grupos sin repetir objetivos. |

![Combate con los buzos de la versión pública](Documentacion/Combate.jpg)

## Organización del proyecto

- [Defensa](My%20project/Assets/Defensa/Defensa.cs) controla la preparación, las oleadas, la pausa y el resultado.
- [Torre](My%20project/Assets/Defensa/Torre.cs) y [Proyectil](My%20project/Assets/Defensa/Proyectil.cs) gestionan el apuntado, las descargas y los impactos.
- [Enemigo](My%20project/Assets/Defensa/Enemigo.cs) sigue los 19 puntos del camino, actualiza la vida y reproduce los estados `Idle`, `Walk` y `Attack`.
- El escenario incluye un muelle, una ruta a menor altura que los puestos de defensa y un faro. Los nombres de la jerarquía están en coreano. La interfaz de juego está en español.

## Personajes

La copia pública incluye un buzo original con tres animaciones propias. También se puede activar un personaje de [Mixamo](https://www.mixamo.com/) con el [importador de Unity](My%20project/Assets/Defensa/Editor/ImportarMixamo.cs). Los archivos de Adobe quedan en `Assets/MixamoLocal`, fuera de Git, conforme a las [indicaciones de distribución de Mixamo](https://community.adobe.com/questions-696/mixamo-faq-licensing-royalties-ownership-eula-and-tos-589400).

Para instalar los movimientos, descarga tres FBX del mismo personaje, uno de espera con el modelo incluido (*With Skin*), otro de marcha en el sitio (*In Place*) y otro de ataque. En Unity, fuera de Play, usa **Faro Norte → Importar tres FBX de Mixamo** y selecciónalos en ese orden. Unity prepara el avatar humanoide, el controlador y el prefab local. La partida lo detecta automáticamente.

## Verificación

Las [pruebas de juego](Documentacion/Pruebas.txt) cubren la configuración inicial, sustitución de torres, pausa, velocidad, combate, victoria y derrota. Para comprobar los ataques al faro, desactiva los cinco componentes Torre antes de comenzar. Repite con las defensas activas para probar la victoria.
