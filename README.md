# MediaDrops

## Descripción

MediaDrops es una aplicación de escritorio desarrollada en C# que proporciona una interfaz gráfica para utilizar `yt-dlp` de forma sencilla y organizada.

El proyecto tiene como finalidad ofrecer una experiencia cómoda para realizar descargas de contenido multimedia sin necesidad de utilizar la línea de comandos, aprovechando las capacidades de `yt-dlp` y `ffmpeg`.

Este proyecto está destinado exclusivamente para uso personal y como práctica de desarrollo de aplicaciones de escritorio con .NET.

---

## Objetivo

Desarrollar una aplicación moderna que permita:

- Descargar videos mediante una interfaz gráfica.
- Obtener información del contenido antes de descargarlo.
- Seleccionar calidad y formato de descarga.
- Descargar únicamente el audio cuando sea necesario.
- Visualizar el progreso de las descargas.
- Gestionar múltiples descargas de forma organizada.
- Mantener una arquitectura limpia y fácilmente extensible.

---

## Objetivos técnicos

Durante el desarrollo se busca aplicar buenas prácticas de desarrollo en C# y .NET, incluyendo:

- Separación de responsabilidades.
- Arquitectura escalable.
- Código mantenible.
- Componentes reutilizables.
- Manejo adecuado de procesos externos (`yt-dlp` y `ffmpeg`).
- Manejo de errores y validaciones.

---

## Tecnologías previstas

- C#
- .NET
- WPF (por definir)
- yt-dlp
- FFmpeg

---

## Alcance inicial

La primera versión debería permitir:

- Introducir una URL.
- Obtener la información del contenido.
- Mostrar título y miniatura.
- Elegir formato de descarga.
- Descargar el contenido.
- Mostrar el progreso.

Las funcionalidades adicionales se incorporarán progresivamente.

---

## Aspectos por definir

Antes de comenzar el desarrollo es necesario establecer:

### Arquitectura

- [ ] Patrón de arquitectura (MVVM u otro)
- [ ] Organización del proyecto
- [ ] Gestión de dependencias

### Interfaz

- [ ] Diseño de la ventana principal
- [ ] Navegación
- [ ] Tema visual
- [ ] Experiencia de usuario

### Descargas

- [ ] Ubicación por defecto
- [ ] Gestión de historial
- [ ] Descargas simultáneas
- [ ] Cancelación de descargas
- [ ] Reintentos automáticos

### Integración

- [ ] Gestión de `yt-dlp`
- [ ] Gestión de `ffmpeg`
- [ ] Actualización automática de dependencias

### Configuración

- [ ] Preferencias del usuario
- [ ] Formato por defecto
- [ ] Calidad preferida
- [ ] Idioma
- [ ] Persistencia de configuración

---

## Estado del proyecto

🚧 En planificación.

Actualmente este repositorio sirve como punto de partida para documentar el alcance y la dirección del proyecto. El README evolucionará conforme avance el desarrollo.

---

## Third-Party Software

This application uses:

- yt-dlp (https://github.com/yt-dlp/yt-dlp)
- FFmpeg (https://ffmpeg.org/)

These components are distributed under their respective licenses.

---

## Licencia

Este proyecto está licenciado bajo **PolyForm Noncommercial 1.0.0**.

Se permite el uso, estudio y modificación del código con fines personales, educativos y de investigación.

No se permite el uso comercial del software ni de sus derivados sin autorización expresa del autor.

Consulta el archivo `LICENSE` para conocer los términos completos.
