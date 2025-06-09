using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TireNet.data
{
    public class Hybrid : Car
    {
        public int Range { get; protected set; }
        public override string TheTypeOfVehicle => "Гібридний авто";
        public Hybrid(string brand, string model, string generation, string imagePath, VehicleType body, int price, int horsepower, DriveType drive, GearboxType gearbox, double engineCapacity, EngineType typeOfEngine, int cylinder, FuelType fuel, double fuelConsumption, int range)
            : base(brand, model, generation, imagePath, body, price, horsepower, drive, gearbox, engineCapacity, typeOfEngine, cylinder, fuel, fuelConsumption)
        {
            this.Range = range;
        }
        public Hybrid(int id, string brand, string model, string generation, string imagePath, VehicleType body, int price, int horsepower, DriveType drive, GearboxType gearbox, double engineCapacity, EngineType typeOfEngine, int cylinder, FuelType fuel, double fuelConsumption, int range)
            :base(id, brand, model, generation, imagePath, body, price, horsepower, drive, gearbox, engineCapacity, typeOfEngine, cylinder, fuel, fuelConsumption)
        {
            this.EngineCapacity = engineCapacity;
            this.TypeOfEngine = typeOfEngine;
            this.Cylinder = cylinder;
            this.Fuel = fuel;
            this.FuelConsumption = fuelConsumption;
            this.Range = range;
        }
        public void UpdateHybrid(int range)
        {
            this.Range = range;
        }
    }
}
