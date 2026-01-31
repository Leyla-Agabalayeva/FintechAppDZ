using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FintechApp
{
    internal class EKassa
    {
        public string OwnerName { get; }
        private List<Account> accounts = new();

        public EKassa(string ownerName)
        {
            OwnerName = ownerName;
        }
        public void AddAccount(Account account)
        {
            accounts.Add(account);
        }
        public List<Account> GetAccounts()
        {
            return accounts;
        }

        public Account GetAccountByNumber(string number)
        {
            return accounts.Find(a => a.AccountNumber == number);
        }
    }
}
