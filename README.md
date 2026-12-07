# KomaPress Server

**E-Ink Paper Manga, Comic & Book Server + Progressive Web App (PWA)** — built on top of Kavita's core media engine with an integrated Carta E-Ink Paper UI, custom KomaPress API endpoints, and installable PC/Desktop PWA support.

## Screenshots (Web PWA)

| Home Dashboard | Series Detail |
| :---: | :---: |
| ![Home](screenshots/web_home.png) | ![Series](screenshots/web_series.png) |

| Login Screen | Theme Settings |
| :---: | :---: |
| ![Login](screenshots/web_login.png) | ![Settings](screenshots/web_settings.png) |

## Features
- **Built-in E-Ink Paper UI** — Default Carta off-white (`#F9F8F5`) stylesheet served natively with zero external CSS injection required.
- **Installable Progressive Web App (PWA)** — Includes `site.webmanifest` and `sw.js` Service Worker for desktop/PC installation.
- **Multi-Account & OPDS Support** — Full multi-user library isolation, reading progress sync, collections, and reading lists.
- **KomaPress API** — `/api/komapress/health` and `/api/komapress/info` alongside full mobile sync compatibility.

## Docker Build & Run
```bash
docker build -f Dockerfile.komapress -t komapress-server:latest .
docker run -d --name komapress -p 5000:5000 \
  -v /path/to/books:/books \
  -v /path/to/manga:/manga \
  -v /path/to/config:/kavita/config \
  komapress-server:latest
```
