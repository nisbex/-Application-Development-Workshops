namespace OOPPrinciples
{
    public class BankAccount
    {
        // TODO 1: private string accountNumber; private double balance;
        private string accountNumber = "";
        private double balance = 0.0;

        // TODO 2: constructor taking accountNumber and opening balance (validate balance)
        public BankAccount (string accountNumber, double openingBalance)
        {
            this.accountNumber = accountNumber;
            if (openingBalance < 0)
            {
                throw new ArgumentException("Opening balance cannot be negative.");
            }
            Balance = openingBalance;
        }

        // TODO 3: public string AccountNumber { get; }
        public string AccountNumber
        {
            get { return accountNumber; }
        }
        // TODO 4: public double Balance { get; private set; } with validation in set
        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value < 0)
                {
                    Console.WriteLine ("Rejected: Balance cannot be negative.");
                    return;
                }
                balance = value;
            }
        }
        // TODO 5: Deposit(double amount) and Withdraw(double amount) with checks
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit Rejected: Deposit amount must be positive.");
                return;
            }
            Balance += amount;
            Console.WriteLine($"Deposited: {amount:C}. New Balance: {Balance:C}");
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal Rejected: Withdrawal amount must be positive.");
                return;
            }
            if (amount > Balance)
            {
                Console.WriteLine("Withdrawal Rejected: Insufficient funds.");
                return;
            }
            Balance -= amount;
            Console.WriteLine($"Withdrew: {amount:C}. New Balance: {Balance:C}");
        }
    }
}
