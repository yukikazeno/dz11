namespace BankLibrary
{
    public class AccountFabric
    {
        private readonly Dictionary<ulong, BankAccount> _accounts = new Dictionary<ulong, BankAccount>();

        public BankAccount CreateBankAccount(AccountType accType, decimal balance, string accountOwner)
        {
            BankAccount account = new BankAccount(accType, balance, accountOwner);
            _accounts.Add(account.AccNumber, account);
            return account;
        }
        public BankAccount CreateBankAccount(AccountType accType, string accountOwner)
        {
            BankAccount account = new BankAccount(accType, accountOwner);
            _accounts.Add(account.AccNumber, account);
            return account;
        }
        
        public BankAccount CreateBankAccount(decimal balance, string accountOwner)
        {
            BankAccount account = new BankAccount(balance, accountOwner);
            _accounts.Add(account.AccNumber, account);
            return account;
        }

        public BankAccount CreateBankAccount(string accountOwner)
        {
            BankAccount account = new BankAccount(accountOwner);
            _accounts.Add(account.AccNumber, account);
            return account;
        }

        public void DeleteBankAccount(ulong accNumber)
        {
            if (_accounts.ContainsKey(accNumber))
            {
                _accounts.Remove(accNumber);
            }
            else
            {
                throw new ArgumentException($"Такого аккаунта не существует.");
            }
        }

        public void GetAccountsInfo()
        {
            foreach(var account in _accounts)
            {
                _accounts[account.Key].DisplayInfo();
                Console.WriteLine();
            }
        }

        public BankAccount GetBankAccount(ulong accNumber)
        {
            if (_accounts.ContainsKey(accNumber))
            {
                return _accounts[accNumber];
            }
            else
            {
                throw new ArgumentException($"Такого аккаунта не существует.");
            }
        }
    }
}
