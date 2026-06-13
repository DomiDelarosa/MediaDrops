# MediaDrops

## Description

MediaDrops is a desktop application developed in C# that provides a GUI to use yt-dlp in a simple and organized way.

This project aims to offer a comfortable experience for downloading multimedia content without needing to use command lines, taking advantage of the capabilities of yt-dlp and ffmpeg.

This project is destined to exclusively personal use and as a practice for developing desktop applications with .NET.

---

## Object

Develop a modern application that allows:

- Download videos through GUI.
- Get information about the content before downloading it.
- Choose download quality and format.
- Download only audio when needed.
- See the downloads progress.
- Manage multiple downloads in organized way.
- Support a clean architecture and easily extensible.

---

## Planned tecnologies

- C#
- .NET
- Winforms
- yt-dlp
- FFmpeg

---

## Beginning reach

The first version should allow:

- Entering a URL.
- Getting content information.
- Showing title and thumbnail.
- Downloading the content.
- Showing the progress.

Additional features will be added progressively.

---

## Aspects to be defined

Before developing is needed to set up:

### Architecture

- [ ] Architecture pattern
- [ ] Project organization
- [ ] Dependency management

### Interface (GUI)

- [ ] Main window design
- [ ] Navigation
- [ ] Visual theme
- [ ] User experience (UX)

### Downloads

- [ ] Default location
- [ ] History management
- [ ] Simultaneous downloads
- [ ] Download cancellation
- [ ] Automatic retries

### Integration

- [ ] `yt-dlp` management
- [ ] `ffmpeg` management
- [ ] Automatic dependency update

### Configuration

- [ ] User preferences
- [ ] Default format
- [ ] Preferred quality
- [ ] Language
- [ ] Configuration persistence

---

## Project status

Planning

Currently this repository serves as starting point to document the scope and direction of the project. This README will evolve as the project progresses.

---

## Third-Party Software

This application uses:

- [yt-dlp](https://github.com/yt-dlp/yt-dlp)
- [FFmpeg](https://ffmpeg.org/)

These components are distributed under their respective licenses.

---

## License

This project is licensed under **PolyForm Noncommercial 1.0.0**.

Use, study and modification of the code are allowed for personal, educational and research purposes.

Commercial use of the software or its derivates is not allowed without the author's express permission.

Check the [`LICENSE`](/docs/.LICENSE) to see the full terms.