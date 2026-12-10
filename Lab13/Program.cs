#define DEBUG_ACCOUNT
using BankLibrary;
using BuildLibrary;
using System.Reflection;

namespace Tumakov
{
    class Program
    {
        public static void Task1()
        {
            Console.WriteLine("Демонстрация классов BankLibrary");
            var accountFabric = new AccountFabric();
            Console.Write("Введите имя владельца счета: ");
            string accountOwner = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(accountOwner))
            {
                throw new ArgumentException("Имя владельца счета не может быть пустым.");
            }
            Console.Write("Введите тип счета (1 - Сберегательный, 2 - Текущий): ");
            string accTypeInput = Console.ReadLine() ?? string.Empty;
            AccountType accType = accTypeInput switch
            {
                "1" => AccountType.Сберегательный,
                "2" => AccountType.Текущий,
                _ => AccountType.Неизвестен
            };
            Console.Write("Введите баланс счета: ");
            decimal balanceInput = decimal.TryParse(Console.ReadLine(), out decimal balance) ? balance : 0;

            var account = accountFabric.CreateBankAccount(accType, balanceInput, accountOwner);
            account.PutMoney(1000);
            account.TakeMoney(500);
            account.DumpToScreen();
        }

        public static void Task2()
        {
            var buildingsCreator = new Creator();

            Console.WriteLine("Демонстрация свойств для работы с полями класса Building");
            var building1 = buildingsCreator.CreateBuild();

            building1.Height = 30.5;
            building1.FloorsQuantity = 10;
            building1.ApartmentQuantity = 80;
            building1.EntrantsQuantity = 2;
            Console.WriteLine(building1);

            double exampleHeight = building1.Height;
            byte exampleFloorsQuantity = building1.FloorsQuantity;
            uint exampleApartmentsQuantity = building1.ApartmentQuantity;
            byte exampleEntrantsQuantity = building1.EntrantsQuantity;


            Console.WriteLine("Демонстрация класса массива зданий");
            var buildingMass = new BuildingMass();
            for (int i = 0; i < 10; i++)
            {
                buildingMass[i] = buildingsCreator.CreateBuild(30 + i * 3, (byte)(9 + i), (uint)(72 + i * 8), 2);
            }

            Console.WriteLine("Здание по индексу 0:");
            buildingMass[0].PrintInfo();

            Console.WriteLine();

            uint targetNum = buildingMass[4].BuildNum; 
            Console.WriteLine($"Здание по уникальному номеру {targetNum}:");
            buildingMass[targetNum].PrintInfo();
        }

        public static void Task3()
        {
            Console.WriteLine("Демонстрация пользовательских атрибутов");
            Type buildingType = typeof(Building);
            var orgAttribute = buildingType.GetCustomAttribute<DeveloperOrgInfoAttribute>();

            if (orgAttribute != null)
            {
                Console.WriteLine("Информация о классе Building:");
                Console.WriteLine($"Разработчик: {orgAttribute.DeveloperName}, Организация: {orgAttribute.OrganizationName}");
            }

        }

        static void Main(string[] args)
        {
            bool isRunningFlag = true;
            while (isRunningFlag)
            {
                Console.Write("Введите номер задания (1 - 3, 0 для выхода): ");
                string taskNumber = Console.ReadLine() ?? string.Empty;

                switch (taskNumber)
                {
                    case "0":
                        isRunningFlag = false;
                        break;
                    case "1":
                        Task1();
                        break;
                    case "2":
                        Task2();
                        break;
                    case "3":
                        Task3();
                        break;
                    default:
                        Console.WriteLine("Неверный номер задания.");
                        break;
                }
            }
        }
    }
}