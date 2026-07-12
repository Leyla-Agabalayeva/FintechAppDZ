# FintechAppDZ

A simple **.NET 8 console application** simulating a basic e-wallet / e-kassa ("electronic cash register") system: creating a cash desk owned by a user, opening multiple accounts under it, and performing deposits, withdrawals, and status changes — all in-memory, no database.

## Tech Stack

- **.NET 8 / C# console app**
- **Docker** — a `Dockerfile` is included for containerized builds/runs

## Domain Model

- **EKassa** — represents an owner's "cash desk", holding a collection of `Account`s
- **Account** — a financial account with a randomly generated `AccountNumber`, `Currency`, `Balance`, `Description`, and `Status` (`Active`/`Deactive`); keeps its own transaction history
- **Transaction** — a record of a single account operation (`Date`, `Type`, `Amount`), automatically logged on deposits, withdrawals, and account creation
- **AccountStatus** — enum: `Active`, `Deactive`

All data lives in memory for the duration of the program run — there is no persistence layer.

## Features (Console Menu)

**Main menu:**
1. Create E-Kassa (set the owner's name)
2. Create account (currency, initial balance, description)
3. Show all accounts
4. Manage account by number
5. Exit

**Account management submenu** (after selecting an account by number):
- `a` — Deposit funds
- `b` — Withdraw funds (fails if insufficient balance or account is deactivated)
- `c` — Show transaction history
- `d` — Activate / deactivate the account
- `e` — Back

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Getting Started

1. **Clone the repository:**

   ```bash
   git clone https://github.com/Leyla-Agabalayeva/FintechAppDZ.git
   cd FintechAppDZ
   ```

2. **Run the app:**

   ```bash
   dotnet run
   ```

3. **(Optional) Run with Docker:**

   ```bash
   docker build -t fintechappdz .
   docker run -it fintechappdz
   ```

4. Follow the on-screen menu: create an E-Kassa first, then create accounts and manage them (deposit, withdraw, view history, toggle status).

## Project Structure

```
FintechAppDZ/
├── Program.cs           # Console menu and app entry point
├── EKassa (Ecassa.cs)    # Owner's cash desk, holds a list of accounts
├── Account.cs            # Account model with deposit/withdraw/history logic
├── AccountStatus.cs      # Active/Deactive enum
├── Transaction.cs        # Transaction record model
├── Dockerfile
└── FintechApp.sln        # Solution file
```

## Notes

- Data is not persisted — all accounts and transactions are lost when the app exits.
- Deposits/withdrawals are blocked while an account's status is `Deactive`.

## Author

[Leyla Agabalayeva](https://github.com/Leyla-Agabalayeva)
