using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization.Formatters;

public class GIBDD
{
    public string Number;
    public double Price;
    public List<Car> Cars;

    public GIBDD(string number)
    {
        Number = number;
        Cars = new List<Car>();
    }

    // Метод для добавления машины в реестр
    public void AddCar(Car car)
    {
        Cars.Add(car);
    }

    // Метод для подсчета налога с регистрации машины (4% стоимости)
    public double Nalog(string carNumber)
    {
        foreach (var car in Cars)
        {
            if (car != null && car.Number == carNumber)
            {
                return car.Price * 0.04;
            }
        }
        return 0;
    }

    public List<string> Not_teh()
    {
        List<string> list = new List<string>();
        foreach (var car in Cars)
        {
            if (!car.Teh)
            {
                list.Add(car.NameCar);
            }
        }

        return list;
    }

    // Метод для выяснения, прошел ли техосмотр владелец самой дорогой машины
    public bool GoldCar()
    {
        List<string> list2 = new List<string>();
        foreach (var car in Cars)
        {
            if (!car.Teh)
            {
                list2.Add(car.NameCar);
            }
        }
        return list2;
    }

    // Метод для получения полной информации о зарегистрированных машинах
    public string GetFullInfo()
    {
        return string.Join(Environment.NewLine, Cars.Select(c => c.GetInfo()));
    }
}

public class Car
{
    public string Number;
    public string NameCar;
    public double Price;
    public bool Teh;

    public Car(string number, string namecar, double price, bool teh)
    {
        Number = number;
        NameCar = namecar;
        Price = price;
        Teh = teh;
    }

    // Метод для получения информации о машине
    public string GetInfo()
    {
        return $"Номер: {Number}, Владелец: {NameCar}, Стоимость: {Price}, Техосмотр: {(Teh ? "Пройден" : "Не пройден")}";
    }
}

class Program
{
    static void Main(string[] args)
    {
        var gibdd = new GIBDD("ГИБДД Москвы");

        // Создание нескольких объектов класса Car и добавление их в GIBDD
        gibdd.AddCar(new Car("A123BC", "Иванов И.И.", 1000000, true));
        gibdd.AddCar(new Car("B456CD", "Петров П.П.", 500000, false));
        gibdd.AddCar(new Car("C789EF", "Сидоров С.С.", 1500000, true));
        gibdd.AddCar(new Car("D012GH", "Кузнецов К.К.", 750000, false));

        // Проверка работоспособности методов
        Console.WriteLine(gibdd.GetFullInfo());
        Console.WriteLine($"Налог на регистрацию машины A123BC: {gibdd.Nalog("A123BC")}");
        Console.WriteLine("Владельцы машин, не прошедших техосмотр:");
        foreach (var owner in gibdd.Not_teh())
        {
            Console.WriteLine(owner);
        }
        Console.WriteLine($"Прошел ли техосмотр владелец самой дорогой машины: {gibdd.GoldCar()}");
    }
}
