class BankService
{
    public  BankAccount CreateAccount()
    {
        Console.WriteLine("======Create New Account=====");

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Account Number: ");
        int accNo = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Initial Deposite: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        return new BankAccount(accNo, name, amount);
        
    }
}