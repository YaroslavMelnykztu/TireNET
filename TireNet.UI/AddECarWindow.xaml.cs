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
    /// Interaction logic for AddECarWindow.xaml
    /// </summary>
    public partial class AddECarWindow : Window
    {
        public AddECarWindow()
        {
            InitializeComponent();
        }
        public ECar _vehicleToEdit;
        public AddECarWindow(ECar vehicleToEdit)
        {
            InitializeComponent();
            _vehicleToEdit = vehicleToEdit;
            TextBox_Brand.Text = _vehicleToEdit.Brand;
            TextBox_Model.Text = _vehicleToEdit.Model;
            TextBox_Generation.Text = _vehicleToEdit.Generation;

            ImagePathString = _vehicleToEdit.ImagePath;
            Image_Car.Source = new BitmapImage(new Uri(_vehicleToEdit.ImagePath));

            ComboBox_Body.SelectedIndex = (int)_vehicleToEdit.Body;

            int price = _vehicleToEdit.Price;
            TextBox_Price.Text = price.ToString();
            int horsepower = _vehicleToEdit.Horsepower;
            TextBox_Horsepower.Text = horsepower.ToString();

            ComboBox_Drive.SelectedIndex = (int)_vehicleToEdit.Drive;
            ComboBox_Gearbox.SelectedIndex = (int)_vehicleToEdit.Gearbox;

            int range = _vehicleToEdit.Range;
            TextBox_Range.Text = range.ToString();
        }

        private string ImagePathString;

        private void Button_Save_Click(object sender, RoutedEventArgs e)
        {
            bool ok;
            string brand;
            if (!string.IsNullOrWhiteSpace(TextBox_Brand.Text))
                brand = $"{TextBox_Brand.Text}";
            else
            {
                MessageBox.Show("Перевірте, будь ласка, чи Ви ввели марку", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string model;
            if (!string.IsNullOrWhiteSpace(TextBox_Model.Text))
                model = $"{TextBox_Model.Text}";
            else
            {
                MessageBox.Show("Перевірте, будь ласка, чи Ви ввели модель", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string generation;
            if (!string.IsNullOrWhiteSpace(TextBox_Generation.Text))
                generation = $"{TextBox_Generation.Text}";
            else
            {
                MessageBox.Show("Перевірте, будь ласка, чи Ви ввели покоління", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string imagePath = ImagePathString;
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                MessageBox.Show("Перевірте, будь ласка, чи Ви обрали картинку", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int bodyIndex = ComboBox_Body.SelectedIndex;
            VehicleType body;
            switch (bodyIndex)
            {
                case 0: body = VehicleType.Sedan; break;
                case 1: body = VehicleType.Wagon; break;
                case 2: body = VehicleType.Coupe; break;
                case 3: body = VehicleType.Hatchback; break;
                case 4: body = VehicleType.Bus; break;
                case 5: body = VehicleType.Minivan; break;
                case 6: body = VehicleType.Pickup; break;
                case 7: body = VehicleType.Truck; break;
                case 8: body = VehicleType.SUV; break;
                default: MessageBox.Show("Помилка вибору типу кузова авто", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error); return;
            }

            int price;
            ok = int.TryParse(TextBox_Price.Text, out price);
            if (!ok || price < 0)
            {
                MessageBox.Show("Перевірте, будь ласка, чи Ви ввели ціле значення ціни авто", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int horsepower;
            ok = int.TryParse(TextBox_Horsepower.Text, out horsepower);
            if (!ok || horsepower > 2000 || horsepower < 0)
            {
                MessageBox.Show("Перевірте, будь ласка, чи Ви ввели ціле значення потужності авто [0-2000]", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int driveIndex = ComboBox_Drive.SelectedIndex;
            DriveType drive;
            switch (driveIndex)
            {
                case 0: drive = DriveType.AWD; break;
                case 1: drive = DriveType.RWD; break;
                case 2: drive = DriveType.FWD; break;
                default: MessageBox.Show("Помилка вибору приводу авто", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error); return;
            }

            int gearboxIndex = ComboBox_Gearbox.SelectedIndex;
            GearboxType gearbox;
            switch (gearboxIndex)
            {
                case 0: gearbox = GearboxType.Auto; break;
                case 1: gearbox = GearboxType.Manual; break;
                default: MessageBox.Show("Помилка вибору коробки передач авто", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error); return;
            }
            int range;
            ok = int.TryParse(TextBox_Range.Text, out range);
            if (!ok || range < 0 || range > 5000)
            {
                MessageBox.Show("Перевірте, будь ласка, чи Ви ввели ціле значення запасу ходу [0-5000]", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (_vehicleToEdit != null)
            {
                _vehicleToEdit.UpdateVehicle(brand, model, generation, imagePath, body, price, horsepower, drive, gearbox);
                _vehicleToEdit.UpdateECar(range);
                DataBase.UpdateVehicle(_vehicleToEdit);
                MessageBox.Show("Ви оновили електрокар", "Так!", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else 
            {
                ECar eCar = new ECar(brand, model, generation, imagePath, body, price, horsepower, drive, gearbox, range);
                DataBase.AddECar(eCar);
                MessageBox.Show("Ви додали електрокар до бази даних", "Так!", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Button_Select_Image_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog select_image = new Microsoft.Win32.OpenFileDialog();
            select_image.Filter = "Image (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

            if (select_image.ShowDialog() == true)
            {
                ImagePathString = select_image.FileName;
                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.UriSource = new Uri(ImagePathString);
                image.EndInit();
                Image_Car.Source = image;
            }
        }
    }
}
