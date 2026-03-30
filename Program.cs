using System;

class BankAccount
{
    public int AccountNo {get; private set;}
    private string Name;
    private double Balance;

    public BankAccount(int accNo, string name, double balance) //method
    {
        AccountNo = accNo;
        Name = name;
        Balance = balance;
    }

    public void Deposite(double amount)
    {
        Balance += amount;
        Console.WriteLine("Deposite Successfully!!!!!!!!!!!!!");
        
    }
    public void Deposite(int amount)
    {
        Balance += amount;
        Console.WriteLine("Deposite Successfully!!!!!!!!!!!!!");
        
    }

    public void Withdraw(double amount)
    {
        if(amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine("Withdraw Successfully!!!!!!!!!");
            
        }
        else
        {
            Console.WriteLine("Insuficient balance!!!!!!!!!!");
            
        }
    }
    public void ShowBalance()
    {
        Console.WriteLine($"Current Balance: {Balance}");
        
    }
}


