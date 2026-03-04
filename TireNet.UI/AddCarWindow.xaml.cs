using Microsoft.Win32;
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
using static System.Net.Mime.MediaTypeNames;

namespace TireNet.UI
{
    /// <summary>
    /// Interaction logic for AddCarWindow.xaml
    /// </summary>
    public partial class AddCarWindow : Window
    {
        public Car _vehicleToEdit;
        string ImagePathString = "";

        public AddCarWindow()
        {
            InitializeComponent();
            LoadEnums();
        }

        public AddCarWindow(Car vehicleToEdit) : this()
        {
            _vehicleToEdit = vehicleToEdit;
            FillFields();
        }

        private void LoadEnums()
        {
            ComboBox_Body.ItemsSource = Enum.GetValues(typeof(VehicleType));
            ComboBox_Drive.ItemsSource = Enum.GetValues(typeof(DriveType));
            ComboBox_Gearbox.ItemsSource = Enum.GetValues(typeof(GearboxType));
            ComboBox_TypeOfEngine.ItemsSource = Enum.GetValues(typeof(EngineType));
            ComboBox_Fuel.ItemsSource = Enum.GetValues(typeof(FuelType));
        }

        private void FillFields()
        {
            TextBox_Brand.Text = _vehicleToEdit.Brand;
            TextBox_Model.Text = _vehicleToEdit.Model;
            TextBox_Generation.Text = _vehicleToEdit.Generation;
            ImagePathString = _vehicleToEdit.ImagePath;
            ImageHelper.UpdateImageControl(Image_Car, ImagePathString);
            ComboBox_Body.SelectedIndex = (int)_vehicleToEdit.Body;
            TextBox_Price.Text = _vehicleToEdit.Price.ToString();
            TextBox_Horsepower.Text = _vehicleToEdit.Horsepower.ToString();
            ComboBox_Drive.SelectedIndex = (int)_vehicleToEdit.Drive;
            ComboBox_Gearbox.SelectedIndex = (int)_vehicleToEdit.Gearbox;
            TextBox_EngineCapacity.Text = _vehicleToEdit.EngineCapacity.ToString();
            ComboBox_TypeOfEngine.SelectedIndex = (int)_vehicleToEdit.TypeOfEngine;
            TextBox_Cylinder.Text = _vehicleToEdit.Cylinder.ToString();
            ComboBox_Fuel.SelectedIndex = (int)_vehicleToEdit.Fuel;
            TextBox_FuelConsumption.Text = _vehicleToEdit.FuelConsumption.ToString();
        }

        private void Button_Save_Click(object sender, RoutedEventArgs e)
        {
            // Валідація через сервіс
            if (!ValidationService.IsNotEmpty(TextBox_Brand.Text) || !ValidationService.IsNotEmpty(TextBox_Model.Text) || !ValidationService.IsNotEmpty(ImagePathString))
            {
                MessageBox.Show("Заповніть текстові поля та фото!");
                return;
            }

            if (!ValidationService.TryParseInt(TextBox_Price.Text, 0, 10000000, out int price) ||
                !ValidationService.TryParseDouble(TextBox_EngineCapacity.Text, 0, 20, out double cap))
            {
                MessageBox.Show("Помилка в числових даних!");
                return;
            }

            // Збереження через сервіс
            VehicleService.ProcessCarSave(_vehicleToEdit, TextBox_Brand.Text, TextBox_Model.Text, TextBox_Generation.Text,
                ImagePathString, ComboBox_Body.SelectedIndex, price, int.Parse(TextBox_Horsepower.Text),
                ComboBox_Drive.SelectedIndex, ComboBox_Gearbox.SelectedIndex, cap,
                ComboBox_TypeOfEngine.SelectedIndex, int.Parse(TextBox_Cylinder.Text),
                ComboBox_Fuel.SelectedIndex, double.Parse(TextBox_FuelConsumption.Text));

            MessageBox.Show(_vehicleToEdit != null ? "Оновлено!" : "Додано!");
            this.Close();
        }

        private void Button_Select_Image_Click(object sender, RoutedEventArgs e)
        {
            string path = ImageHelper.SelectImagePath();
            if (path != null)
            {
                ImagePathString = path;
                ImageHelper.UpdateImageControl(Image_Car, path);
            }
        }
    }
}
