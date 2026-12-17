# Valle del Ocaso

Materia: Lenguajes de Programación | Periodo: 2026-2 | Estado: Completado

Nivel de plataformas con saltos, objetos coleccionables, vida y sonido.

## Equipo de trabajo

- [Bryan Grogan](https://github.com/BryanGrogan24)

## Capturas / Demo

![Valle del Ocaso · vista principal](docs/screenshots/main.png)

**Demostración propuesta.** Recoger una moneda y verificar el contador. Tocar un obstáculo y comprobar que la vida cambia sin duplicar el impacto.

## Funcionalidad

- [x] Desplazar al personaje en la escena inicial. [Commit ffeda47](https://github.com/BryanGrogan24/Unity/commit/ffeda4728b40887064fa70af3a3daa2a74a943c0)
- [x] Añadir salto, animaciones y prefab. [Commit 26c64ca](https://github.com/BryanGrogan24/Unity/commit/26c64ca13ccc0ad2a7e68e78522c427ea678e34e)
- [x] Coordinar monedas, vida, sonido e interfaz. [Commit 55522a6](https://github.com/BryanGrogan24/Unity/commit/55522a6c803a5aae52144cdcb4604769d5eb8c93)
- [x] Completar el nivel Valle del Ocaso. [Commit 4deb401](https://github.com/BryanGrogan24/Unity/commit/4deb401d1735a97afa4ff1071592c38982aa1388)

## Tecnologías

`Unity 2D` | `C#` | `TextMesh Pro`

## Ejecución

Con Git instalado y acceso al repositorio, partir de un directorio nuevo.

```bash
git clone https://github.com/BryanGrogan24/Unity.git proyecto
cd proyecto
```

El repositorio contiene solamente `Assets/`. Crear un proyecto 2D de prueba en Unity con URP y TextMesh Pro. Con el editor cerrado, importar el contenido de Assets conservando los archivos .meta. Abrir `Assets/Scenes/SampleScene.unity`, revisar entradas, capas y dependencias y pulsar Play. La versión original y los ajustes no están versionados, por lo que la reproducción exacta sigue pendiente.

## Métricas de Progreso

| Indicador | Valor |
|---|---|
| Commits totales | 4 |
| Issues / PRs fusionados | 0 / 0 |
| Cobertura de pruebas | Sin porcentaje verificado |
| Última actualización | 2026-12-03 |

Corte del 17 de diciembre de 2026 sobre [`main` · 4deb401](https://github.com/BryanGrogan24/Unity/commit/4deb401d1735a97afa4ff1071592c38982aa1388). El recuento incluye los commits alcanzables desde esa revisión, incluidos los del equipo. Las incidencias y los PR corresponden al repositorio completo.

## Reflexión y Aprendizajes

**Habilidad y conceptos aplicados.** Separar los componentes de salud y coleccionables ayuda a distinguir una recompensa de una colisión dañina. El contador visual debe reflejar el estado de juego incluso al reiniciar el nivel.

**Qué funcionó bien.** La interfaz separa vida, monedas y puntos, lo que permite observar el efecto de una colisión.

**Qué se podría mejorar.** Versionar Packages y ProjectSettings y probar la restauración del nivel con una partida nueva.
