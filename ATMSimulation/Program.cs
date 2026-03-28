using System.Runtime.InteropServices;

public class Account
{
    public string Name { get; set; }
    public decimal Balance { get; set; }
    public int PIN { get; set; }



    public  List<string> History = new List<string>();
}
class program
{
    public static List<Account> Accounts = new List<Account>();
    public static Account CurretEccount;
    
   
    static void ShowBallance()
    {
        Console.WriteLine($"Your Ballance: {CurretEccount.Balance} GEL");
    }
    static void Deposit()
    {
        Console.Write("enter deposit amount:");
        decimal deposit;
        while (!decimal.TryParse(Console.ReadLine(), out deposit))
        {
            Console.WriteLine("Enter correct amount!");
        }
       CurretEccount.Balance += deposit;
        AddHistory($"Deposited: +{deposit} GEL");
        Console.WriteLine($"Succesfull operation!");
    }
    static void Withdraw()
    {
        Console.WriteLine("Enter amount to withdraw:");
        decimal withdrawAmount;
        while (!decimal.TryParse(Console.ReadLine(),out withdrawAmount))
        {
            Console.WriteLine("Enter correct amount!");
        }
        if (CurretEccount.Balance>=withdrawAmount)
        {
            CurretEccount.Balance -= withdrawAmount;
            AddHistory($"Withdrew: -{withdrawAmount} GEL");
            Console.WriteLine("Succesfull transaction!");
        }
        else
        {
            Console.WriteLine("Not enought ballance!");
        }
    }
    static void ChangePIN()
    {
        Console.Write("Enter new PIN:");
        int pin;
        while (!int.TryParse(Console.ReadLine(),out pin) || pin <1000 || pin >9999 )
        {
            Console.WriteLine("PIN must be 4 digits!");
        }
        
              CurretEccount.PIN = pin;
              Console.WriteLine("PIN changed succesfully");
        
    }
    static void AddHistory(string message)
    {
        string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}";
        CurretEccount.History.Add(entry);
    }
    static void ShowHistory()
    {
        Console.WriteLine("Transaction history:");
        if (CurretEccount.History.Count==0)
        {
            Console.WriteLine("No transactions yet!");
        }
        else
        {
            foreach (var item in CurretEccount.History)
            {
                Console.WriteLine(item);
            }
        }
    }
    static void Register()
    {
        Account NewUser = new Account();
        Console.Write("Enter name: ");
        NewUser.Name = Console.ReadLine();
        Console.Write("Enter balance:");
        decimal balance;
        while (!decimal.TryParse(Console.ReadLine(), out balance)) 
        {
            Console.WriteLine("Incorect balance!!!");
        }
        NewUser.Balance= balance;
        Console.Write("Enter PIN (4 digits): ");
        int pin;
        while (!int.TryParse(Console.ReadLine(), out pin) || pin < 1000 || pin > 9999)
        {
            Console.WriteLine("Enter PIN with correct format!");
        }
        NewUser.PIN = pin;
        Accounts.Add(NewUser);
        Console.WriteLine("New account created!");
    }
    static void ShowAllusers()
    {
        foreach (var item in Accounts)
        {
            Console.WriteLine($"{item.Name} - Balance {item.Balance} GEL. PIN: {item.PIN}");
        }
    }
    static void TransferMoney()
    {

        Account RecipientAccount = null;
        while (RecipientAccount==null)
        {
         Console.Write("Enter recipient's account name: ");
            string Name = Console.ReadLine();
            RecipientAccount=Accounts.FirstOrDefault(N=>N.Name.Equals(Name,StringComparison.OrdinalIgnoreCase));
            if (RecipientAccount==null)
            {
                Console.WriteLine("Enter correct name!");
            }
        }
        Console.WriteLine("Enter amount: ");
        decimal Amount;
        while (!decimal.TryParse(Console.ReadLine(), out Amount) || Amount<0)
        {
            Console.WriteLine("Incorrect amount!");
        }
        if (CurretEccount.Balance>=Amount) 
        {
            CurretEccount.Balance -= Amount;
            RecipientAccount.Balance += Amount;
            Console.WriteLine("Succesfull transfer!");
        }
        else
        {
            Console.WriteLine("Not enought balance !");
        }
        AddHistory($"You transfered {Amount} GEL");
    }
    static void Main(string[] args)
    {
        Accounts.Add(new Account { Name = "Giorgi", Balance = 1000, PIN = 1234 });
        Accounts.Add(new Account { Name = "Daviti", Balance = 500, PIN = 5555 });
        
    start_point:
        Console.WriteLine("1 - Login\n2 - EXIT");
        byte loginChoice;
        while (!byte.TryParse(Console.ReadLine(),out loginChoice))  
        {
            Console.WriteLine("incorect choice !");
        }
        if (loginChoice == 2)
            return;
        if (loginChoice==1)
        {
            Account FoundAccount = null;
            while (FoundAccount==null)
            {
                Console.WriteLine("Enter user name");
                string userName=Console.ReadLine();

                FoundAccount=Accounts.FirstOrDefault(N => N.Name == userName);

                if (FoundAccount==null)
                {
                    Console.WriteLine("user not found! try again!");
                }
            }

               
               Console.Write("Enter PIN: ");
               int pin;
               byte attemps = 3;
               bool success = false;

               while (attemps > 0)
               {
                   if (int.TryParse(Console.ReadLine(), out pin) && FoundAccount.PIN==pin)
                   {
                       CurretEccount = FoundAccount;
                       success = true;
                       Console.WriteLine("Enterin system...");
                       Thread.Sleep(1000);
                       Console.Clear();
                       break;
                   }
                   else
                   {
                       attemps--;
                       if (attemps>0)
                       {
                           Console.WriteLine("Incorrect PIN!");
                       }
                   }
                   
               
               }
                 if (!success)
                   {
                    Console.WriteLine("Too may incorrect attemps!");
                    
                Thread.Sleep(1000);
                     return;
                   }
        }
            
        
            while (true)
        {
            
            Console.WriteLine("1 - Show ballance");
            Console.WriteLine("2 - Deposit");
            Console.WriteLine("3 - Withdraw");
            Console.WriteLine("4 - Change PIN");
            Console.WriteLine("5 - Transaction history");
            Console.WriteLine("6 - Register new user");
            Console.WriteLine("7 - Show all users");
            Console.WriteLine("8 - Transfer money");
            Console.WriteLine("9 - Logout");

            byte choice;
            while (!byte.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Wrong order!");
            }

            switch (choice)
            {
                case 1:
                    ShowBallance();
                    break;
                case 2: Deposit();
                    break;
                case 3: Withdraw();
                    break;
                case 4: ChangePIN();
                    break;
                case 5:ShowHistory();
                    break;
                case 6:Register();
                    break;
                case 7: ShowAllusers();
                    break;
                case 8:TransferMoney();
                    break;
                case 9:goto start_point;
                    
            }
        }
    }
}