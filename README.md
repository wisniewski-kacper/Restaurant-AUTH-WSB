# Restaurant CRM - Auth Service

Mikroserwis autoryzacji dla systemu Restaurant CRM.

## Funkcjonalności

- Rejestracja użytkowników
- Logowanie z weryfikacją hasła (BCrypt)
- Generowanie tokenów JWT
- Własna baza danych użytkowników

## Technologie

- ASP.NET Core 8.0
- Entity Framework Core 8.0
- MySQL 8.0
- BCrypt.NET

## Uruchomienie

Patrz główny README w katalogu `restaurant-crm-gateway`.

## API Endpoints

| Metoda | Endpoint | Opis |
|--------|----------|------|
| POST | `/api/auth/register` | Rejestracja |
| POST | `/api/auth/login` | Logowanie |
| GET | `/api/auth/validate` | Walidacja tokenu |

## Konta seed

- user / user123 (rola: User)
- cook / cook1234 (rola: Cook)
- admin / admin123 (rola: Admin)
