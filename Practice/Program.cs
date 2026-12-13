abstract class Animal
{
    public string Name { get; set; }

    public Animal(string name)
    {
        Name = name;
        Console.WriteLine($"Создано животное: {Name}");
    }

    public void Eat()
    {
        Console.WriteLine($"{Name} ест.");
    }

    public abstract void MakeSound();
}


class Dog : Animal
{
    public Dog(string name) : base(name)
    {

    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name}: Гав-гав!");
    }
}
class Cat : Animal
{
    public Cat(string name) : base(name)
    {

    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name}: Мяу-Мяу!");
    }
}





//using System;


//Shape[] shapes =
//{
//    new Circle { Radius = 5 },
//    new Circle { Radius = 3 },
//    new Rectangle { Width = 4, Height = 6 },
//    new Rectangle { Width = 5, Height = 8 }
//};


//foreach (Shape shape in shapes)
//{
//    shape.Print();
//}



//abstract class Shape
//{
//    public abstract string Name { get; }

//    public abstract double GetArea();

//    public void Print()
//    {
//        Console.WriteLine($"{Name}: площадь = {GetArea()}");
//    }
//}



//class Circle : Shape
//{
//    public double Radius { get; set; }

//    public override string Name { get; } = "Круг";

//    public override double GetArea()
//    {
//        return Math.PI * Radius * Radius;
//    }
//}



//class Rectangle : Shape
//{
//    public double Width { get; set; }

//    public double Height { get; set; }

//    public override string Name { get; } = "Прямоугольник";

//    public override double GetArea()
//    {
//        return Width * Height;
//    }
//}



//using System;

//namespace Task1
//{
//    public class Animal
//    {
//        public virtual void Speak()
//        {
//            Console.WriteLine("Животное издаёт звук.");
//        }
//    }

//    public class Dog : Animal
//    {
//        public override void Speak()
//        {
//            Console.WriteLine("Собака говорит: Гав-гав!");
//        }
//    }

//    public class Cat : Animal
//    {
//        public override void Speak()
//        {
//            Console.WriteLine("Кошка говорит: Мяу!");
//        }
//    }

//    public class Cow : Animal
//    {
//        public override void Speak()
//        {
//            Console.WriteLine("Корова говорит: Муу!");
//        }
//    }
//}

//namespace Task2
//{
//    public class Transport
//    {
//        public string Model { get; set; }

//        public virtual void Move()
//        {
//            Console.WriteLine($"{Model}: транспорт движется.");
//        }
//    }

//    public class Car : Transport
//    {
//        public override void Move()
//        {
//            base.Move();
//            Console.WriteLine("Машина едет по дороге");
//        }
//    }

//    public class Boat : Transport
//    {
//        public override void Move()
//        {
//            Console.WriteLine("Лодка плывёт по воде");
//        }
//    }

//    public class Plane : Transport
//    {
//        public override void Move()
//        {
//            Console.WriteLine("Самолёт летит в небе");
//        }
//    }
//}

//namespace Task3
//{
//    public abstract class Shape
//    {
//        public abstract double GetArea();
//    }

//    public class Circle : Shape
//    {
//        public double Radius { get; set; }
//        public override double GetArea() => Math.PI * Radius * Radius;
//    }

//    public class Square : Shape
//    {
//        public double Side { get; set; }
//        public override double GetArea() => Side * Side;
//    }

//    public class Rectangle : Shape
//    {
//        public double Width { get; set; }
//        public double Height { get; set; }
//        public override double GetArea() => Width * Height;
//    }
//}

//namespace Task4
//{
//    public class Transport
//    {
//        public string Model { get; set; }
//        protected int Speed;

//        public void ShowInfo()
//        {
//            Console.WriteLine($"Модель: {Model}, скорость: {Speed} км/ч");
//        }

//        public virtual void Move()
//        {
//            Console.WriteLine("Транспорт движется");
//        }
//    }

//    public class Car : Transport
//    {
//        public void Accelerate(int value)
//        {
//            Speed += value;
//        }

//        public override void Move()
//        {
//            Console.WriteLine("Машина едет по дороге");
//        }
//    }

//    public class Bicycle : Transport
//    {
//        public void Pedal()
//        {
//            Speed += 5;
//        }

//        public override void Move()
//        {
//            Console.WriteLine("Велосипед крутит педали");
//        }
//    }
//}

//public class Program
//{
//    public static void Main()
//    {
//        var car = new Task4.Car { Model = "Audi" };
//        car.Accelerate(100);
//        car.ShowInfo();
//        car.Move();

//        var bike = new Task4.Bicycle { Model = "Cube" };
//        bike.Pedal();
//        bike.ShowInfo();
//        bike.Move();
//    }
//}





//using System;

//Worker[] workers =
//{
//    new Manager { Name = "Анна" },
//    new Developer { Name = "Иван" }
//};

//foreach (Worker w in workers)
//{
//w.ShowInfo();
//w.Work();
//}

//abstract class Worker
//{
//    public string Name { get; set; }

//    public void ShowInfo()
//    {
//        Console.WriteLine($"Работник: {Name}");
//    }

//    public abstract void Work();
//}

//class Manager : Worker
//{
//    public override void Work()
//    {
//        Console.WriteLine("Планирует задачи");
//    }
//}

//class Developer : Worker
//{
//    public override void Work()
//    {
//        Console.WriteLine("Пишет код");
//    }
//}

//Soup soop = new Soup();
//Steak steak = new Steak();
//soop.Makedish();
//steak.Makedish();
//abstract class CookingProcess
//{
//    public void Prepare()
//    {
//        Console.WriteLine("Подготавливаем инградиенты");
//    }
//    public abstract void Cook();
//    public void Serve()
//    {
//        Console.WriteLine("Подаем готовое блюдо");
//    }
//    public void Makedish()
//    {
//        Prepare();
//        Cook();
//        Serve();

//    }
//}
//class Soup : CookingProcess
//{
//    public override void Cook()
//    {
//        Console.WriteLine("Суп варится");
//    }
//}
//class Steak : CookingProcess
//{
//    public override void Cook()
//    {
//        Console.WriteLine("Стейк жарится");
//    }

//}

//Book book = new Book("1984", "George Orwell", 1949, 328);
//book.PrintInfo();
//book.ISbook();

//class Book
//{
//    public void ISbook()
//    {
//        if (year >= 2000)
//        {
//            Console.WriteLine("Новая книга");
//        }
//        else
//        {
//            Console.WriteLine("Книга старая");
//        }
//    }
//    public void PrintInfo()
//    {
//        Console.WriteLine($"Наименование  {Title}");
//        Console.WriteLine($"Наименование автора   {Author}");
//        Console.WriteLine($"Год   {Year}");
//        Console.WriteLine($"Количество страниц   {Pages}");
//    }
//    public string Title {  get; set; }
//    public string Author {  get; set; }
//    private int year;
//    private int pages;
//    public int Year
//    {
//        get
//        {
//            return year;
//        }
//        set
//        {
//            if (value > 0)
//                year = value;
//            else
//            {
//                Console.WriteLine("Год должен быть больше нуля");
//            }
//        }
//    }
//    public int Pages { get
//        {
//            return pages;
//        } 
//        set{ if (value>0) pages = value;
//            else
//            {
//                Console.WriteLine("Количество страниц не может быть меньше 0");
//            }
//        } }
//    public Book(string title, string author,int year, int pages)
//    {
//        Title = title;
//        Author = author;
//        Pages = pages;
//        Year = year;
//    }
//}





//using System;

//BankAccount account = new BankAccount("Anton", "123456", 5000);

//account.PrintInfo();

//account.Deposit(2000);
//account.Withdraw(1500);
//account.Withdraw(10000);
//account.Deposit(-500);

//account.PrintInfo();

//class BankAccount
//{
//    public string Owner { get; set; }
//    public string AccountNumber { get; set; }

//    private double balance;

//    public double Balance
//    {
//        get { return balance; }
//        private set
//        {
//            if (value >= 0)
//            {
//                balance = value;
//            }
//            else
//            {
//                Console.WriteLine("Баланс не может быть отрицательным");
//            }
//        }
//    }

//    public BankAccount(string owner, string accountnumber, double balance)
//    {
//        Owner = owner;
//        AccountNumber = accountnumber;
//        Balance = balance;
//    }

//    public void Deposit(double amount)
//    {
//        if (amount > 0)
//        {
//            Balance += amount;
//            Console.WriteLine($"Счёт пополнен на {amount}");
//        }
//        else
//        {
//            Console.WriteLine("Сумма пополнения должна быть больше 0");
//        }
//    }

//    public void Withdraw(double amount)
//    {
//        if (amount <= 0)
//        {
//            Console.WriteLine("Сумма снятия должна быть больше 0");
//        }
//        else if (amount <= Balance)
//        {
//            Balance -= amount;
//            Console.WriteLine($"Снято со счёта: {amount}");
//        }
//        else
//        {
//            Console.WriteLine("Недостаточно средств");
//        }
//    }

//    public void PrintInfo()
//    {
//        Console.WriteLine($"Владелец: {Owner}");
//        Console.WriteLine($"Номер счёта: {AccountNumber}");
//        Console.WriteLine($"Баланс: {Balance}");
//    }
//}




//using System;
//using System.Security.Cryptography.X509Certificates;

//Car bmw = new Car("BMW", 2022, 200,"KU237");

//bmw.Speed = -100;
//bmw.Year = 1800;

//bmw.PrintInfo();

//class Car
//{
//    private int year;
//    private int speed;

//    public string Model {  get; set; }
//    public string Brand {  get; set; }

//    public int Year
//    {
//        get { return year; }
//        set
//        {
//            if (value >= 1886)
//            {
//                year = value;
//            }
//            else
//            {
//                Console.WriteLine("Год выпуска не менее 1886");
//            }
//        }
//    }

//    public int Speed
//    {
//        get { return speed; }
//        set
//        {
//            if (value >= 0)
//            {
//                speed = value;
//            }
//            else
//            {
//                Console.WriteLine("Скорость не может быть меньше 0");
//            }
//        }
//    }

//    public Car(string brand, int year, int speed,string model)
//    {
//        Brand = brand;
//        Year = year;
//        Speed = speed;
//    }

//    public void PrintInfo()
//    {
//        Console.WriteLine($"Марка: {Brand}, год: {Year}, скорость: {Speed}");
//    }
//}



//using System;

//namespace AllTasks
//{
//    public class Person
//    {
//        private string name;
//        private int age;

//        public string Name
//        {
//            get { return name; }
//            set
//            {
//                if (string.IsNullOrWhiteSpace(value))
//                {
//                    Console.WriteLine("Ошибка: Имя не может быть пустым.");
//                }
//                else
//                {
//                    name = value;
//                }
//            }
//        }

//        public int Age
//        {
//            get { return age; }
//            set
//            {
//                if (value < 0)
//                {
//                    Console.WriteLine("Ошибка: Возраст не может быть отрицательным.");
//                }
//                else
//                {
//                    age = value;
//                }
//            }
//        }
//    }

//    public class BankAccount
//    {
//        private decimal balance;

//        public void Deposit(decimal amount)
//        {
//            if (amount > 0)
//                balance += amount;
//        }

//        public void Withdraw(decimal amount)
//        {
//            if (amount > balance)
//            {
//                Console.WriteLine("Ошибка: Недостаточно средств на счете.");
//            }
//            else if (amount > 0)
//            {
//                balance -= amount;
//            }
//        }

//        public void ShowBalance()
//        {
//            Console.WriteLine($"Текущий баланс: {balance}");
//        }
//    }

//    public class Thermometer
//    {
//        private double temperatureCelsius;

//        public double TemperatureCelsius
//        {
//            get { return temperatureCelsius; }
//            set
//            {
//                if (value < -273)
//                {
//                    Console.WriteLine("Ошибка: Температура не может быть ниже -273°C.");
//                }
//                else
//                {
//                    temperatureCelsius = value;
//                }
//            }
//        }

//        public double TemperatureFahrenheit
//        {
//            get { return (temperatureCelsius * 9 / 5) + 32; }
//        }
//    }

//    public class Animal
//    {
//        public string Name { get; set; }
//        protected int energy = 100;

//        public Animal(string name)
//        {
//            Name = name;
//            Console.WriteLine($"Создано животное: {Name}");
//        }

//        public void Eat()
//        {
//            energy += 10;
//            Console.WriteLine($"Животное ест. Энергия: {energy}");
//        }

//        public virtual void Speak()
//        {
//            Console.WriteLine("Животное издает звук.");
//        }

//        public virtual void Move()
//        {
//            Console.WriteLine("Животное двигается.");
//        }
//    }

//    public class Dog : Animal
//    {
//        public Dog(string name) : base(name) { }

//        public void Bark()
//        {
//            Console.WriteLine("Собака лает.");
//        }

//        public void Run()
//        {
//            energy -= 20;
//            Console.WriteLine($"Собака побегала. Энергия: {energy}");
//        }

//        public override void Speak()
//        {
//            Console.WriteLine("Собака говорит: Гав-гав!");
//        }

//        public override void Move()
//        {
//            base.Move();
//            Console.WriteLine("Собака бежит по дороге.");
//        }
//    }

//    public class Cat : Animal
//    {
//        public Cat(string name) : base(name)
//        {
//            Console.WriteLine($"Создана кошка по имени {Name}");
//        }

//        public void Meow()
//        {
//            Console.WriteLine("Кошка мяукает.");
//        }

//        public override void Speak()
//        {
//            Console.WriteLine("Кошка говорит: Мяу!");
//        }
//    }

//    public class Transport
//    {
//        public virtual void Drive()
//        {
//            Console.WriteLine("Транспорт движется.");
//        }
//    }

//    public class Car : Transport
//    {
//        public override void Drive()
//        {
//            Console.WriteLine("Машина едет по дороге.");
//        }
//    }

//    public class ElectricCar : Car
//    {
//        public override void Drive()
//        {
//            Console.WriteLine("Электромобиль тихо едет на батарее.");
//        }
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("--- Задание 1: Person ---");
//            Person person = new Person();
//            person.Name = "Иван";
//            person.Age = 25;
//            Console.WriteLine($"Имя: {person.Name}, Возраст: {person.Age}");
//            person.Name = "";
//            person.Age = -5;

//            Console.WriteLine("\n--- Задание 2: BankAccount ---");
//            BankAccount account = new BankAccount();
//            account.Deposit(1000);
//            account.ShowBalance();
//            account.Withdraw(300);
//            account.ShowBalance();
//            account.Withdraw(1000);

//            Console.WriteLine("\n--- Задание 3: Thermometer ---");
//            Thermometer thermometer = new Thermometer();
//            thermometer.TemperatureCelsius = 25;
//            Console.WriteLine($"Цельсий: {thermometer.TemperatureCelsius}, Фаренгейт: {thermometer.TemperatureFahrenheit}");
//            thermometer.TemperatureCelsius = -300;
//            Console.WriteLine($"Цельсий: {thermometer.TemperatureCelsius}, Фаренгейт: {thermometer.TemperatureFahrenheit}");

//            Console.WriteLine("\n--- Задания 4 и 1-4: Animal, Dog, Cat ---");
//            Dog dog = new Dog("Шарик");
//            dog.Eat();
//            dog.Bark();
//            dog.Speak();
//            dog.Move();
//            dog.Run();

//            Cat cat = new Cat("Барсик");
//            cat.Eat();
//            cat.Meow();
//            cat.Speak();
//            cat.Move();

//            Console.WriteLine("\n--- Задание 5: Transport, Car, ElectricCar ---");
//            Transport transport = new Transport();
//            transport.Drive();

//            Car car = new Car();
//            car.Drive();

//            ElectricCar electricCar = new ElectricCar();
//            electricCar.Drive();
//        }
//    }
//}

