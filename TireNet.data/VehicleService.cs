using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TireNet.data
{
    public static class VehicleService
    {
        public static void ProcessCarSave(Car existing, string brand, string model, string gen, string path,
            int bodyIdx, int price, int hp, int driveIdx, int gearIdx,
            double capacity, int engineIdx, int cylinders, int fuelIdx, double consumption)
        {
            if (existing != null)
            {
                existing.UpdateVehicle(brand, model, gen, path, (VehicleType)bodyIdx, price, hp, (DriveType)driveIdx, (GearboxType)gearIdx);
                existing.UpdateCar(capacity, (EngineType)engineIdx, cylinders, (FuelType)fuelIdx, consumption);
                VehicleRepository.UpdateVehicle(existing);
            }
            else
            {
                Car car = new Car(brand, model, gen, path, (VehicleType)bodyIdx, price, hp, (DriveType)driveIdx, (GearboxType)gearIdx, capacity, (EngineType)engineIdx, cylinders, (FuelType)fuelIdx, consumption);
                VehicleRepository.AddVehicle(car);
            }
        }

        public static void ProcessECarSave(ECar existing, string brand, string model, string gen, string path,
            int bodyIdx, int price, int hp, int driveIdx, int gearIdx, int range)
        {
            if (existing != null)
            {
                existing.UpdateVehicle(brand, model, gen, path, (VehicleType)bodyIdx, price, hp, (DriveType)driveIdx, (GearboxType)gearIdx);
                existing.UpdateECar(range);
                VehicleRepository.UpdateVehicle(existing);
            }
            else
            {
                ECar eCar = new ECar(brand, model, gen, path, (VehicleType)bodyIdx, price, hp, (DriveType)driveIdx, (GearboxType)gearIdx, range);
                VehicleRepository.AddVehicle(eCar);
            }
        }

        public static void ProcessHybridSave(Hybrid existing, string brand, string model, string gen, string path,
            int bodyIdx, int price, int hp, int driveIdx, int gearIdx,
            double capacity, int engineIdx, int cylinders, int fuelIdx, double consumption, int range)
        {
            if (existing != null)
            {
                existing.UpdateVehicle(brand, model, gen, path, (VehicleType)bodyIdx, price, hp, (DriveType)driveIdx, (GearboxType)gearIdx);
                existing.UpdateCar(capacity, (EngineType)engineIdx, cylinders, (FuelType)fuelIdx, consumption);
                existing.UpdateHybrid(range);
                VehicleRepository.UpdateVehicle(existing);
            }
            else
            {
                Hybrid hybrid = new Hybrid(brand, model, gen, path, (VehicleType)bodyIdx, price, hp, (DriveType)driveIdx, (GearboxType)gearIdx, capacity, (EngineType)engineIdx, cylinders, (FuelType)fuelIdx, consumption, range);
                VehicleRepository.AddVehicle(hybrid);
            }
        }
    }
}