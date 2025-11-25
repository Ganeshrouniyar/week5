namespace Week5
{
    public class BankAccount
    {
        // ---------- Private Fields ----------
        private string accountNumber;
        private double balance;

        // ---------- Public Properties ----------

        // Account number is read-only (only get)
        public string AccountNumber
        {
            get { return accountNumber; }
        }

        // Balance cannot be set directly, no negative or zero allowed
        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value <= 0)
                {
                    balance = 0;
                }
                else
                {
                    balance = value;
                }
            }
        }

        // ---------- Constructor ----------
        public BankAccount(string accNo, double initialBalance)
        {
            accountNumber = accNo;

            // Use property so validation works
            Balance = initialBalance;
        }

        // ---------- Deposit Method ----------
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be greater than 0.");
                return;
            }

            Balance += amount;
            Console.WriteLine($"Successfully deposited {amount}. New Balance: {Balance}");
        }

        // ---------- Withdraw Method ----------
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be greater than 0.");
                return;
            }

            if (amount > Balance)
            {
                Console.WriteLine("Insufficient balance.");
                return;
            }

            Balance -= amount;
            Console.WriteLine($"Successfully withdrew {amount}. Remaining Balance: {Balance}");
        }
    }
}
