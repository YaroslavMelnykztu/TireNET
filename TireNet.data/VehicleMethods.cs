using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace TireNet.data
{
    public class VehicleMethods
    {
        public static string GetBrand(Vehicle vehicle) 
        {
            return vehicle.Brand;
        }
        public static string GetModel(Vehicle vehicle)
        {
            return vehicle.Model;
        }
        public static string GetGeneration(Vehicle vehicle)
        {
            return vehicle.Generation;
        }
        public static string GetBody(Vehicle vehicle)
        {
            int bodyIndex = (int)vehicle.Body;
            string body;
            switch (bodyIndex)
            {
                case 0: body = "Седан"; break;
                case 1: body = "Універсал"; break;
                case 2: body = "Купе"; break;
                case 3: body = "Хетчбек"; break;
                case 4: body = "Автобус"; break;
                case 5: body = "Мінівен"; break;
                case 6: body = "Пікап"; break;
                case 7: body = "Вантажівка"; break;
                case 8: body = "Позашляховик"; break;
                default: body = "Помилка показу типу кузова авто!"; break;
            }
            return body;
        }
        public static string GetDrive(Vehicle vehicle)
        {
            int driveIndex = (int)vehicle.Drive;
            string drive;
            switch (driveIndex)
            {
                case 0: drive = "Повний"; break;
                case 1: drive = "Задній"; break;
                case 2: drive = "Передній"; break;
                default: drive = "Помилка показу приводу авто!"; break;
            }
            return drive;
        }
        public static string GetGearbox(Vehicle vehicle)
        {
            int gearboxIndex = (int)vehicle.Gearbox;
            string gearbox;
            switch (gearboxIndex)
            {
                case 0: gearbox = "Автоматична"; break;
                case 1: gearbox = "Механічна"; break;
                default: gearbox = "Помилка показу коробки передач авто!"; break;
            }
            return gearbox;
        }
        public static int GetPrice(Vehicle vehicle)
        {
            return vehicle.Price;
        }
        public static int GetHorsepower(Vehicle vehicle)
        {
            return vehicle.Horsepower;
        }
        public static string GetEngine(Vehicle vehicle)
        {
            if (vehicle is Car car)
            {
                int typeOfEngineIndex = (int)car.TypeOfEngine;
                string typeOfEngine;
                switch (typeOfEngineIndex)
                {
                    case 0: typeOfEngine = "V"; break;
                    case 1: typeOfEngine = "W"; break;
                    case 2: typeOfEngine = "L"; break;
                    case 3: typeOfEngine = "Роторний"; break;
                    default: typeOfEngine = "Помилка показу виду двигуна авто!"; break;
                }
                int cylinder = car.Cylinder;
                double engineCapacity = car.EngineCapacity;
                if (typeOfEngineIndex == 3)
                    return $"{typeOfEngine} {engineCapacity:F1}L";
                else
                    return $"{typeOfEngine}{cylinder} {engineCapacity:F1}L";
            }
            return "-";
        }
        public static string GetFuel(Vehicle vehicle)
        {
            if (vehicle is Car car)
            {
                int fuelIndex = (int)car.Fuel;
                string fuel;
                switch (fuelIndex)
                {
                    case 0: fuel = "Бензин"; break;
                    case 1: fuel = "Дизель"; break;
                    default: fuel = "Помилка показу виду пального авто!"; break;
                }
                return fuel;
            }
            return "-";
        }
        public static double GetFuelConsumption(Vehicle vehicle)
        {
            if (vehicle is Car car)
            {
                return car.FuelConsumption;
            }
            return 0;
        }
        public static int GetRange(Vehicle vehicle)
        {
            if (vehicle is ECar eCar)
            {
                return eCar.Range;
            }
            if (vehicle is Hybrid hybrid)
            {
                return hybrid.Range;
            }
            return 0;
        }
    }
}
