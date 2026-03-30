class UserMenu
{
    public void Show(BankAccount user)
    {
        while (true)
        {
            Console.WriteLine("\n=== User Menu ===");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. Logout");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter amount: ");
                    double d = Convert.ToDouble(Console.ReadLine());
                    user.Deposite(d);
                    Console.WriteLine("Deposit Successful!");
                    break;

                case 2:
                    Console.Write("Enter amount: ");
                    double w = Convert.ToDouble(Console.ReadLine());
                    user.Withdraw(w);
                    break;

                case 3:
                    user.ShowBalance();
                    break;

                case 4:
                    Console.WriteLine("Logging out...");
                    return;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }
}