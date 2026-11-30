# Pierre's Treats

A small bakery catalogue built with ASP.NET Core MVC, C#, Entity Framework Core, Identity, SQLite, Bootstrap 5.3, and Bootstrap Icons. Visitors can browse treats and flavors. Signed-in users can create, edit, and remove them. A treat is linked to a flavor when created; editing a treat can add another flavor without removing its existing ones. Treats also support an optional image URL and ingredients list.

## Run locally

Install the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0), then run this command from the repository root in PowerShell:

```powershell
.\run-local.ps1
```

The script restores the local `dotnet-ef` tool, applies the SQLite migration, and starts the site with hot reload at http://localhost:5090. In VS Code, use **Terminal → Run Task → Run Pierre's Treats locally** for the same flow. The local `Pierres/pierres.db` SQLite database stores account data, treats, carts, and orders across sign-outs and app restarts. It is ignored by Git. Visitors can browse saved treats without signing in; an account is required to change them. Bootstrap and Bootstrap Icons are stored under `Pierres/wwwroot/lib`, so the styling also works offline.

## GitHub Pages catalogue

The `/docs` folder contains a public, static snapshot of the local catalogue for GitHub Pages. It shows treats, ingredients, flavors, images, and prices. Account, cart, and order features require the ASP.NET Core app and are not available on GitHub Pages. After changing the local catalogue, refresh the snapshot and commit `/docs`:

```powershell
python scripts/export_pages.py
```

Publish from the `master` branch and `/docs` folder in the repository's Pages settings.
## Demo checkout

Treat prices are entered in USD in the create and edit forms. Existing treats start without a price and must be priced before they can be added to a cart. Cart contents are saved in SQLite per account. The cart page shows quantities and totals. **Place order** saves a snapshot in order history and clears the cart. No payment is collected.

## Tests

```powershell
dotnet test Pierres.Tests/Pierres.Tests.csproj
```

Six integration tests cover public browsing, sign-in protection, password strength, antiforgery validation, creating a treat, and account-isolated cart and order placement. Each test uses a separate temporary SQLite database.

## Refactor notes

This branch moves the original .NET Core 2.2 and MySQL project to .NET 10 and SQLite. It replaces the original MySQL connection string in the current configuration, adds a new migration, requires a stronger password, locks out repeated failed sign-ins, and protects changing actions with sign-in and antiforgery checks.

The old configuration had a password committed in Git history. If that password was used for a real database, rotate it; changing the current file does not erase previous commits. Public registration is still available, so any registered user can change the shared catalogue. Restricting edits to an administrator role is a next step before public deployment.

Original project by Mai C. (2020).
