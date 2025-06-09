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
    /// Interaction logic for CompareVehicleWindow.xaml
    /// </summary>
    public partial class CompareVehicleWindow : Window
    {
        public CompareVehicleWindow(List<Vehicle> vehicles)
        {
            InitializeComponent();
            if (vehicles.Count < 4)
            {
                TextBox_Name3.Visibility = Visibility.Collapsed;
                TextBox_TheTypeOfVehicle3.Visibility = Visibility.Collapsed;
                TextBox_Body3.Visibility = Visibility.Collapsed;
                Image_Vehicle3.Visibility = Visibility.Collapsed;
                TextBox_Drive3.Visibility = Visibility.Collapsed;
                TextBox_Gearbox3.Visibility = Visibility.Collapsed;
                TextBox_Engine3.Visibility = Visibility.Collapsed;
                TextBox_Fuel3.Visibility = Visibility.Collapsed;
                TextBox_Price3.Visibility = Visibility.Collapsed;
                TextBox_Horsepower3.Visibility = Visibility.Collapsed;
                TextBox_Range3.Visibility = Visibility.Collapsed;
            }
            if (vehicles.Count < 3)
            {
                TextBox_Name2.Visibility = Visibility.Collapsed;
                TextBox_TheTypeOfVehicle2.Visibility = Visibility.Collapsed;
                TextBox_Body2.Visibility = Visibility.Collapsed;
                Image_Vehicle2.Visibility = Visibility.Collapsed;
                TextBox_Drive2.Visibility = Visibility.Collapsed;
                TextBox_Gearbox2.Visibility = Visibility.Collapsed;
                TextBox_Engine2.Visibility = Visibility.Collapsed;
                TextBox_Fuel2.Visibility = Visibility.Collapsed;
                TextBox_Price2.Visibility = Visibility.Collapsed;
                TextBox_Horsepower2.Visibility = Visibility.Collapsed;
                TextBox_Range2.Visibility = Visibility.Collapsed;
            }

            if (vehicles.Count > 1)
            {
                FillVehicle0(vehicles[0]);
                FillVehicle1(vehicles[1]);
            }
            if (vehicles.Count > 2)
                FillVehicle2(vehicles[2]);
            if (vehicles.Count > 3)
                FillVehicle3(vehicles[3]);
            ComparePrice(vehicles);
            CompareHorsepower(vehicles);
            CompareFuel(vehicles);
            CompareRange(vehicles);
        }
        private void ComparePrice(List<Vehicle> vehicles)
        {
            int[] prices = new int[4];
            int count = vehicles.Count;
            for (int i = 0; i < count; i++)
                prices[i] = vehicles[i].Price;
            TextBox[] TextBox_Prices = new TextBox[4];
            TextBox_Prices[0] = TextBox_Price0;
            TextBox_Prices[1] = TextBox_Price1;
            TextBox_Prices[2] = TextBox_Price2;
            TextBox_Prices[3] = TextBox_Price3;
            double[] sorted = new double[count];
            for (int i = 0; i < count; i++)
                sorted[i] = prices[i];
            Array.Sort(sorted);
            for (int i = 0; i < count; i++)
            {
                SolidColorBrush color = Brushes.Black;
                if (prices[i] == sorted[0])
                    color = Brushes.LimeGreen;
                else if (count == 2)
                    color = Brushes.Red;
                else if (count == 3)
                {
                    if (prices[i] == sorted[1])
                        color = Brushes.Red;
                    if (prices[i] == sorted[2])
                        color = Brushes.DarkRed;
                }
                else if (count == 4)
                {
                    if (prices[i] == sorted[1])
                        color = Brushes.LightGreen;
                    if (prices[i] == sorted[2])
                        color = Brushes.Red;
                    if (prices[i] == sorted[3])
                        color = Brushes.DarkRed;
                }
                TextBox_Prices[i].Foreground = color;
            }
        }
        private void CompareHorsepower(List<Vehicle> vehicles)
        {
            int[] horsepower = new int[4];
            int count = vehicles.Count;
            for (int i = 0; i < count; i++)
                horsepower[i] = vehicles[i].Horsepower;
            TextBox[] TextBox_Horsepower = new TextBox[4];
            TextBox_Horsepower[0] = TextBox_Horsepower0;
            TextBox_Horsepower[1] = TextBox_Horsepower1;
            TextBox_Horsepower[2] = TextBox_Horsepower2;
            TextBox_Horsepower[3] = TextBox_Horsepower3;
            double[] sorted = new double[count];
            for (int i = 0; i < count; i++)
                sorted[i] = horsepower[i];
            Array.Sort(sorted);
            Array.Reverse(sorted);
            for (int i = 0; i < count; i++)
            {
                SolidColorBrush color = Brushes.Black;
                if (horsepower[i] == sorted[0])
                    color = Brushes.LimeGreen;
                else if (count == 2)
                    color = Brushes.Red;
                else if (count == 3)
                {
                    if (horsepower[i] == sorted[1])
                        color = Brushes.Red;
                    if (horsepower[i] == sorted[2])
                        color = Brushes.DarkRed;
                }
                else if (count == 4)
                {
                    if (horsepower[i] == sorted[1])
                        color = Brushes.LightGreen;
                    if (horsepower[i] == sorted[2])
                        color = Brushes.Red;
                    if (horsepower[i] == sorted[3])
                        color = Brushes.DarkRed;
                }
                TextBox_Horsepower[i].Foreground = color;
            }
        }
        private void CompareFuel(List<Vehicle> vehicles)
        {
            List<double> fuelValues = new List<double>();
            List<TextBox> TextBox_Fuel = new List<TextBox>();

            TextBox[] allFuelTextBoxes = new TextBox[4];
            allFuelTextBoxes[0] = TextBox_Fuel0;
            allFuelTextBoxes[1] = TextBox_Fuel1;
            allFuelTextBoxes[2] = TextBox_Fuel2;
            allFuelTextBoxes[3] = TextBox_Fuel3;
            for (int i = 0; i < vehicles.Count; i++)
            {
                if (vehicles[i] is Car car)
                {
                    fuelValues.Add(car.FuelConsumption);
                    TextBox_Fuel.Add(allFuelTextBoxes[i]);
                }
            }

            int count = fuelValues.Count;
            double[] sorted = new double[count];
            for (int i = 0; i < count; i++)
                sorted[i] = fuelValues[i];
            Array.Sort(sorted);
            for (int i = 0; i < count; i++)
            {
                SolidColorBrush color = Brushes.Black;
                if (fuelValues[i] == sorted[0])
                    color = Brushes.LimeGreen;
                else if (count == 2)
                    color = Brushes.Red;
                else if (count == 3)
                {
                    if (fuelValues[i] == sorted[1])
                        color = Brushes.Red;
                    if (fuelValues[i] == sorted[2])
                        color = Brushes.DarkRed;
                }
                else if (count == 4)
                {
                    if (fuelValues[i] == sorted[1])
                        color = Brushes.LightGreen;
                    if (fuelValues[i] == sorted[2])
                        color = Brushes.Red;
                    if (fuelValues[i] == sorted[3])
                        color = Brushes.DarkRed;
                }
                TextBox_Fuel[i].Foreground = color;
            }
        }
        private void CompareRange(List<Vehicle> vehicles)
        {
            List<double> rangeValues = new List<double>();
            List<TextBox> TextBox_Range = new List<TextBox>();

            TextBox[] allRangeTextBoxes = new TextBox[4];
            allRangeTextBoxes[0] = TextBox_Range0;
            allRangeTextBoxes[1] = TextBox_Range1;
            allRangeTextBoxes[2] = TextBox_Range2;
            allRangeTextBoxes[3] = TextBox_Range3;
            for (int i = 0; i < vehicles.Count; i++)
            {
                if (vehicles[i] is ECar eCar)
                {
                    rangeValues.Add(eCar.Range);
                    TextBox_Range.Add(allRangeTextBoxes[i]);
                }
                if (vehicles[i] is Hybrid hybrid)
                {
                    rangeValues.Add(hybrid.Range);
                    TextBox_Range.Add(allRangeTextBoxes[i]);
                }
            }

            int count = rangeValues.Count;
            double[] sorted = new double[count];
            for (int i = 0; i < count; i++)
                sorted[i] = rangeValues[i];
            Array.Sort(sorted);
            Array.Reverse(sorted);
            for (int i = 0; i < count; i++)
            {
                SolidColorBrush color = Brushes.Black;
                if (rangeValues[i] == sorted[0])
                    color = Brushes.LimeGreen;
                else if (count == 2)
                    color = Brushes.Red;
                else if (count == 3)
                {
                    if (rangeValues[i] == sorted[1])
                        color = Brushes.Red;
                    if (rangeValues[i] == sorted[2])
                        color = Brushes.DarkRed;
                }
                else if (count == 4)
                {
                    if (rangeValues[i] == sorted[1])
                        color = Brushes.LightGreen;
                    if (rangeValues[i] == sorted[2])
                        color = Brushes.Red;
                    if (rangeValues[i] == sorted[3])
                        color = Brushes.DarkRed;
                }
                TextBox_Range[i].Foreground = color;
            }
        }
        private void FillVehicle0(Vehicle theVehicle)
        {
            string theBrand = VehicleMethods.GetBrand(theVehicle);
            string theModel = VehicleMethods.GetModel(theVehicle);
            string theGeneration = VehicleMethods.GetGeneration(theVehicle);
            TextBox_Name0.Text = $"{theBrand} {theModel} {theGeneration}";

            TextBox_TheTypeOfVehicle0.Text = theVehicle.TheTypeOfVehicle;
            TextBox_Body0.Text = VehicleMethods.GetBody(theVehicle);
            Image_Vehicle0.Source = new BitmapImage(new Uri(theVehicle.ImagePath, UriKind.RelativeOrAbsolute));
            TextBox_Drive0.Text = VehicleMethods.GetDrive(theVehicle);
            TextBox_Gearbox0.Text = VehicleMethods.GetGearbox(theVehicle);
            if (theVehicle is ECar)
                TextBox_Engine0.Text = "-";
            else
                TextBox_Engine0.Text = VehicleMethods.GetEngine(theVehicle);

            string theFuel = VehicleMethods.GetFuel(theVehicle);
            double theFuelConsumption = VehicleMethods.GetFuelConsumption(theVehicle);
            if (theVehicle is ECar)
                TextBox_Fuel0.Text = "-";
            else
                TextBox_Fuel0.Text = $"{theFuel} {theFuelConsumption} л/100 км";
            TextBox_Price0.Text = $"{VehicleMethods.GetPrice(theVehicle)}$";
            TextBox_Horsepower0.Text = $"{VehicleMethods.GetHorsepower(theVehicle)} (к.с.)";
            if (theVehicle is Hybrid || theVehicle is ECar)
                TextBox_Range0.Text = $"Батарея: {VehicleMethods.GetRange(theVehicle)} км";
            else
                TextBox_Range0.Text = "-";
        }
        private void FillVehicle1(Vehicle theVehicle)
        {
            string theBrand = VehicleMethods.GetBrand(theVehicle);
            string theModel = VehicleMethods.GetModel(theVehicle);
            string theGeneration = VehicleMethods.GetGeneration(theVehicle);
            TextBox_Name1.Text = $"{theBrand} {theModel} {theGeneration}";

            TextBox_TheTypeOfVehicle1.Text = theVehicle.TheTypeOfVehicle;
            TextBox_Body1.Text = VehicleMethods.GetBody(theVehicle);
            Image_Vehicle1.Source = new BitmapImage(new Uri(theVehicle.ImagePath, UriKind.RelativeOrAbsolute));
            TextBox_Drive1.Text = VehicleMethods.GetDrive(theVehicle);
            TextBox_Gearbox1.Text = VehicleMethods.GetGearbox(theVehicle);
            if (theVehicle is ECar)
                TextBox_Engine1.Text = "-";
            else
                TextBox_Engine1.Text = VehicleMethods.GetEngine(theVehicle);

            string theFuel = VehicleMethods.GetFuel(theVehicle);
            double theFuelConsumption = VehicleMethods.GetFuelConsumption(theVehicle);
            if (theVehicle is ECar)
                TextBox_Fuel1.Text = "-";
            else
                TextBox_Fuel1.Text = $"{theFuel} {theFuelConsumption} л/100 км";
            TextBox_Price1.Text = $"{VehicleMethods.GetPrice(theVehicle)}$";
            TextBox_Horsepower1.Text = $"{VehicleMethods.GetHorsepower(theVehicle)} (к.с.)";
            if (theVehicle is Hybrid || theVehicle is ECar)
                TextBox_Range1.Text = $"Батарея: {VehicleMethods.GetRange(theVehicle)} км";
            else
                TextBox_Range1.Text = "-";
        }
        private void FillVehicle2(Vehicle theVehicle)
        {
            string theBrand = VehicleMethods.GetBrand(theVehicle);
            string theModel = VehicleMethods.GetModel(theVehicle);
            string theGeneration = VehicleMethods.GetGeneration(theVehicle);
            TextBox_Name2.Text = $"{theBrand} {theModel} {theGeneration}";

            TextBox_TheTypeOfVehicle2.Text = theVehicle.TheTypeOfVehicle;
            TextBox_Body2.Text = VehicleMethods.GetBody(theVehicle);
            Image_Vehicle2.Source = new BitmapImage(new Uri(theVehicle.ImagePath, UriKind.RelativeOrAbsolute));
            TextBox_Drive2.Text = VehicleMethods.GetDrive(theVehicle);
            TextBox_Gearbox2.Text = VehicleMethods.GetGearbox(theVehicle);
            if (theVehicle is ECar)
                TextBox_Engine2.Text = "-";
            else
                TextBox_Engine2.Text = VehicleMethods.GetEngine(theVehicle);

            string theFuel = VehicleMethods.GetFuel(theVehicle);
            double theFuelConsumption = VehicleMethods.GetFuelConsumption(theVehicle);
            if (theVehicle is ECar)
                TextBox_Fuel2.Text = "-";
            else
                TextBox_Fuel2.Text = $"{theFuel} {theFuelConsumption} л/100 км";
            TextBox_Price2.Text = $"{VehicleMethods.GetPrice(theVehicle)}$";
            TextBox_Horsepower2.Text = $"{VehicleMethods.GetHorsepower(theVehicle)} (к.с.)";
            if (theVehicle is Hybrid || theVehicle is ECar)
                TextBox_Range2.Text = $"Батарея: {VehicleMethods.GetRange(theVehicle)} км";
            else
                TextBox_Range2.Text = "-";
        }
        private void FillVehicle3(Vehicle theVehicle)
        {
            string theBrand = VehicleMethods.GetBrand(theVehicle);
            string theModel = VehicleMethods.GetModel(theVehicle);
            string theGeneration = VehicleMethods.GetGeneration(theVehicle);
            TextBox_Name3.Text = $"{theBrand} {theModel} {theGeneration}";

            TextBox_TheTypeOfVehicle3.Text = theVehicle.TheTypeOfVehicle;
            TextBox_Body3.Text = VehicleMethods.GetBody(theVehicle);
            Image_Vehicle3.Source = new BitmapImage(new Uri(theVehicle.ImagePath, UriKind.RelativeOrAbsolute));
            TextBox_Drive3.Text = VehicleMethods.GetDrive(theVehicle);
            TextBox_Gearbox3.Text = VehicleMethods.GetGearbox(theVehicle);
            if (theVehicle is ECar)
                TextBox_Engine3.Text = "-";
            else
                TextBox_Engine3.Text = VehicleMethods.GetEngine(theVehicle);

            string theFuel = VehicleMethods.GetFuel(theVehicle);
            double theFuelConsumption = VehicleMethods.GetFuelConsumption(theVehicle);
            if (theVehicle is ECar)
                TextBox_Fuel3.Text = "-";
            else
                TextBox_Fuel3.Text = $"{theFuel} {theFuelConsumption} л/100 км";
            TextBox_Price3.Text = $"{VehicleMethods.GetPrice(theVehicle)}$";
            TextBox_Horsepower3.Text = $"{VehicleMethods.GetHorsepower(theVehicle)} (к.с.)";
            if (theVehicle is Hybrid || theVehicle is ECar)
                TextBox_Range3.Text = $"Батарея: {VehicleMethods.GetRange(theVehicle)} км";
            else
                TextBox_Range3.Text = "-";
        }
    }
}
