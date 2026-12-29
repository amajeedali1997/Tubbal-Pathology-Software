# Tubbal-Pathology-Software

Tubbal is a medical pathology lab program for Windows, written in VB.NET (.NET Framework 4.8).

- **Database:** SQLite, single user. No database server is needed.
- **Reports:** FastReport Open Source.
- **Installer:** Inno Setup 6.

## Versions

- **2.0** (current): SQLite and FastReport, no database server or Crystal Reports needed.
- **1.5** (old, tag `v1.5`): SQL Server and Crystal Reports, Visual Studio 2013. Kept for reference only. Its sample data is not real.

## Build

1. Open `Tubbal/Tubbal.sln` in Visual Studio and build **Release**. NuGet downloads SQLite and FastReport.
2. Open `Tubbal/Installer/Tubbal.iss` in Inno Setup 6 and compile it. The result is `Tubbal/Installer/Output/TubbalSetup.exe`.

The installer includes SQLite, FastReport and the report layouts, and asks for the administrator username and password.

## Data

The database is `%LOCALAPPDATA%\Tubbal\tubbal.db`, separate for each Windows user. To back up, close Tubbal and copy that file. Uninstalling does not delete it.

Administrators can also export, import and schedule a daily backup under Settings. An import first saves the current data in the `Before import` folder beside the database. Backup files are not encrypted.

A new database starts with the test catalogue in `Tubbal/Tubbal/Database/seed.sql` (8 groups, 42 tests). Edit that file to change what new installations start with.

On the Add Patient screen, tick a group to select all its tests, click a group name to list only that group, or use SELECT ALL for every test shown. All screens resize with the window (`Tubbal/Tubbal/mdl_layout.vb`); the print layouts are `Tubbal/Tubbal/Reports/*.frx`.

## Report layouts

`Tubbal/Tubbal/Reports/Bill.frx` and `TestReport.frx` can be edited with FastReport Designer Community Edition.
