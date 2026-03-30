class Program
{
    public static void Main()
    {
        List<BankAccount> accounts = new List<BankAccount>();

         BankService bankService = new BankService();

         LoginService loginService = new LoginService(accounts);

        while (true)
        {
            Console.WriteLine("=====Main Menu====");
            Console.WriteLine("1. Login");
            Console.WriteLine("1. Create Account");
            Console.WriteLine("1. Exit");


            int choice = Convert.ToInt32(Console.ReadLine());

            UserMenu menu = new UserMenu();

            BankAccount user = loginService.Login();

            if(user != null)
            {
                menu.Show(user);
            }

            else if(choice == 2)
            {
                BankAccount newUser = bankService.CreateAccount();
                accounts.Add(newUser);
            }
            else if(choice == 3)
            {
                return;
            }
            else
            {
                Console.WriteLine("Hello chiranjith");
                
            }
            
            
        }
    }
}