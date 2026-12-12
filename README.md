# BankManager

A small bank app I made in C# with Windows Forms. You register, log in, open a regular or a savings account, and deposit or withdraw money. A savings account is just `BankAccount` with an interest rate on top: every deposit gets the interest added to it.

The first person who registers becomes the admin. The admin sees all accounts in the table and can reset someone's password, close their account, delete a user or add another admin. Everyone else only sees their own account.

## Screenshots

Logged in as the admin: the admin tools are on top and the table shows every account in the bank.

![Admin view](docs/admin-view.png)

A normal user only sees their own account, and the admin panel is hidden.

![Customer view](docs/customer-view.png)

If something is wrong, for example the password is too short, the app says what exactly instead of crashing.

![Registration error](docs/register-error.png)

The names in the screenshots are made up.

## How it's built

I rewrote this project once. The first version had almost everything in the form, so now it's split up:

- `Bank` is the only thing the form talks to. It keeps the users and accounts and checks who is logged in and what they're allowed to do.
- `User` holds the name, role and password hash.
- `BankAccount` and `SavingsAccount` only deal with money.
- Errors are my own exceptions (`UsernameTakenException`, `LastAdminException` and so on). They all come from `BankException`, so the form catches them in one place and shows the message.
- `BankForm` reads the fields, calls one `Bank` method per button and redraws the screen.
- `BankStorage` reads and writes the save file. `Bank` turns itself into plain `UserData`/`AccountData` objects for it and is rebuilt from them on start, so `Bank` itself knows nothing about files or JSON.

## How data is saved

Everything is saved to `accounts.json` next to the exe after every successful action. Passwords are not in there, only each user's salt and hash. If the file is broken when the app starts, it shows what's wrong and closes instead of starting with an empty bank, so the file doesn't get overwritten.

## How passwords are stored

The password itself is never kept. Each user gets a random 16-byte salt, and the password is hashed with PBKDF2 (SHA-256, 100,000 iterations). Only the salt and the hash are stored, and changing or resetting a password makes a new salt.

## How to run

1. Open `BankForm/BankManager.csproj` in Visual Studio (it's .NET Framework 4.7.2, so Windows only).
2. Restore NuGet packages if Visual Studio asks.
3. Run it and register. The first user is the admin.

Usernames are 3 to 20 characters: latin letters, digits, `_`, `.` and `-`. Case and spaces around them don't matter, so " Miha " and "miha" are the same user. Passwords need 8 to 32 characters, with at least 3 capital letters, 2 digits and 1 special symbol. One deposit can be up to $20,000, and amounts are in whole cents.

## Known issues

- Each user can have only one account.
- Interest is added on every deposit, not over time like in a real bank.
