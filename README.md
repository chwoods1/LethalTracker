# LethalTracker

A full stack web application that tracks and displays player statistics and match history for the game Lethal Company.

Built as part of Michigan Tech's Team Software program.

![Screenshot](images/screenshot.png)

---

## Tech Stack
- **Backend:** Python, Django
- **Frontend:** HTML, CSS
- **Database:** PostgreSQL
- **Game Mod:** C#, Steam API
- **Deployment:** Docker

---

## Features
- Real-time player statistics tracking via custom Lethal Company game mod
- Match history display and player dashboard
- Steam API integration for player authentication
- Responsive frontend interface

---

## Setup

### Prerequisites
- Docker and Docker Compose installed
- A Steam API key (get one at https://steamcommunity.com/dev/apikey)
- PostgreSQL database

### Installation

1. Clone the repository
   ```bash
   git clone https://github.com/chwoods1/lethaltracker.git
   cd lethaltracker
   ```

2. Copy `.env.example` to `.env` and fill in your values
   ```bash
   cp .env.example .env
   ```

3. Copy `docker-compose.example.yml` to `docker-compose.yml`
   ```bash
   cp docker-compose.example.yml docker-compose.yml
   ```

4. Build and run with Docker
   ```bash
   docker compose up --build
   ```

5. Run database migrations
   ```bash
   docker exec chase-lethaltracker-1 python manage.py migrate
   ```

6. Visit `http://localhost:2000`

## Design Diagrams

See the [design documentation](docs/diagrams.md) for architecture diagrams and design decisions made during development.

---

## Contributors

Built with a team during Michigan Tech's Team Software program.

- Chase Woods — [GitHub](https://github.com/chwoods1)
- Robert Phillips — [GitHub](https://github.com/rophillimtu)
- Collin McFarland — [GitHub](https://github.com/collinmcf)
- Ian Withington — [GitHub](https://github.com/Ian8tor5)
- Mahdi Naseri
