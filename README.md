# Portfolyo – CV Site

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white) ![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4) ![SQLite](https://img.shields.io/badge/SQLite-003B57?logo=sqlite&logoColor=white) ![Bootstrap 5](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)

A simple personal CV website with an admin panel, built with ASP.NET Core MVC (.NET 10) and SQLite.

Visitors see a one-page CV: About, Experience, Education, Skills, Hobbies and Conferences.
The owner edits every section from a password-protected admin panel, including the profile photo.

The section layout follows a classic "CV site" course project; the code itself is written from scratch for current ASP.NET Core.

> **Türkçe özet:** ASP.NET Core 10 ve SQLite ile yapılmış sade bir kişisel CV sitesi. Ziyaretçi tarafında Hakkımda, Deneyimler, Eğitim, Yetenekler, Hobiler ve Konferanslar bölümleri var; hepsi şifreli admin panelinden yönetiliyor. Kurulum ve yönetici hesabı adımları aşağıda.

## Screenshots

| CV page | On a phone |
|---|---|
| ![CV page](docs/screenshots/home.png) | ![Mobile view](docs/screenshots/mobile.png) |

| Skills section | Admin dashboard |
|---|---|
| ![Skills section](docs/screenshots/skills.png) | ![Admin dashboard](docs/screenshots/admin-dashboard.png) |

| Admin: editing a section |
|---|
| ![Admin list page](docs/screenshots/admin-list.png) |

The screenshots show the placeholder content that the database is filled with on first run.

## Features

- One-page, responsive CV layout (side menu on desktop, collapsible menu on phones)
- Admin panel: add, edit, delete and order records in each section; edit profile and upload a photo
- The database is created on first run and filled with placeholder content to replace

### Security

- Cookie authentication; the admin password is stored only as a hash (PBKDF2, ASP.NET Core `PasswordHasher`)
- Anti-forgery tokens checked on every form post
- Login limited to 5 attempts per minute per address
- Photo upload: JPG, PNG or WEBP only, max 2 MB, file signature checked, random file names
- No credentials in the repository: they live in `appsettings.Local.json`, which is git-ignored

## Tech stack

ASP.NET Core MVC 10 · Entity Framework Core 10 · SQLite · Bootstrap 5

## Project structure

```
src/Portfolyo.Web/
├── Areas/Admin/          Admin panel: login, dashboard, profile, CV sections
│   ├── Controllers/      CrudController<T> handles list/add/edit/delete for every section
│   └── Views/Shared/     One shared list page and one shared form for all sections
├── Controllers/          Public CV page
├── Data/                 AppDbContext and placeholder seed data
├── Models/               Entities: Profile, Experience, Education, Skill, Hobby, Conference
├── Services/             Photo upload checks
├── Views/                Public page and layout
└── wwwroot/css/site.css  All styles
```

## Running locally

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
dotnet run --project src/Portfolyo.Web --launch-profile http
```

Open http://localhost:5183. The database (`App_Data/portfolyo.db`) is created automatically.

## Admin account

Quickest way: run `dotnet run --project src/Portfolyo.Web --no-launch-profile -- --set-admin`. It asks for a user name and password (typed hidden) and writes the git-ignored `appsettings.Local.json` for you. The manual steps below do the same.

1. Create a password hash:

   ```
   dotnet run --project src/Portfolyo.Web --no-launch-profile -- --hash-password "your-strong-password"
   ```

2. Create `src/Portfolyo.Web/appsettings.Local.json` (git-ignored) with the printed hash:

   ```json
   {
     "Admin": {
       "Username": "your-user-name",
       "PasswordHash": "AQAAAA..."
     }
   }
   ```

   On a server, use the environment variables `Admin__Username` and `Admin__PasswordHash` instead.

3. Open http://localhost:5183/Admin and sign in. Login is refused while no admin account is set.

## License

No license has been chosen yet.
