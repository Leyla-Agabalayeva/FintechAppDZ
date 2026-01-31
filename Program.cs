using System.Runtime.InteropServices;

namespace FintechApp
{
    internal class Program
    {
        static EKassa kassa;
        static void Main(string[] args)
        {
            while (true)
            {
                ShowMainMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateEKassa();
                        break;

                    case "2":
                        CreateAccount();
                        break;

                    case "3":
                        ShowAllAccounts();
                        break;

                    case "4":
                        ManageAccount();
                        break;

                    case "5":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        } 
            static void ShowMainMenu()
            {
                Console.WriteLine("\n==== E-KASSA MENU ====");
                Console.WriteLine("1. Create E-Kassa");
                Console.WriteLine("2. Create account");
                Console.WriteLine("3. Show all accounts");
                Console.WriteLine("4. Manage account by number");
                Console.WriteLine("5. Exit");
                Console.Write("Choose: ");
            }

            // ===== E-KASSA =====
            static void CreateEKassa()
            {
                Console.Write("Enter owner name: ");
                string name = Console.ReadLine();
                kassa = new EKassa(name);
                Console.WriteLine("E-Kassa created successfully.");
            }

            // ===== ACCOUNT =====
            static void CreateAccount()
            {
                if (!CheckEKassa()) return;

                Console.Write("Currency: ");
                string currency = Console.ReadLine();

                Console.Write("Initial balance: ");
                decimal balance = decimal.Parse(Console.ReadLine());

                Console.Write("Description: ");
                string description = Console.ReadLine();

                var account = new Account(currency, description, balance);
                kassa.AddAccount(account);

                Console.WriteLine($"Account created. Number: {account.AccountNumber}");
            }
            static void ShowAllAccounts()
            {
                if (!CheckEKassa()) return;

                Console.WriteLine("\nAccountNumber Currency Balance    Description     Status");
                foreach (var account in kassa.GetAccounts())
                {
                    Console.WriteLine(account);
                }
            }
            static void ManageAccount()
            {
                if (!CheckEKassa()) return;

                Console.Write("Enter account number: ");
                string number = Console.ReadLine();

                var account = kassa.GetAccountByNumber(number);
                if (account == null)
                {
                    Console.WriteLine("Account not found.");
                    return;
                }

                ShowAccountMenu();
                string action = Console.ReadLine();

                switch (action)
                {
                    case "a":
                        Deposit(account);
                        break;

                    case "b":
                        Withdraw(account);
                        break;

                    case "c":
                        account.ShowHistory();
                        break;

                    case "d":
                        account.ChangeStatus();
                        Console.WriteLine("Account status changed.");
                        break;
                }
            }
            static void ShowAccountMenu()
            {
                Console.WriteLine("\na. Deposit");
                Console.WriteLine("b. Withdraw");
                Console.WriteLine("c. Show history");
                Console.WriteLine("d. Activate / Deactivate");
                Console.WriteLine("e. Back");
                Console.Write("Choose: ");
            }
            static void Deposit(Account account)
            {
                Console.Write("Amount: ");
                decimal amount = decimal.Parse(Console.ReadLine());
                account.Deposit(amount);
                Console.WriteLine("Deposit successful.");
            }

            static void Withdraw(Account account)
            {
                Console.Write("Amount: ");
                decimal amount = decimal.Parse(Console.ReadLine());

                if (!account.Withdraw(amount))
                    Console.WriteLine("Not enough balance or account inactive.");
                else
                    Console.WriteLine("Withdrawal successful.");
            }
            static bool CheckEKassa()
            {
                if (kassa == null)
                {
                    Console.WriteLine("Please create an E-Kassa first.");
                    return false;
                }
                return true;

            }

        
    }
}
    
