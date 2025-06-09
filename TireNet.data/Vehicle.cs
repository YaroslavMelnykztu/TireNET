using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TireNet.data
{
    public enum VehicleType
    {
        Sedan,
        Wagon,
        Coupe,
        Hatchback,
        Bus,
        Minivan,
        Pickup,
        Truck,
        SUV
    }
    public enum DriveType
    {
        AWD,
        RWD,
        FWD
    }
    public enum GearboxType
    {
        Auto,
        Manual
    }

    public abstract class Vehicle
    {
        public int Id { get; protected set; }
        public string Brand { get; protected set; }
        public string Model { get; protected set; }
        public string Generation { get; protected set; }
        public string ImagePath { get; protected set; } 
        public VehicleType Body { get; protected set; }  
        public int Price { get; protected set; } 
        public int Horsepower { get; protected set; }
        public DriveType Drive {  get; protected set; } 
        public GearboxType Gearbox { get; protected set; }
        public bool IsSelected { get; set; }
        public virtual string TheTypeOfVehicle => "Базовий клас"; 

        public Vehicle(string brand, string model, string generation, string imagePath, VehicleType body, int price, int horsepower, DriveType drive, GearboxType gearbox)
        {
            this.Brand = brand;
            this.Model = model;
            this.Generation = generation;
            this.ImagePath = imagePath;
            this.Body = body;
            this.Price = price;
            this.Horsepower = horsepower;
            this.Drive = drive;
            this.Gearbox = gearbox;
        }
        public Vehicle(int id, string brand, string model, string generation, string imagePath, VehicleType body, int price, int horsepower, DriveType drive, GearboxType gearbox)
            :this(brand, model, generation, imagePath, body, price, horsepower, drive, gearbox)
        {
            this.Id = id;
        }
        public void UpdateVehicle(string brand, string model, string generation, string imagePath, VehicleType body, int price, int horsepower, DriveType drive, GearboxType gearbox)
        {
            this.Brand = brand;
            this.Model = model;
            this.Generation = generation;
            this.ImagePath = imagePath;
            this.Body = body;
            this.Price = price;
            this.Horsepower = horsepower;
            this.Drive = drive;
            this.Gearbox = gearbox;
        }
    }
}
