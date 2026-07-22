# Excelsior Inventory

Excelsior Inventory is a C# Windows Forms and SQL Server application for managing
inventory, users, roles, and audit history.

## Features

- Add, edit, delete, search, and export inventory records.
- User, administrator, and super-administrator roles.
- PBKDF2-SHA256 password hashing with automatic migration of legacy plaintext
  passwords after a successful login.
- Audit log viewing and export.
- Parameterized SQL statements and validated non-negative quantity and price
  values.
- CSV export with correct escaping for commas, quotes, and line breaks.

## Requirements

- Windows 10 or later
- Visual Studio 2022 with the .NET desktop development workload
- .NET Framework 4.7.2 developer pack
- SQL Server Express or SQL Server

## Setup

1. Clone the repository and open `excelsiorinventory.sln`.
2. In SQL Server Management Studio, run
   `database/ExcelsiorTechDB.sql`.
3. Confirm the `ExcelsiorTechDB` connection string in `App.config`. The supplied
   value targets the local `SQLEXPRESS` instance with Windows authentication.
4. Build the solution in Visual Studio and run it.
5. Register the first account. The first account is atomically assigned the
   `superadmin` role so a new installation can manage users.

Do not commit production credentials. For another SQL Server instance, change
only your local `App.config` or use a deployment-time configuration transform.

## Security notes

Older databases may contain plaintext passwords from previous versions. The
application accepts a correct legacy password once, replaces it with a
PBKDF2-SHA256 hash, and never writes a new plaintext password.

The SQL script is idempotent for a clean installation and creates constraints
that prevent negative stock quantities and prices.

## Build verification

GitHub Actions builds the solution on Windows for every pull request and push
to `main`.

## Author

Orane Gonzales
