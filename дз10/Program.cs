using System;
using System.Collections;

namespace BankApp
{
    public class BankAccount
    {
        private static int _nextId = 1;

        public int Number { get; }
        public decimal Balance { get; private set; }

        internal BankAccount()
        {
            Number = _nextId++;
            Balance = 0;
        }

        internal BankAccount(decimal initialBalance)
        {
            Number = _nextId++;
            Balance = initialBalance;
        }

        internal BankAccount(int customNumber, decimal initialBalance)
        {
            Number = customNumber;
            Balance = initialBalance;
            if (customNumber >= _nextId) _nextId = customNumber + 1;
        }

        public override string ToString()
        {
            return $"Счёт №{Number}, Баланс: {Balance}";
        }
    }

    public class AccountFactory
    {
        private Hashtable _accounts = new Hashtable();

        public int CreateAccount()
        {
            var account = new BankAccount();
            _accounts.Add(account.Number, account);
            return account.Number;
        }

        public int CreateAccount(decimal initialBalance)
        {
            var account = new BankAccount(initialBalance);
            _accounts.Add(account.Number, account);
            return account.Number;
        }

        public int CreateAccount(int customNumber, decimal initialBalance)
        {
            var account = new BankAccount(customNumber, initialBalance);
            _accounts.Add(account.Number, account);
            return account.Number;
        }

        public bool CloseAccount(int accountNumber)
        {
            if (_accounts.ContainsKey(accountNumber))
            {
                _accounts.Remove(accountNumber);
                return true;
            }
            return false;
        }

        public void ShowAllAccounts()
        {
            Console.WriteLine($"\nВсего счетов в фабрике: {_accounts.Count}");
            foreach (DictionaryEntry entry in _accounts)
            {
                Console.WriteLine($"  {entry.Value}");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            var factory = new AccountFactory();

            int id1 = factory.CreateAccount();
            int id2 = factory.CreateAccount(1000m);
            int id3 = factory.CreateAccount(500, 250.50m);

            Console.WriteLine($"Созданы счета с номерами: {id1}, {id2}, {id3}");
            factory.ShowAllAccounts();

            Console.WriteLine($"\nЗакрываем счёт №{id2}...");
            factory.CloseAccount(id2);

            factory.ShowAllAccounts();
        }
    }
}