# KomaPress Server

**E-Ink Paper Manga, Comic & Book Server + Progressive Web App (PWA)** — built on top of Kavita's core media engine with an integrated Carta E-Ink Paper UI, custom KomaPress API endpoints, and installable PC/Desktop PWA support.

## Screenshots (Desktop / Web PWA)

| Login Screen | Home Dashboard |
| :---: | :---: |
| <img src="screenshots/pc_login.jpg" width="420" alt="PC Login" /> | <img src="screenshots/pc_home.jpg" width="420" alt="PC Home" /> |

| All Series Library | Browse People |
| :---: | :---: |
| <img src="screenshots/pc_series.jpg" width="420" alt="PC All Series" /> | <img src="screenshots/pc_people.jpg" width="420" alt="PC Browse People" /> |

| Web Reader |
| :---: |
| <img src="screenshots/pc_reader.jpg" width="600" alt="PC Web Reader" /> |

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
