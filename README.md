# 💰 MoneyManager — Multi-Currency Digital Wallet

A full-stack personal finance platform to track expenses, income and investments across multiple currencies.

## Tech Stack

| Layer | Technology |
|-------|------------|
| Frontend | Next.js 14 (App Router, SSR, TypeScript) |
| Backend | .NET 8 Web API (Modular Monolith) |
| Database | PostgreSQL via Supabase (Free Tier) |
| Auth | ASP.NET Identity + JWT + Google OAuth |
| Bot Protection | Cloudflare Turnstile |
| CI/CD | GitHub Actions |
| Hosting | Railway / Render |
| Currency Rates | Frankfurter API (free, no key needed) |
| i18n | EN, PT, ES, DE, FR |

## Features

- 🌍 Multi-currency support (USD, EUR, GBP, JPY, CHF, CAD, AUD, CNY, BRL, INR)
- 📊 Monthly cycle management with smart rollover
- 💳 Installment tracking with automatic migration
- ⏰ Automatic payment processing at 17:00 UTC daily
- 🔄 Real-time currency conversion
- 📱 Responsive mobile-first design
- 🌐 5 languages support

## Getting Started

### Prerequisites
- .NET 8 SDK
- Node.js 20+
- PostgreSQL (or Supabase account)

### Backend

```bash
cd backend/DigitalWallet.API
cp appsettings.Development.json.example appsettings.Development.json
# Edit connection string and secrets
dotnet ef migrations add InitialCreate --project ../DigitalWallet.Infrastructure
dotnet ef database update --project ../DigitalWallet.Infrastructure
dotnet run
```

### Frontend

```bash
cd frontend
cp .env.local.example .env.local
# Edit API URL and keys
npm install
npm run dev
```

## Environment Variables

### Backend (`appsettings.json`)
```json
{
  "ConnectionStrings": { "DefaultConnection": "Host=...;Database=moneymanager;Username=...;Password=..." },
  "Jwt": { "Key": "your-256-bit-secret", "Issuer": "MoneyManager", "Audience": "MoneyManager" },
  "Google": { "ClientId": "..." },
  "Turnstile": { "SecretKey": "..." }
}
```

### Frontend (`.env.local`)
```
NEXT_PUBLIC_API_URL=http://localhost:5000
NEXT_PUBLIC_TURNSTILE_SITE_KEY=your_site_key
NEXT_PUBLIC_GOOGLE_CLIENT_ID=your_google_client_id
```

## Project Structure

```
MoneyManager/
├── backend/
│   ├── DigitalWallet.Domain/          # Entities, Enums, Interfaces
│   ├── DigitalWallet.Application/     # DTOs, Service Interfaces
│   ├── DigitalWallet.Infrastructure/  # EF Core, Services, DbContext
│   └── DigitalWallet.API/             # Controllers, Middleware, Program.cs
├── frontend/
│   └── src/
│       ├── app/                       # Next.js App Router pages
│       ├── components/                # Reusable UI components
│       ├── lib/                       # API client, utilities
│       ├── types/                     # TypeScript types
│       └── i18n/                      # Translation messages
└── .github/workflows/                 # CI/CD pipelines
```

## License
MIT
