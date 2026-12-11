using System;

namespace BankApp
{
    public class BankAccount
    {
        public int Id { get; set; }
        public string Owner { get; set; }
        public decimal Balance { get; set; }

        public BankAccount(int id, string owner, decimal balance)
        {
            Id = id;
            Owner = owner;
            Balance = balance;
        }

        public static bool operator ==(BankAccount a, BankAccount b)
        {
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null)) return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
            return a.Id == b.Id && a.Owner == b.Owner && a.Balance == b.Balance;
        }

        public static bool operator !=(BankAccount a, BankAccount b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is BankAccount other) return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode() ^ Owner.GetHashCode() ^ Balance.GetHashCode();
        }

        public override string ToString()
        {
            return $"Счёт №{Id} | Владелец: {Owner} | Баланс: {Balance}";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            BankAccount acc1 = new BankAccount(1, "Иванов", 1000);
            BankAccount acc2 = new BankAccount(1, "Иванов", 1000);
            BankAccount acc3 = new BankAccount(2, "Петров", 500);

            Console.WriteLine(acc1.ToString());
            Console.WriteLine(acc2.ToString());
            Console.WriteLine(acc3.ToString());
            Console.WriteLine();

            Console.WriteLine($"acc1 == acc2: {acc1 == acc2}");
            Console.WriteLine($"acc1 != acc2: {acc1 != acc2}");
            Console.WriteLine($"acc1 == acc3: {acc1 == acc3}");
            Console.WriteLine($"acc1.Equals(acc2): {acc1.Equals(acc2)}");

            Console.ReadKey();
        }
    }
}
