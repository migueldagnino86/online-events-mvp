# WebApp (Next.js Frontend)

Next.js frontend consuming EventService API.

---

# Tech Stack

- Next.js (App Router)
- TypeScript
- Tailwind CSS

---

# Features

- List paginated events
- Create event
- View event details

---

# Environment Variable

Create `.env.local`: NEXT_PUBLIC_API_BASE_URL=http://localhost:8080

---

# Run

npm install
npm run dev


Frontend runs at: http://localhost:3000

---

# API Integration

All calls are performed via: lib/api.ts

---

# Architecture

- components/
- lib/
- types/
- app/ (App Router pages)