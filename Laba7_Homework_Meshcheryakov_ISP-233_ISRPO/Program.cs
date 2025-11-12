using System;

//Задание 1
class Book
{
    public string Title;
    public string Author;
    public int Year;
    public bool IsAvailable;

    
    public Book()
    {
        Title = "Неизвестно";
        Author = "Неизвестен";
        Year = 0;
        IsAvailable = false;
    }

    
    public Book(string title, string author, int year, bool isAvailable)
    {
        Title = title;
        Author = author;
        Year = year;
        IsAvailable = isAvailable;
    }

    public void PrintInfo()
    {
        string available = IsAvailable ? "Да" : "Нет";
        Console.WriteLine($"Название: \"{Title}\", Автор: {Author}, Год: {Year}, Доступна: {available}");
    }
}

//Задание 2

//class BankAccount
//{
//    public string AccountNumber;
//    private decimal balance;

//    public BankAccount(string accountNumber)
//    {
//        AccountNumber = accountNumber;
//        balance = 0;
//    }

//    public void Deposit(decimal amount)
//    {
//        this.balance += amount;
//    }

//    public bool Withdraw(decimal amount)
//    {
//        if (this.balance >= amount)
//        {
//            this.balance -= amount;
//            return true;
//        }
//        Console.WriteLine("Недостаточно средств.");
//        return false;
//    }

//    public void PrintBalance()
//    {
//        Console.WriteLine($"Текущий баланс: {this.balance}₽");
//    }
//}

////Задание 3


//class Car
//{
//    public string Model;
//    public int Speed;
//    public int MaxSpeed;

//    public Car(string model, int maxSpeed)
//    {
//        Model = model;
//        MaxSpeed = maxSpeed;
//        Speed = 0;
//    }

//    public void Accelerate(int delta)
//    {
//        Speed += delta;
//        if (Speed > MaxSpeed)
//        {
//            Speed = MaxSpeed;
//        }
//    }

//    public void Brake()
//    {
//        Speed = 0;
//    }
//}

////Задание 4


//class Dice
//{
//    private int _sides;
//    private Random random = new Random();

//    public Dice(int sides = 6)
//    {
//        _sides = sides;
//    }

//    public int Roll()
//    {
//        return random.Next(1, _sides + 1);
//    }
//}

////Задание 5


//class Character
//{
//    public int Health;
//    public int Mana;

//    public Character(int health, int mana)
//    {
//        Health = health;
//        Mana = mana;
//    }

//    public void Attack()
//    {
//        Console.WriteLine("Персонаж атакует!");
//    }
//}


//Проверка
class Program
{
    static void Main()
    {
       //Задание 1

        Book book1 = new Book(); 
        Book book2 = new Book("Преступление и наказание", "Пушкин", 1878, true);

        book1.PrintInfo();
        book2.PrintInfo();

        //Задание 2


    //    BankAccount account = new BankAccount("123456789");
    //    account.Deposit(1000);
    //    account.Withdraw(500);
    //    account.PrintBalance();

       
    //   //Задание 3
    //    Car car = new Car("Mazda", 180);
    //    car.Accelerate(120);
    //    Console.WriteLine($"Модель: {car.Model}, Текущая скорость: {car.Speed} км/ч");

    //    car.Brake();
    //    Console.WriteLine($"После торможения: {car.Speed} км/ч");

    //    //Задание 4

    //    Dice ky6ik = new Dice();
    //    Dice ky6ik12 = new Dice(12);

    //    Console.Write("6-гранный кубик");
    //    for (int i = 0; i < 3; i++)
    //    {
    //        Console.Write($"{ky6ik.Roll()}, ");
    //    }
    //    Console.WriteLine();

    //    Console.Write("12-гранный кубик");
    //    for (int i = 0; i < 3; i++)
    //    {
    //        Console.Write($"{ky6ik12.Roll()}, ");
    //    }
    //    Console.WriteLine();

    //    //Задание 5 


    //    Character warrior = new Character(100, 20);
    //    Character mage = new Character(60, 100);
    //    Character archer = new Character(80, 40);

    //    Console.WriteLine("Воин:");
    //    warrior.Attack();

    //    Console.WriteLine("Маг:");
    //    mage.Attack();

    //    Console.WriteLine("Лучник:");
    //    archer.Attack();
    }
}