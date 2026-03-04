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
    public partial class AddECarWindow : Window
    {
        public ECar _vehicleToEdit;
        string ImagePathString = "";

        public AddECarWindow()
        {
            InitializeComponent();
            LoadEnums();
        }

        public AddECarWindow(ECar vehicleToEdit) : this()
        {
            _vehicleToEdit = vehicleToEdit;
            FillFields();
        }

        private void LoadEnums()
        {
            ComboBox_Body.ItemsSource = Enum.GetValues(typeof(VehicleType));
            ComboBox_Drive.ItemsSource = Enum.GetValues(typeof(DriveType));
            ComboBox_Gearbox.ItemsSource = Enum.GetValues(typeof(GearboxType));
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
            TextBox_Range.Text = _vehicleToEdit.Range.ToString();
        }

        private void Button_Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidationService.IsNotEmpty(TextBox_Brand.Text) || !ValidationService.IsNotEmpty(ImagePathString))
            {
                MessageBox.Show("Заповніть назву та оберіть фото!");
                return;
            }

            if (!ValidationService.TryParseInt(TextBox_Price.Text, 0, 10000000, out int price) ||
                !ValidationService.TryParseInt(TextBox_Range.Text, 1, 3000, out int range))
            {
                MessageBox.Show("Помилка у числових даних (ціна або запас ходу)!");
                return;
            }

            VehicleService.ProcessECarSave(_vehicleToEdit, TextBox_Brand.Text, TextBox_Model.Text, TextBox_Generation.Text,
                ImagePathString, ComboBox_Body.SelectedIndex, price, int.Parse(TextBox_Horsepower.Text),
                ComboBox_Drive.SelectedIndex, ComboBox_Gearbox.SelectedIndex, range);

            MessageBox.Show(_vehicleToEdit != null ? "Електрокар оновлено!" : "Електрокар додано!");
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
