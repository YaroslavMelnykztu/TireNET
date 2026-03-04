using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using TireNet.data;

namespace TireNet.UI
{
    /// <summary>
    /// Interaction logic for VehicleDetailsWindow.xaml
    /// </summary>
    public partial class VehicleDetailsWindow : Window
    {
        public Vehicle theVehicle;
        public Person TheUser;
        public VehicleDetailsWindow(Vehicle vehicle, Person theUser)
        {
            InitializeComponent();

            theVehicle = vehicle;
            if (vehicle != null)
            {
                InitializeUI(vehicle);
                _ = InitializeAsyncRate(vehicle);
            }

            Button_Edit.Visibility = Visibility.Collapsed;
            Button_Delete.Visibility = Visibility.Collapsed;
            this.TheUser = theUser;
            if (theUser != null && theUser.Role == UserType.Admin)
            {
                Button_Edit.Visibility = Visibility.Visible;
                Button_Delete.Visibility = Visibility.Visible;
            }
        }
        private async Task InitializeAsyncRate(Vehicle vehicle)
        {
            if (theVehicle == null) 
                return;
            double price = VehicleMethods.GetPrice(vehicle);
            double priceInUAH = 0;
            double priceInEUR = 0;
            if (RadioButton_USD.IsChecked == true)
                TextBox_Price.Text = $"~{price}$";
            else if (RadioButton_UAH.IsChecked == true)
            {
                priceInUAH = await Rate.GetRateUAH();
                if (priceInUAH == -404)
                    MessageBox.Show("Помилка виведення курсу в гривнях", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                else
                    priceInUAH = priceInUAH * price;
                TextBox_Price.Text = $"~{Math.Round(priceInUAH, 0)}₴";
            }
            else if (RadioButton_EUR.IsChecked == true)
            {
                priceInUAH = await Rate.GetRateUAH();
                priceInEUR = await Rate.GetRateEUR();
                if (priceInEUR == -404 || priceInUAH == -404)
                    MessageBox.Show("Помилка виведення курсу в євро", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                else
                    priceInEUR = price * (priceInUAH / priceInEUR);
                TextBox_Price.Text = $"~{Math.Round(priceInEUR, 0)}€";
            }
        }
        private void InitializeUI(Vehicle vehicle)
        {
            TextBox_Range.Visibility = Visibility.Hidden;
            TextBox_Engine.Visibility = Visibility.Hidden;
            Label_Engine.Visibility = Visibility.Hidden;
            TextBox_Fuel.Visibility = Visibility.Hidden;
            Label_Fuel.Visibility = Visibility.Hidden;
            TextBox_FuelConsumption.Visibility = Visibility.Hidden;
            Label_FuelConsumption.Visibility = Visibility.Hidden;

            Image_Vehicle.Source = new BitmapImage(new Uri(vehicle.ImagePath, UriKind.RelativeOrAbsolute));
            TextBox_Brand.Text = VehicleMethods.GetBrand(vehicle);
            TextBox_Model.Text = VehicleMethods.GetModel(vehicle);
            TextBox_Generation.Text = VehicleMethods.GetGeneration(vehicle);

            TextBox_Body.Text = VehicleMethods.GetBody(vehicle);

            TextBox_Horsepower.Text = $"{VehicleMethods.GetHorsepower(vehicle)} к.с.";

            TextBox_Drive.Text = VehicleMethods.GetDrive(vehicle);

            TextBox_Gearbox.Text = VehicleMethods.GetGearbox(vehicle);

            TextBox_TheTypeOfVehicle.Text = vehicle.TheTypeOfVehicle;

            if (vehicle is Car)
            {
                TextBox_Engine.Visibility = Visibility.Visible;
                Label_Engine.Visibility = Visibility.Visible;
                TextBox_Fuel.Visibility = Visibility.Visible;
                Label_Fuel.Visibility = Visibility.Visible;
                TextBox_FuelConsumption.Visibility = Visibility.Visible;
                Label_FuelConsumption.Visibility = Visibility.Visible;

                string engine = VehicleMethods.GetEngine(vehicle);
                TextBox_Engine.Text = $"{engine}";

                TextBox_Fuel.Text = VehicleMethods.GetFuel(vehicle);
                TextBox_FuelConsumption.Text = $"{VehicleMethods.GetFuelConsumption(vehicle)}л / 100км";
            }
            if (vehicle is ECar)
            {
                TextBox_Range.Visibility = Visibility.Visible;
                TextBox_Range.Text = $"Запас ходу батареї: {VehicleMethods.GetRange(vehicle)} км";
            }
            if (vehicle is Hybrid)
            {
                TextBox_Range.Visibility = Visibility.Visible;
                TextBox_Range.Text = $"Запас ходу батареї: {VehicleMethods.GetRange(vehicle)} км";
            }
        }
        private async void RadioButton_UAH_Checked(object sender, RoutedEventArgs e)
        {
            await InitializeAsyncRate(theVehicle);
        }
        private async void RadioButton_EUR_Checked(object sender, RoutedEventArgs e)
        {
            await InitializeAsyncRate(theVehicle);
        }
        private async void RadioButton_USD_Checked(object sender, RoutedEventArgs e)
        {
            await InitializeAsyncRate(theVehicle);
        }

        private void Button_Delete_Click(object sender, RoutedEventArgs e)
        {
            if (theVehicle == null) return;

            var result = MessageBox.Show("Ви впевнені, що хочете видалити авто?", "Підтвердження видалення", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                bool isDeleted = VehicleRepository.DeleteVehicle(theVehicle.Id);
                if (isDeleted)
                {
                    MessageBox.Show("Ви видалили авто з бази даних", "Так!", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                else
                    MessageBox.Show("Сталась помилка видалення авто з бази даних", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private async void Button_Edit_Click(object sender, RoutedEventArgs e)
        {
            if (theVehicle is Hybrid theHybrid)
            {
                AddHybridWindow editWindow = new AddHybridWindow(theHybrid);
                editWindow.ShowDialog();
                InitializeUI(theHybrid);
                await InitializeAsyncRate(theHybrid);
            }
            else if (theVehicle is ECar theECar)
            {
                AddECarWindow editWindow = new AddECarWindow(theECar);
                editWindow.ShowDialog();
                InitializeUI(theECar);
                await InitializeAsyncRate(theECar);
            }
            else if (theVehicle is Car theCar)
            {
                AddCarWindow editWindow = new AddCarWindow(theCar);
                editWindow.ShowDialog();
                InitializeUI(theCar);
                await InitializeAsyncRate(theCar);
            }
        }
    }
}
