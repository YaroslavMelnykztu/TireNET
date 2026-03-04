using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TireNet.data
{
    public static class VehicleRepository
    {
        private static readonly string FolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DataBase");
        private static readonly string DataBaseFile = Path.Combine(FolderPath, "vehicles.db");
        private static readonly string ConnectionString = $"Data Source={DataBaseFile};Version=3;";

        public static void Initialize()
        {
            if (!Directory.Exists(FolderPath))
                Directory.CreateDirectory(FolderPath);

            if (!File.Exists(DataBaseFile))
                SQLiteConnection.CreateFile(DataBaseFile);

            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                string query = @"CREATE TABLE IF NOT EXISTS Vehicles (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT, 
                                    Brand TEXT NOT NULL, 
                                    Model TEXT NOT NULL, 
                                    Generation TEXT, 
                                    ImagePath TEXT, 
                                    Body INTEGER, 
                                    Price INTEGER, 
                                    Horsepower INTEGER, 
                                    Drive INTEGER, 
                                    Gearbox INTEGER, 
                                    EngineCapacity REAL, 
                                    TypeOfEngine INTEGER, 
                                    Cylinder INTEGER, 
                                    Fuel INTEGER, 
                                    FuelConsumption REAL, 
                                    Range INTEGER, 
                                    Type TEXT NOT NULL)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void AddVehicle(Vehicle vehicle)
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                string query = "";
                if (vehicle is Hybrid)
                    query = @"INSERT INTO Vehicles(Brand, Model, Generation, ImagePath, Body, Price, Horsepower, Drive, Gearbox, EngineCapacity, TypeOfEngine, Cylinder, Fuel, FuelConsumption, Range, Type) 
                              VALUES (@Brand, @Model, @Generation, @ImagePath, @Body, @Price, @Horsepower, @Drive, @Gearbox, @EngineCapacity, @TypeOfEngine, @Cylinder, @Fuel, @FuelConsumption, @Range, 'Hybrid')";
                else if (vehicle is Car)
                    query = @"INSERT INTO Vehicles(Brand, Model, Generation, ImagePath, Body, Price, Horsepower, Drive, Gearbox, EngineCapacity, TypeOfEngine, Cylinder, Fuel, FuelConsumption, Type) 
                              VALUES (@Brand, @Model, @Generation, @ImagePath, @Body, @Price, @Horsepower, @Drive, @Gearbox, @EngineCapacity, @TypeOfEngine, @Cylinder, @Fuel, @FuelConsumption, 'Car')";
                else if (vehicle is ECar)
                    query = @"INSERT INTO Vehicles(Brand, Model, Generation, ImagePath, Body, Price, Horsepower, Drive, Gearbox, Range, Type) 
                              VALUES (@Brand, @Model, @Generation, @ImagePath, @Body, @Price, @Horsepower, @Drive, @Gearbox, @Range, 'ECar')";

                using (var command = new SQLiteCommand(query, connection))
                {
                    SetParameters(command, vehicle);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static List<Vehicle> LoadVehicles()
        {
            List<Vehicle> vehicles = new List<Vehicle>();
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Vehicles";
                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["Id"]);
                        string brand = reader["Brand"].ToString();
                        string model = reader["Model"].ToString();
                        string gen = reader["Generation"].ToString();
                        string path = reader["ImagePath"].ToString();
                        VehicleType body = (VehicleType)Convert.ToInt32(reader["Body"]);
                        int price = Convert.ToInt32(reader["Price"]);
                        int hp = Convert.ToInt32(reader["Horsepower"]);
                        DriveType drive = (DriveType)Convert.ToInt32(reader["Drive"]);
                        GearboxType gearbox = (GearboxType)Convert.ToInt32(reader["Gearbox"]);
                        string type = reader["Type"].ToString();

                        if (type == "Car")
                        {
                            vehicles.Add(new Car(id, brand, model, gen, path, body, price, hp, drive, gearbox,
                                Convert.ToDouble(reader["EngineCapacity"]), (EngineType)Convert.ToInt32(reader["TypeOfEngine"]),
                                Convert.ToInt32(reader["Cylinder"]), (FuelType)Convert.ToInt32(reader["Fuel"]),
                                Convert.ToDouble(reader["FuelConsumption"])));
                        }
                        else if (type == "ECar")
                        {
                            vehicles.Add(new ECar(id, brand, model, gen, path, body, price, hp, drive, gearbox, Convert.ToInt32(reader["Range"])));
                        }
                        else if (type == "Hybrid")
                        {
                            vehicles.Add(new Hybrid(id, brand, model, gen, path, body, price, hp, drive, gearbox,
                                Convert.ToDouble(reader["EngineCapacity"]), (EngineType)Convert.ToInt32(reader["TypeOfEngine"]),
                                Convert.ToInt32(reader["Cylinder"]), (FuelType)Convert.ToInt32(reader["Fuel"]),
                                Convert.ToDouble(reader["FuelConsumption"]), Convert.ToInt32(reader["Range"])));
                        }
                    }
                }
            }
            return vehicles;
        }

        public static void UpdateVehicle(Vehicle vehicle)
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                string query = "";
                if (vehicle is Hybrid)
                    query = "UPDATE Vehicles SET Brand=@Brand, Model=@Model, Generation=@Generation, ImagePath=@ImagePath, Body=@Body, Price=@Price, Horsepower=@Horsepower, Drive=@Drive, Gearbox=@Gearbox, EngineCapacity=@EngineCapacity, TypeOfEngine=@TypeOfEngine, Cylinder=@Cylinder, Fuel=@Fuel, FuelConsumption=@FuelConsumption, Range=@Range WHERE Id=@Id";
                else if (vehicle is Car)
                    query = "UPDATE Vehicles SET Brand=@Brand, Model=@Model, Generation=@Generation, ImagePath=@ImagePath, Body=@Body, Price=@Price, Horsepower=@Horsepower, Drive=@Drive, Gearbox=@Gearbox, EngineCapacity=@EngineCapacity, TypeOfEngine=@TypeOfEngine, Cylinder=@Cylinder, Fuel=@Fuel, FuelConsumption=@FuelConsumption WHERE Id=@Id";
                else if (vehicle is ECar)
                    query = "UPDATE Vehicles SET Brand=@Brand, Model=@Model, Generation=@Generation, ImagePath=@ImagePath, Body=@Body, Price=@Price, Horsepower=@Horsepower, Drive=@Drive, Gearbox=@Gearbox, Range=@Range WHERE Id=@Id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", vehicle.Id);
                    SetParameters(command, vehicle);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static bool DeleteVehicle(int id)
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                using (var command = new SQLiteCommand("DELETE FROM Vehicles WHERE Id = @Id", connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        private static void SetParameters(SQLiteCommand command, Vehicle v)
        {
            command.Parameters.AddWithValue("@Brand", v.Brand);
            command.Parameters.AddWithValue("@Model", v.Model);
            command.Parameters.AddWithValue("@Generation", v.Generation);
            command.Parameters.AddWithValue("@ImagePath", v.ImagePath);
            command.Parameters.AddWithValue("@Body", (int)v.Body);
            command.Parameters.AddWithValue("@Price", v.Price);
            command.Parameters.AddWithValue("@Horsepower", v.Horsepower);
            command.Parameters.AddWithValue("@Drive", (int)v.Drive);
            command.Parameters.AddWithValue("@Gearbox", (int)v.Gearbox);

            if (v is Car car)
            {
                command.Parameters.AddWithValue("@EngineCapacity", car.EngineCapacity);
                command.Parameters.AddWithValue("@TypeOfEngine", (int)car.TypeOfEngine);
                command.Parameters.AddWithValue("@Cylinder", car.Cylinder);
                command.Parameters.AddWithValue("@Fuel", (int)car.Fuel);
                command.Parameters.AddWithValue("@FuelConsumption", car.FuelConsumption);
            }
            if (v is ECar eCar) command.Parameters.AddWithValue("@Range", eCar.Range);
            if (v is Hybrid h) command.Parameters.AddWithValue("@Range", h.Range);
        }
    }
}
