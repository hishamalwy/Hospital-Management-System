# Hospital Management System

DEPI final project. An ASP.NET Core MVC web app (.NET 8) for a hospital, using Entity Framework Core with SQL Server and cookie authentication.

## What it has

- Accounts: register, login and an access-denied page.
- Patients: dashboard, profile and profile editing.
- Data model: users, patients, doctors, doctor availability, departments, appointments and medical records (`Models/`).
- Session and auth cookies are HTTP-only and secure.

## Run it

Requires the .NET 8 SDK and a SQL Server database. Set the connection string named `HMS` in `appsettings.json` (or in user secrets), then:

```bash
dotnet run
```

## License

MIT. See [LICENSE](LICENSE).
