using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.IO;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices.WindowsRuntime;

namespace TireNet.data
{
    public class DataBase
    {
        private const string FolderPath = @"D:\Навчання\1_Курс_2_семестр\ООП\Курсова\Код\TireNet\DataBase";
        private const string DataBaseFile = FolderPath + @"\vehicles.db";
        private const string DataBaseFileUser = FolderPath + @"\users.db";
        public static void InitializeUsers()
        {
            if (!Directory.Exists(FolderPath)) 
                Directory.CreateDirectory(FolderPath);
            if (!File.Exists(DataBaseFileUser))
                SQLiteConnection.CreateFile(DataBaseFileUser);

            string connectionString = $"Data Source={DataBaseFileUser};Version=3;";
            SQLiteConnection connection = null;
            SQLiteCommand command = null;

            try
            {
                connection = new SQLiteConnection(connectionString);
                connection.Open();
                string createTableQuery = @"CREATE TABLE IF NOT EXISTS Users (Name TEXT NOT NULL, Email TEXT NOT NULL, Password TEXT NOT NULL, Role TEXT NOT NULL)";
                command = new SQLiteCommand(createTableQuery, connection);
                command.ExecuteNonQuery();
            }
            finally
            {
                if (command != null) 
                    command.Dispose();
                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
        public static void AddUser(Person person)
        {
            string connectionString = $"Data Source={DataBaseFileUser};Version=3;";
            SQLiteConnection connection = null;
            SQLiteCommand command = null;
            try
            {
                connection = new SQLiteConnection(connectionString);
                connection.Open();
                string query = @"INSERT INTO Users(Name, Email, Password, Role) VALUES (@Name, @Email, @Password, @Role);";
                command = new SQLiteCommand(query, connection);

                command.Parameters.AddWithValue("@Name", person.Name);
                command.Parameters.AddWithValue("@Email", person.Email);
                command.Parameters.AddWithValue("@Password", person.Password);
                command.Parameters.AddWithValue("@Role", person.Role);

                command.ExecuteNonQuery();
            }
            finally
            {
                if (command != null)
                    command.Dispose();
                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                } 
            }
        }
        public static List<Person> LoadUsers()
        {
            List<Person> users = new List<Person>();
            string connectionString = $"Data Source={DataBaseFileUser};Version=3;";
            SQLiteConnection connection = new SQLiteConnection(connectionString);
            SQLiteCommand command = null;
            SQLiteDataReader reader = null;
            try
            {
                connection.Open();
                string query = "SELECT * FROM Users";
                command = new SQLiteCommand(query, connection);
                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string name = reader["Name"].ToString();
                    string email = reader["Email"].ToString();
                    string password = reader["Password"].ToString();
                    UserType role = (UserType)int.Parse(reader["Role"].ToString());

                    users.Add(new Person(name, email, password, role));
                }
            }
            finally
            {
                if (reader != null)
                    reader.Close();
                if (command != null)
                    command.Dispose();
                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
            return users;
        }
        public static void Initialize()
        {
            if (!Directory.Exists(FolderPath)) 
                Directory.CreateDirectory(FolderPath);

            if (!File.Exists(DataBaseFile)) 
                SQLiteConnection.CreateFile(DataBaseFile);

            string connectionString = $"Data Source={DataBaseFile};Version=3;";
            SQLiteConnection connection = null ;
            SQLiteCommand command = null ;

            try
            {
                connection = new SQLiteConnection(connectionString);
                connection.Open();
                string createTableQuery = @"CREATE TABLE IF NOT EXISTS Vehicles (Id INTEGER PRIMARY KEY AUTOINCREMENT, Brand TEXT NOT NULL, Model TEXT NOT NULL, Generation TEXT, ImagePath TEXT, Body TEXT, Price INTEGER, Horsepower INTEGER, Drive TEXT, Gearbox TEXT, EngineCapacity REAL, TypeOfEngine TEXT, Cylinder INTEGER, Fuel TEXT, FuelConsumption REAL, Range INTEGER, Type TEXT NOT NULL)";
                command = new SQLiteCommand(createTableQuery, connection);
                command.ExecuteNonQuery();
            }
            finally
            {
                if (command != null)
                    command.Dispose();

                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
        public static void AddCar(Car car)
        {
            string connectionString = $"Data Source={DataBaseFile};Version=3;";
            SQLiteConnection connection = null ;
            SQLiteCommand command = null;
            try
            {
                connection = new SQLiteConnection(connectionString);
                connection.Open();
                string query = @"INSERT INTO Vehicles(Brand, Model, Generation, ImagePath, Body, Price, Horsepower, Drive, Gearbox, EngineCapacity, TypeOfEngine, Cylinder, Fuel, FuelConsumption, Type ) VALUES ( @Brand, @Model, @Generation, @ImagePath, @Body, @Price, @Horsepower, @Drive, @Gearbox, @EngineCapacity, @TypeOfEngine, @Cylinder, @Fuel, @FuelConsumption, @Type );";
                command = new SQLiteCommand(query, connection);

                command.Parameters.AddWithValue("@Brand", car.Brand);
                command.Parameters.AddWithValue("@Model", car.Model);
                command.Parameters.AddWithValue("@Generation", car.Generation);
                command.Parameters.AddWithValue("@ImagePath", car.ImagePath);
                command.Parameters.AddWithValue("@Body", car.Body);
                command.Parameters.AddWithValue("@Price", car.Price);
                command.Parameters.AddWithValue("@Horsepower", car.Horsepower);
                command.Parameters.AddWithValue("@Drive", car.Drive);
                command.Parameters.AddWithValue("@Gearbox", car.Gearbox);
                command.Parameters.AddWithValue("@EngineCapacity", car.EngineCapacity);
                command.Parameters.AddWithValue("@TypeOfEngine", car.TypeOfEngine);
                command.Parameters.AddWithValue("@Cylinder", car.Cylinder);
                command.Parameters.AddWithValue("@Fuel", car.Fuel);
                command.Parameters.AddWithValue("@FuelConsumption", car.FuelConsumption);
                command.Parameters.AddWithValue("@Type", "Car");

                command.ExecuteNonQuery();
            }
            finally
            {
                if (command != null)
                    command.Dispose();
                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
        public static void AddECar(ECar eCar)
        {
            string connectionString = $"Data Source={DataBaseFile};Version=3;";
            SQLiteConnection connection = null;
            SQLiteCommand command = null;
            try
            {
                connection = new SQLiteConnection(connectionString);
                connection.Open();
                string query = @"INSERT INTO Vehicles(Brand, Model, Generation, ImagePath, Body, Price, Horsepower, Drive, Gearbox, Range, Type ) VALUES ( @Brand, @Model, @Generation, @ImagePath, @Body, @Price, @Horsepower, @Drive, @Gearbox, @Range, @Type );";
                command = new SQLiteCommand(query, connection);

                command.Parameters.AddWithValue("@Brand", eCar.Brand);
                command.Parameters.AddWithValue("@Model", eCar.Model);
                command.Parameters.AddWithValue("@Generation", eCar.Generation);
                command.Parameters.AddWithValue("@ImagePath", eCar.ImagePath);
                command.Parameters.AddWithValue("@Body", eCar.Body);
                command.Parameters.AddWithValue("@Price", eCar.Price);
                command.Parameters.AddWithValue("@Horsepower", eCar.Horsepower);
                command.Parameters.AddWithValue("@Drive", eCar.Drive);
                command.Parameters.AddWithValue("@Gearbox", eCar.Gearbox);
                command.Parameters.AddWithValue("@Range", eCar.Range);
                command.Parameters.AddWithValue("@Type", "ECar");

                command.ExecuteNonQuery();
            }
            finally
            {
                if (command != null)
                    command.Dispose();
                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
        public static void AddHybrid(Hybrid hybrid)
        {
            string connectionString = $"Data Source={DataBaseFile};Version=3;";
            SQLiteConnection connection = null;
            SQLiteCommand command = null;
            try
            {
                connection = new SQLiteConnection(connectionString);
                connection.Open();
                string query = @"INSERT INTO Vehicles(Brand, Model, Generation, ImagePath, Body, Price, Horsepower, Drive, Gearbox, EngineCapacity, TypeOfEngine, Cylinder, Fuel, FuelConsumption, Range, Type ) VALUES ( @Brand, @Model, @Generation, @ImagePath, @Body, @Price, @Horsepower, @Drive, @Gearbox, @EngineCapacity, @TypeOfEngine, @Cylinder, @Fuel, @FuelConsumption, @Range, @Type );";
                command = new SQLiteCommand(query, connection);

                command.Parameters.AddWithValue("@Brand", hybrid.Brand);
                command.Parameters.AddWithValue("@Model", hybrid.Model);
                command.Parameters.AddWithValue("@Generation", hybrid.Generation);
                command.Parameters.AddWithValue("@ImagePath", hybrid.ImagePath);
                command.Parameters.AddWithValue("@Body", hybrid.Body);
                command.Parameters.AddWithValue("@Price", hybrid.Price);
                command.Parameters.AddWithValue("@Horsepower", hybrid.Horsepower);
                command.Parameters.AddWithValue("@Drive", hybrid.Drive);
                command.Parameters.AddWithValue("@Gearbox", hybrid.Gearbox);
                command.Parameters.AddWithValue("@EngineCapacity", hybrid.EngineCapacity);
                command.Parameters.AddWithValue("@TypeOfEngine", hybrid.TypeOfEngine);
                command.Parameters.AddWithValue("@Cylinder", hybrid.Cylinder);
                command.Parameters.AddWithValue("@Fuel", hybrid.Fuel);
                command.Parameters.AddWithValue("@FuelConsumption", hybrid.FuelConsumption);
                command.Parameters.AddWithValue("@Range", hybrid.Range);
                command.Parameters.AddWithValue("@Type", "Hybrid");

                command.ExecuteNonQuery();
            }
            finally
            {
                if (command != null)
                    command.Dispose();
                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }

        public static List<Vehicle> LoadVehicles()
        {
            List<Vehicle> vehicles = new List<Vehicle>();
            string connectionString = $"Data Source={DataBaseFile};Version=3;";
            SQLiteConnection connection = new SQLiteConnection(connectionString);
            SQLiteCommand command = null;
            SQLiteDataReader reader = null;
            try
            {
                connection.Open();
                string query = "SELECT * FROM Vehicles";
                command = new SQLiteCommand(query, connection);
                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string type = reader["Type"].ToString();

                    switch (type)
                    {
                        case "Car":
                            int id = Convert.ToInt32(reader["Id"]);
                            string brand = reader["Brand"].ToString();
                            string model = reader["Model"].ToString();
                            string generation = reader["Generation"].ToString();
                            string imagePath = reader["ImagePath"].ToString();
                            VehicleType body = (VehicleType)int.Parse(reader["Body"].ToString());
                            int price = Convert.ToInt32(reader["Price"]);
                            int horsepower = Convert.ToInt32(reader["Horsepower"]);
                            DriveType drive = (DriveType)int.Parse(reader["Drive"].ToString());
                            GearboxType gearbox = (GearboxType)int.Parse(reader["Gearbox"].ToString());
                            double engineCapacity = Convert.ToDouble(reader["EngineCapacity"]);
                            EngineType typeOfEngine = (EngineType)int.Parse(reader["TypeOfEngine"].ToString());
                            int cylinder = Convert.ToInt32(reader["Cylinder"]);
                            FuelType fuel = (FuelType)int.Parse(reader["Fuel"].ToString());
                            double fuelConsumption = Convert.ToDouble(reader["FuelConsumption"]);

                            vehicles.Add(new Car(id, brand, model, generation, imagePath, body, price, horsepower, drive, gearbox, engineCapacity, typeOfEngine, cylinder, fuel, fuelConsumption));
                            break;

                        case "ECar":
                            id = Convert.ToInt32(reader["Id"]);
                            brand = reader["Brand"].ToString();
                            model = reader["Model"].ToString();
                            generation = reader["Generation"].ToString();
                            imagePath = reader["ImagePath"].ToString();
                            body = (VehicleType)int.Parse(reader["Body"].ToString());
                            price = Convert.ToInt32(reader["Price"]);
                            horsepower = Convert.ToInt32(reader["Horsepower"]);
                            drive = (DriveType)int.Parse(reader["Drive"].ToString());
                            gearbox = (GearboxType)int.Parse(reader["Gearbox"].ToString());
                            int range = Convert.ToInt32(reader["Range"]);

                            vehicles.Add(new ECar(id, brand, model, generation, imagePath, body, price, horsepower, drive, gearbox, range));
                            break;

                        case "Hybrid":
                            id = Convert.ToInt32(reader["Id"]);
                            brand = reader["Brand"].ToString();
                            model = reader["Model"].ToString();
                            generation = reader["Generation"].ToString();
                            imagePath = reader["ImagePath"].ToString();
                            body = (VehicleType)int.Parse(reader["Body"].ToString());
                            price = Convert.ToInt32(reader["Price"]);
                            horsepower = Convert.ToInt32(reader["Horsepower"]);
                            drive = (DriveType)int.Parse(reader["Drive"].ToString());
                            gearbox = (GearboxType)int.Parse(reader["Gearbox"].ToString());
                            engineCapacity = Convert.ToDouble(reader["EngineCapacity"]);
                            typeOfEngine = (EngineType)int.Parse(reader["TypeOfEngine"].ToString());
                            cylinder = Convert.ToInt32(reader["Cylinder"]);
                            fuel = (FuelType)int.Parse(reader["Fuel"].ToString());
                            fuelConsumption = Convert.ToDouble(reader["FuelConsumption"]);
                            range = Convert.ToInt32(reader["Range"]);

                            vehicles.Add(new Hybrid(id, brand, model, generation, imagePath, body, price, horsepower, drive, gearbox, engineCapacity, typeOfEngine, cylinder, fuel, fuelConsumption, range));
                            break;
                    }
                }
            }
            finally
            {
                if (reader != null)
                    reader.Close();
                if (command != null)
                    command.Dispose();
                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
            return vehicles;
        }
        public static bool DeleteVehicle(Vehicle vehicle)
        {
            string connectionString = $"Data Source={DataBaseFile};Version=3;";
            SQLiteConnection connection = null;
            SQLiteCommand command = null;

            try
            {
                connection = new SQLiteConnection(connectionString);
                connection.Open();
                string query = "DELETE FROM Vehicles WHERE Id = @Id";
                command = new SQLiteCommand(query, connection);
                command.Parameters.AddWithValue("@Id", vehicle.Id);
                int deleting = command.ExecuteNonQuery();
                return deleting > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                if (command != null)
                    command.Dispose();
                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
        public static void UpdateVehicle(Vehicle vehicle)
        {
            String connectionString = $"Data source={DataBaseFile};Version=3;";
            SQLiteConnection connection = null;
            SQLiteCommand command = null;
            try
            {
                connection = new SQLiteConnection(connectionString);
                connection.Open();
                string query = "";

                if (vehicle is Hybrid)
                {
                    query = @"UPDATE Vehicles SET Brand = @Brand, Model = @Model, Generation = @Generation, ImagePath = @ImagePath, Body = @Body, Price = @Price, Horsepower = @Horsepower, Drive = @Drive, Gearbox = @Gearbox, EngineCapacity = @EngineCapacity, TypeOfEngine = @TypeOfEngine, Cylinder = @Cylinder, Fuel = @Fuel, FuelConsumption = @FuelConsumption, Range = @Range, Type = 'Hybrid' WHERE Id = @Id";
                }
                else if (vehicle is Car)
                {
                    query = @"UPDATE Vehicles SET Brand = @Brand, Model = @Model, Generation = @Generation, ImagePath = @ImagePath, Body = @Body, Price = @Price, Horsepower = @Horsepower, Drive = @Drive, Gearbox = @Gearbox, EngineCapacity = @EngineCapacity, TypeOfEngine = @TypeOfEngine, Cylinder = @Cylinder, Fuel = @Fuel, FuelConsumption = @FuelConsumption, Type = 'Car' WHERE Id = @Id";
                }
                if (vehicle is ECar)
                {
                    query = @"UPDATE Vehicles SET Brand = @Brand, Model = @Model, Generation = @Generation, ImagePath = @ImagePath, Body = @Body, Price = @Price, Horsepower = @Horsepower, Drive = @Drive, Gearbox = @Gearbox, Range = @Range, Type = 'ECar' WHERE Id = @Id";
                }
                command = new SQLiteCommand(query, connection);

                command.Parameters.AddWithValue("@Id", vehicle.Id);
                command.Parameters.AddWithValue("@Brand", vehicle.Brand);
                command.Parameters.AddWithValue("@Model", vehicle.Model);
                command.Parameters.AddWithValue("@Generation", vehicle.Generation);
                command.Parameters.AddWithValue("@ImagePath", vehicle.ImagePath);
                command.Parameters.AddWithValue("@Body", vehicle.Body);
                command.Parameters.AddWithValue("@Price", vehicle.Price);
                command.Parameters.AddWithValue("@Horsepower", vehicle.Horsepower);
                command.Parameters.AddWithValue("@Drive", vehicle.Drive);
                command.Parameters.AddWithValue("@Gearbox", vehicle.Gearbox);

                if (vehicle is Hybrid hybrid)
                {
                    command.Parameters.AddWithValue("@EngineCapacity", hybrid.EngineCapacity);
                    command.Parameters.AddWithValue("@TypeOfEngine", hybrid.TypeOfEngine);
                    command.Parameters.AddWithValue("@Cylinder", hybrid.Cylinder);
                    command.Parameters.AddWithValue("@Fuel", hybrid.Fuel);
                    command.Parameters.AddWithValue("@FuelConsumption", hybrid.FuelConsumption);
                    command.Parameters.AddWithValue("@Range", hybrid.Range);
                }
                else if (vehicle is Car car)
                {
                    command.Parameters.AddWithValue("@EngineCapacity", car.EngineCapacity);
                    command.Parameters.AddWithValue("@TypeOfEngine", car.TypeOfEngine);
                    command.Parameters.AddWithValue("@Cylinder", car.Cylinder);
                    command.Parameters.AddWithValue("@Fuel", car.Fuel);
                    command.Parameters.AddWithValue("@FuelConsumption", car.FuelConsumption);
                }
                else if (vehicle is ECar eCar)
                {
                    command.Parameters.AddWithValue("@Range", eCar.Range);
                }
    
                command.ExecuteNonQuery();

            }
            finally
            {
                if (command  != null)
                    command.Dispose();
                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
    }
}
