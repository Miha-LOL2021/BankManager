# BankManager

A small bank app I made in C# with Windows Forms. You can create a regular account or a savings account, log in, deposit and withdraw money. Accounts are saved to `accounts.json` next to the exe, so they're still there after you close the app.

A savings account is just `BankAccount` with an interest rate on top: every deposit gets the interest added to it. There's also an admin login that can see all accounts, work with any of them and delete them.

## How to run

1. Open `BankForm/Project3.csproj` in Visual Studio (it's .NET Framework 4.7.2, so Windows only).
2. Restore NuGet packages (right click the project, Restore NuGet Packages). It needs System.Text.Json.
3. Run it.

Passwords have to be 8 to 16 characters. The admin login is in the code, see below.

## Known issues

- Passwords are stored in plain text in `accounts.json`. I want to switch to salted hashes (PBKDF2).
- The admin login (`Admin` / `admin123`) is hardcoded in `Form1.cs`.
- When the admin logs in, everyone's password is shown in the table.
- Almost all the logic is in `Form1.cs`. It should be split up so the form only handles the UI.
- `deposit()` doesn't check for negative amounts itself. Right now only the number box on the form stops that.
- Owner names don't have to be unique, and login goes by name, so two people with the same name will run into problems.
