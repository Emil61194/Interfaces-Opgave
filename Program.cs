using Interfaces.Animals;
using Interfaces.Bank;
using Interfaces.Blacksmith;
using Interfaces.DokumentPrint;
using Interfaces.Driving;

namespace Interfaces
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ATM();
            //DokumentPrinter();
            //StartCars();
            //AnimalSounds();
            //UpgradableWeapons();
        }

        public static void UpgradableWeapons()
        {
            List<IUpgrade> weapons = new List<IUpgrade>();
            weapons.Add(new Weapon { type = "Sword", damage = 10 });
            weapons.Add(new Weapon { type = "Bow", damage = 15 });
            weapons.Add(new Weapon { type = "Staff", magicPower = 20 });

            foreach (var weapon in weapons)
            {
                weapon.Upgrade();
            }
        }

        public static void AnimalSounds()
        {
            List<ISounds> sounds = new List<ISounds>();
            sounds.Add(new Animal { Type = "Cat", Sound = "MEOW" });
            sounds.Add(new Animal { Type = "Cow", Sound = "MOO" });
            sounds.Add(new Animal { Type = "Wolf", Sound = "WOOF WOOF AUUUUU" });

            foreach (ISounds sound in sounds) 
            {
                sound.MakeSound();
            }
        }

        public static void StartCars()
        {
           List<IDrive> drives = new List<IDrive>();
           drives.Add(new Motorcycle { brand = "ZX6R" });
           drives.Add(new Scooter { brand = "StreetX" });

            foreach(IDrive drive in drives)
            {
                drive.Start();
                drive.Stop();
            }
        }

        public static void DokumentPrinter()
        {
            List<IPrintable> documents = new List<IPrintable>();
            documents.Add(new Report { text = "My report text" });
            documents.Add(new Letter { text = "ly sdasdort text" });
            documents.Add(new Invoice { text = "Msd121e tex1231t" });

            foreach (IPrintable document in documents)
            {
                document.Print("Lexmark215");
            }
        }

        public static void ATM()
        {
            Console.Clear();

            Account bankAccount = new Account();
            bankAccount.Balance = 100000;

            Account myAccount = new Account();
            myAccount.Balance = 500;

            Console.WriteLine("------ ATM ------");
            Console.WriteLine("Balance : 1");
            Console.WriteLine("Deposit : 2");
            Console.WriteLine("Withdraw : 3");
            Console.WriteLine("press a button.");
            Console.WriteLine("-----------------");

            IPayment payment;

            string input = Console.ReadLine();
            Console.Clear();
            Console.WriteLine("Verifying card");
            if (input == "1")
            {
                Console.WriteLine("Fetching bank balance");
                Console.Clear();
                Console.WriteLine("You have $" + myAccount.Balance.ToString());
            }
            else if (input == "2")
            {
                payment = new BankTransfer();
                payment.ProcessPayment(73);
            }
            else if (input == "3")
            {
                payment = new CreditTransfer();
                payment.ProcessPayment(521);
            }
        }
    }
}
