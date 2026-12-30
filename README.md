<div align="center">

# Tubbal 2.1

**Free, open-source pathology lab software for Windows**

Register patients, enter test results, and print bills and test reports.

[**⬇️ Download Tubbal**](https://github.com/amajeedali1997/Tubbal-Pathology-Software/releases/latest) &nbsp;·&nbsp; [**▶️ Watch the guide**](https://www.youtube.com/watch?v=QWGdiXAT0do) &nbsp;·&nbsp; [**❤️ Support the project**](https://rzp.io/rzp/tubbal-support)

![Tubbal main window](docs/images/dashboard.jpg)

</div>

## Video guide

This 7-minute video shows how to install Tubbal and use every screen. Click the picture to watch it on YouTube.

[![Watch the Tubbal 2.0 video guide](docs/images/video.jpg)](https://www.youtube.com/watch?v=QWGdiXAT0do)

## What you can do

- Add patients, doctors and tests
- Select tests one by one, by group, or by searching
- Print bills and test reports, or save them as PDF
- See all reports and work out doctor commission
- Give staff their own login
- Back up your data by hand or once a day automatically

## Install

You need Windows 10 or 11. The database and report printing are included.

1. Download **TubbalSetup.exe** from the [latest release](https://github.com/amajeedali1997/Tubbal-Pathology-Software/releases/latest) and run it.
2. Windows may show "Windows protected your PC", because the installer is not digitally signed. If you downloaded it from this page, choose **More info**, then **Run anyway**.
3. Click **Next**, then **Install**.
4. Create your administrator account. Remember the date of birth you enter, because you need it to reset a forgotten password.
5. Click **Finish**, and log in with the user type **ADMINISTRATOR**.

<img src="docs/images/create-admin.png" alt="Create the administrator account" width="380">

> **Already used Tubbal on this PC?** Your data is kept, so setup skips step 4. Log in with your existing account, or click **Forgot Password?** on the login screen.

## Set up your lab

Do this once, before your first patient.

1. **Add Company:** enter your lab name, address, phone number and logo. They appear on every bill and report.
2. **Add Doctor:** add the doctors who refer patients to you, with their commission percentage if you pay one.
3. **Add Test:** Tubbal comes with 42 tests in 8 groups. **Check the prices and normal ranges, and change them to match your lab.**
4. **Add User:** create a login for each staff member. A lab technician can add patients and enter results, but cannot open the reports or settings.

## Daily use

### 1. Add the patient and print the bill

Click **Add Patient**, enter the details, and choose the tests. Tick a group to select all its tests, or click a group name to see only its tests. Click **Save** to get the OPD number and print the bill.

![Add Patient screen](docs/images/add-patient.png)

### 2. Enter the results

Click **Pending Report**, then **Take Test** beside the patient. Type the results, enter the amount received, tick **PAID**, and click **Save**. A test report can be printed only after the bill is marked as paid.

![Entering test results](docs/images/results.png)

### 3. Print the test report

Print the report, or save it as a PDF. To print it again later, open **Result**, click **Re Print**, and enter the OPD number.

| Bill | Test report |
|:---:|:---:|
| ![Sample bill](docs/images/bill.png) | ![Sample test report](docs/images/test-report.png) |

*The lab, doctor and patient in these pictures are not real.*

## Back up your data

Open **Settings** to export or import a backup, or to turn on the daily backup.

![Settings screen](docs/images/settings.png)

- Keep a copy on another drive or a USB stick.
- Backup files contain patient details and are not encrypted, so store them safely.
- Importing replaces the current data. Tubbal saves a copy of it first.

Your data is stored in `%LOCALAPPDATA%\Tubbal\tubbal.db`. Each Windows user has their own data, and it cannot be shared over a network. Uninstalling Tubbal does not delete it.

## Internet and privacy

Tubbal works without the internet. The first time an administrator logs in, it asks whether it may contact sirpisoftwares.com. Nothing is sent before you choose **Allow**, unless you click a button that needs the internet, such as **Check for Updates**. You can change your choice at any time under **Settings**.

| If you allow it or click it | What is sent |
|---|---|
| Count this computer, once a day | A random ID, the Tubbal version, the Windows version and the country set in Windows |
| Show notices, such as a new version | Nothing about you. Tubbal only asks for the list of notices |
| Click **Check for Updates** under **Settings** | Nothing about you. Tubbal asks for the same list and compares the version numbers |
| Register your lab (a separate, optional form) | Only what you type in: lab name, contact person, phone, email and city |

- **Patient details, results and bills are never sent.**
- The website stores the time of each count, but not your IP address. As with any website, the web server itself may keep normal access logs.
- To delete your lab's details, click **Remove Lab Details** under **Settings**, or send us an email.

## Help and support

- **Email:** [amajeedali1997@gmail.com](mailto:amajeedali1997@gmail.com)
- **Website:** [www.sirpisoftwares.com](https://www.sirpisoftwares.com)
- **Support the project:** [rzp.io/rzp/tubbal-support](https://rzp.io/rzp/tubbal-support)

---

## For developers

Tubbal is written in VB.NET (.NET Framework 4.8) and uses SQLite, FastReport Open Source and Inno Setup 6.

**Build the app:** open `Tubbal/Tubbal.sln` in Visual Studio and build **Release**. NuGet downloads SQLite and FastReport.

**Build the installer:** after building the app, compile `Tubbal/Installer/Tubbal.iss` in Inno Setup 6. The result is `Tubbal/Installer/Output/TubbalSetup.exe`.

| To change | Edit |
|---|---|
| Starting tests and groups | `Tubbal/Tubbal/Database/seed.sql` |
| Bill and report layouts | `Tubbal/Tubbal/Reports/*.frx`, with FastReport Designer Community Edition |
| How screens resize | `Tubbal/Tubbal/mdl_layout.vb` |
| Everything that uses the internet | `Tubbal/Tubbal/mdl_connect.vb` |

**Versions:** 2.1 is the current version. Version 1.5 used SQL Server and Crystal Reports, and is kept under the tag `v1.5` for reference only. Version 2 does not import data from 1.5.

## License

Tubbal is released under the [MIT License](LICENSE). The libraries it uses are listed in [THIRD-PARTY-NOTICES.txt](Tubbal/Installer/THIRD-PARTY-NOTICES.txt).
