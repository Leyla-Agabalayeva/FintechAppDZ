using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FintechApp
{
    internal class Account
    {
        public string AccountNumber { get; set; }
        public string Currency { get; set; }
        public decimal Balance { get; set; }
        public string Description { get; set; }
        public AccountStatus Status { get; set; }
        private List<Transaction> transactions = new List<Transaction>();
        public Account( string currency, string description,decimal balance)
        {
            AccountNumber = new Random().Next(10000000, 99999999).ToString();
            Currency = currency;
            Description = description;
            Balance = balance;
            Status = AccountStatus.Active;

            transactions.Add(new Transaction("Initial balance", balance));
        }
        public void Deposit(decimal amount)
        {
            if(Status == AccountStatus.Deactive) return;
            Balance += amount;
            transactions.Add(new Transaction("Deposit", amount));
        }
        public bool Withdraw(decimal amount)
        {
            if (Status == AccountStatus.Deactive || amount > Balance)
                return false;
            Balance -= amount;
            transactions.Add(new Transaction("Withdraw", amount));
            return true;
        }
        public void ChangeStatus()
        {
            if (Status == AccountStatus.Active)
            {
                Status = AccountStatus.Deactive;
            }
            else
            {
                Status = AccountStatus.Active;
            }
        }

        public void ShowHistory()
        {
            foreach (var t in transactions)
                Console.WriteLine(t);
        }
        public override string ToString()
        {
            return $"{AccountNumber} | {Currency} | {Balance} | {Description} | {Status}";
        }

    }
}
