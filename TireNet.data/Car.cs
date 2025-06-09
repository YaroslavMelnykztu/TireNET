using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace TireNet.data
{
    public enum EngineType
    {
        V,
        W,
        L,
        Wankel
    }
    public enum FuelType
    {
        Petrol,
        Diesel
    }
    public class Car : Vehicle
    {
        public double EngineCapacity { get; protected set; }
        public EngineType TypeOfEngine { get; protected set; }
        public int Cylinder { get; protected set; }
        public FuelType Fuel { get; protected set; }
        public double FuelConsumption {  get; protected set; }
        public override string TheTypeOfVehicle => "Авто на ДВЗ";
        public Car(string brand, string model, string generation, string imagePath, VehicleType body, int price, int horsepower, DriveType drive, GearboxType gearbox, double engineCapacity, EngineType typeOfEngine, int cylinder, FuelType fuel, double fuelConsumption)
            : base (brand, model, generation, imagePath, body, price, horsepower, drive, gearbox)
        {
            this.EngineCapacity = engineCapacity;
            this.TypeOfEngine = typeOfEngine;
            this.Cylinder = cylinder;
            this.Fuel = fuel;
            this.FuelConsumption = fuelConsumption;
        }
        public Car(int id, string brand, string model, string generation, string imagePath, VehicleType body, int price, int horsepower, DriveType drive, GearboxType gearbox, double engineCapacity, EngineType typeOfEngine, int cylinder, FuelType fuel, double fuelConsumption)
            :base(id, brand, model, generation, imagePath, body, price, horsepower, drive, gearbox)
        {
            this.EngineCapacity = engineCapacity;
            this.TypeOfEngine = typeOfEngine;
            this.Cylinder = cylinder;
            this.Fuel = fuel;
            this.FuelConsumption = fuelConsumption;
        }
        public void UpdateCar(double engineCapacity, EngineType typeOfEngine, int cylinder, FuelType fuel, double fuelConsumption)
        {
            this.EngineCapacity = engineCapacity;
            this.TypeOfEngine = typeOfEngine;
            this.Cylinder = cylinder;
            this.Fuel = fuel;
            this.FuelConsumption = fuelConsumption;
        }
    }
}
