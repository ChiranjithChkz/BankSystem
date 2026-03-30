class LoginService
{
    private List<BankAccount> accounts;

    public LoginService(List<BankAccount> accList)
    {
        accounts = accList;
    }

    public BankAccount Login()
    {
        Console.Write("Enter Account Number: ");
        int accNo = Convert.ToInt32(Console.ReadLine());

        foreach(var acc in accounts)
        {
            if(acc.AccountNo == accNo)
            {
                Console.WriteLine("Login Successfull!");
                return acc;
            }
        }

        Console.WriteLine("Account not found!!");
        return null;
    }
}