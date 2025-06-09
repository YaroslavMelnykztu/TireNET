using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations.Model;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TireNet.data
{
    public class ECar : Vehicle
    {
        public int Range { get; protected set; }
        public override string TheTypeOfVehicle => "Електрокар";
        public ECar(string brand, string model, string generation, string imagePath, VehicleType body, int price, int horsepower, DriveType drive, GearboxType gearbox, int range)
            : base(brand, model, generation, imagePath, body, price, horsepower, drive, gearbox)
        {
            this.Range = range;
        }
        public ECar(int id, string brand, string model, string generation, string imagePath, VehicleType body, int price, int horsepower, DriveType drive, GearboxType gearbox, int range) 
            : base(id, brand, model, generation, imagePath, body, price, horsepower, drive, gearbox)
        {
            this.Range = range;
        }
        public void UpdateECar(int range)
        {
            this.Range = range;
        }
    }
}
