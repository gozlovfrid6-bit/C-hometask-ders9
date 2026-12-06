using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__hometask_ders9
{
    public abstract class Device
    {
        protected Device(string? name, string? model, double price, int power)
        {
            Name = name;
            Model = model;
            Price = price;
            Power = power;
        }

        public string? Name { get; set; }
        public string? Model { get; set; }
        public double Price { get; set; }
        public int Power { get; set; }


        public abstract void Sound();

        public  void Show()
        {
            Console.WriteLine("Model: "+Model);
        }
        public virtual void Desc()
        {
            Console.WriteLine("name: " + Name);
            Console.WriteLine("price: " + Price);
            Console.WriteLine("power: " + Power);
        }
    }
    public class Kettle : Device
    {
        public Kettle(string? name, string? model, double price, int power,int warmDegree):base(name,model,price,power)
        {
            WarmDegree = warmDegree;
        }

        public int WarmDegree { get; set; }

        public override void Desc()
        {
            base.Desc();
            Console.WriteLine("Warm degree: " + WarmDegree);
        }
        public override void Sound()
        {
            Console.WriteLine("cay qaynayir...");
        }

    }

    public class Microwave : Device
    {
        public int CookTime { get; set; }
        public Microwave(string? name, string? model, double price, int power, int Cooktime) : base(name, model, price, power)
        {
            CookTime = Cooktime;
        }

        public override void Desc()
        {
            base.Desc();
            Console.WriteLine("Cook Time: " + CookTime);
        }
        public override void Sound()
        {
            Console.WriteLine("yemek bisir...");
        }
    }

    public class Car : Device
    {
        public int DoorCount { get; set; }
        public Car(string? name, string? model, double price, int power, int doorcount) : base(name, model, price, power)
        {
            DoorCount = doorcount;
        }

        public override void Desc()
        {
            base.Desc();
            Console.WriteLine("Door Count: " + DoorCount);
        }
        public override void Sound()
        {
            Console.WriteLine("masin gedir...");
        }
    }

    public class Steamboat : Device
    {
        public int PassengerCount { get; set; }
        public Steamboat(string? name, string? model, double price, int power, int passengercount) : base(name, model, price, power)
        {
            PassengerCount = passengercount;
        }

        public override void Desc()
        {
            base.Desc();
            Console.WriteLine("Passenger Count: " + PassengerCount);
        }
        public override void Sound()
        {
            Console.WriteLine("Gemi gedir...");
        }
    }
}
