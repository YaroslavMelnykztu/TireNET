using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Globalization;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using TireNet.data;


namespace TireNet.UI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<Vehicle> vehicles { get; set; }
        public Person CurrentUser { get; set; }
        private int SortClick = 0;

        private List<Vehicle> OriginalList;
        private List<Vehicle> CurrentList;
        public MainWindow()
        {
            TireNet.data.DataBase.Initialize();
            TireNet.data.DataBase.InitializeUsers();

            InitializeComponent();

            Image_ArrowUp.Visibility = Visibility.Collapsed;
            Image_ArrowDown.Visibility = Visibility.Collapsed;
            Button_Search_Deny.Visibility = Visibility.Collapsed;

            List<Vehicle> ListVehicles = DataBase.LoadVehicles();
            VehicleItemsControl.ItemsSource = ListVehicles;
            OriginalList = ListVehicles;
            CurrentList = new List<Vehicle>(OriginalList);
            VehicleItemsControl.ItemsSource = new List<Vehicle>(OriginalList);

            Button_Exit.Visibility = Visibility.Collapsed;
            Button_Add.Visibility = Visibility.Collapsed;
            RadioButton_Car.Visibility = Visibility.Collapsed;
            RadioButton_ECar.Visibility = Visibility.Collapsed;
            RadioButton_Hybrid.Visibility = Visibility.Collapsed;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            System.Globalization.CultureInfo customCulture = (System.Globalization.CultureInfo)
                        System.Threading.Thread.CurrentThread.CurrentCulture.Clone();
            customCulture.NumberFormat.NumberDecimalSeparator = ".";
            System.Threading.Thread.CurrentThread.CurrentCulture = customCulture;
        }

        private void Button_Add_Click(object sender, RoutedEventArgs e)
        {
            if (RadioButton_Car.IsChecked == true)
            {
                AddCarWindow window = new AddCarWindow();
                window.Show();
            }
            else if (RadioButton_ECar.IsChecked == true)
            {
                AddECarWindow window = new AddECarWindow();
                window.Show();
            }
            else if (RadioButton_Hybrid.IsChecked == true)
            {
                AddHybridWindow window = new AddHybridWindow();
                window.Show();
            }
            else 
            {
                MessageBox.Show("Перевірте, будь ласка, чи Ви обрали тип авто, який хочете додати", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return; 
            }
        }

        private List<Vehicle> SortList(int field, bool sortType)
        {
            List<Vehicle> sortedList = new List<Vehicle>(CurrentList);
            switch (field) 
            {
                case 0: 
                    if (sortType)
                        sortedList.Sort((a, b) => string.Compare(a.Brand, b.Brand));
                    else
                        sortedList.Sort((a, b) => string.Compare(b.Brand, a.Brand));
                    break;
                case 1:
                    if (sortType)
                        sortedList.Sort((a, b) => a.Price.CompareTo(b.Price));
                    else
                        sortedList.Sort((a, b) => b.Price.CompareTo(a.Price));
                    break;
                case 2:
                    if (sortType)
                        sortedList.Sort((a, b) => a.Horsepower.CompareTo(b.Horsepower));
                    else
                        sortedList.Sort((a, b) => b.Horsepower.CompareTo(a.Horsepower));
                    break;
                default:
                    MessageBox.Show("Помилка вибору типу сортування!", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                    break;
            }
            return sortedList;
        }
        private void Button_Sort_Click(object sender, RoutedEventArgs e)
        {
            int index = Combobox_Sort.SelectedIndex;
            if (index < 0)
            {
                MessageBox.Show("Оберіть тип сортування", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (CurrentList == null || CurrentList.Count == 0)
            {
                MessageBox.Show("Список порожній", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            List<Vehicle> sortedList;
            bool boolValue;
            switch (SortClick)
            {
                case 0:
                    boolValue = true;
                    sortedList = SortList(index, boolValue);
                    SortClick = 1;
                    Image_ArrowUp.Visibility = Visibility.Hidden;
                    Image_Arrows.Visibility = Visibility.Hidden;
                    Image_ArrowDown.Visibility = Visibility.Visible;
                    break;
                case 1:
                    boolValue = false;
                    sortedList = SortList(index, boolValue);
                    SortClick = 2;
                    Image_ArrowUp.Visibility = Visibility.Visible;
                    Image_Arrows.Visibility = Visibility.Hidden;
                    Image_ArrowDown.Visibility = Visibility.Hidden;
                    break;
                default:
                    sortedList = new List<Vehicle>(CurrentList);
                    SortClick = 0;
                    Image_ArrowUp.Visibility = Visibility.Hidden;
                    Image_Arrows.Visibility = Visibility.Visible;
                    Image_ArrowDown.Visibility = Visibility.Hidden;
                    break;
            }
            VehicleItemsControl.ItemsSource = null;
            VehicleItemsControl.ItemsSource = sortedList;
        }

        private void VehicleItemsControl_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            FrameworkElement element = e.OriginalSource as FrameworkElement;
            if (element != null)
            {
                Vehicle selectedVehicle = element.DataContext as Vehicle;
                if (selectedVehicle != null)
                {
                    VehicleDetailsWindow vehicleDetailsWindow = new VehicleDetailsWindow(selectedVehicle, CurrentUser);
                    vehicleDetailsWindow.Show();
                }
            }
        }

        private void Button_Update_Click(object sender, RoutedEventArgs e)
        {
            List<Vehicle> ListVehicles = DataBase.LoadVehicles();
            OriginalList = ListVehicles;
            CurrentList = new List<Vehicle>(OriginalList);
            VehicleItemsControl.ItemsSource = null;
            VehicleItemsControl.ItemsSource = new List<Vehicle>(OriginalList);
        }
        private void SearchVehicles(string query)
        {
            bool ok;
            int minPrice = 0, maxPrice = int.MaxValue;
            if (!string.IsNullOrWhiteSpace(TextBox_PriceFrom.Text))
            {
                ok = int.TryParse(TextBox_PriceFrom.Text, out minPrice);
                if (!ok || minPrice < 0 || minPrice > maxPrice)
                {
                    MessageBox.Show("Перевірте, будь ласка, Ваше мінімальне значення ціни!", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            if (!string.IsNullOrWhiteSpace(TextBox_PriceTo.Text))
            {
                ok = int.TryParse(TextBox_PriceTo.Text, out maxPrice);
                if (!ok || maxPrice < 0 || minPrice > maxPrice || maxPrice > 10000000)
                {
                    MessageBox.Show("Перевірте, будь ласка, Ваше максимальне значення ціни!", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            int minHorsepower = 0, maxHorsepower = int.MaxValue;
            if (!string.IsNullOrWhiteSpace(TextBox_HorsepowerFrom.Text))
            {
                ok = int.TryParse(TextBox_HorsepowerFrom.Text, out minHorsepower);
                if (!ok || minHorsepower < 0 || minHorsepower > maxHorsepower)
                {
                    MessageBox.Show("Перевірте, будь ласка, Ваше мінімальне значення потужності!", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            if (!string.IsNullOrWhiteSpace(TextBox_HorsepowerTo.Text))
            {
                ok = int.TryParse(TextBox_HorsepowerTo.Text, out maxHorsepower);
                if (!ok || maxHorsepower < 0 || minHorsepower > maxHorsepower || maxHorsepower > 10000)
                {
                    MessageBox.Show("Перевірте, будь ласка, Ваше мінімальне значення потужності!", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            bool CarIsAllowed = false;
            bool ECarIsAllowed = false;
            bool HybridIsAllowed = false;
            if (CheckBox_Car.IsChecked == true)
                CarIsAllowed = true;
            if (CheckBox_ECar.IsChecked == true)
                ECarIsAllowed = true;
            if (CheckBox_Hybrid.IsChecked == true)
                HybridIsAllowed = true;
            if (query != null)
            {
                query = query.Trim();
                query = query.ToLower();
            }
            else query = "";
            string[] parts;
            if (string.IsNullOrWhiteSpace(query))
                parts = new string[0];
            else parts = query.Split(' ');

            Dictionary<string, string> bodyTranslations = new Dictionary<string, string>()
            {
                { "Sedan", "седан" },
                { "Wagon", "універсал" },
                { "Coupe", "купе" },
                { "Hatchback", "хетчбек" },
                { "Bus", "автобус" },
                { "Minivan", "мінівен" },
                { "Pickup", "пікап" },
                { "Truck", "вантажівка" },
                { "SUV", "позашляховик" }
            };
            Dictionary<string, string> driveTranslations = new Dictionary<string, string>()
            {
                { "AWD", "повний привід" },
                { "RWD", "задній привід" },
                { "FWD", "передній привід" }
            };
            Dictionary<string, List<string>> gearboxTranslations = new Dictionary<string, List<string>>()
            {
                { "Auto", new List<string> { "автоматична коробка передач", "акпп", "auto", "automatical gearbox" } },
                { "Manual", new List<string> { "механіка", "механічна коробка передач", "мкпп", "manual gearbox" } }
            };
            Dictionary<string, string> fuelTranslations = new Dictionary<string, string>()
            {
                { "Petrol", "бензин" },
                { "Diesel", "дизель" }
            };
            List<Vehicle> filteredList = new List<Vehicle>();
            foreach (Vehicle vehicle in OriginalList)
            {
                if (vehicle.Price < minPrice || vehicle.Price > maxPrice)
                    continue;
                if (vehicle.Horsepower < minHorsepower || vehicle.Horsepower > maxHorsepower)
                    continue;
                if (vehicle.TheTypeOfVehicle == "Авто на ДВЗ" && !CarIsAllowed)
                    continue;
                if (vehicle.TheTypeOfVehicle == "Електрокар" && !ECarIsAllowed)
                    continue;
                if (vehicle.TheTypeOfVehicle == "Гібридний авто" && !HybridIsAllowed)
                    continue;
                bool allMatch = true;
                foreach (string part in parts)
                {
                    bool match = false;
                    if (vehicle.Brand != null && vehicle.Brand.ToLower().Contains(part)) 
                        match = true;
                    if (vehicle.Model != null && vehicle.Model.ToLower().Contains(part))
                        match = true;
                    if (vehicle.Generation != null && vehicle.Generation.ToLower().Contains(part))
                        match = true;
                    string bodyKey = vehicle.Body.ToString();
                    string bodyENG = bodyKey.ToLower();
                    string bodyUKR = "";
                    if (bodyTranslations.ContainsKey(vehicle.Body.ToString()))
                        bodyUKR = bodyTranslations[vehicle.Body.ToString()];
                    if (bodyENG.Contains(part) || bodyUKR.Contains(part))
                        match = true;


                    string driveKey = vehicle.Drive.ToString();
                    string driveENG = driveKey.ToLower();
                    string driveUKR = "";
                    if (driveTranslations.ContainsKey(vehicle.Drive.ToString()))
                        driveUKR = driveTranslations[vehicle.Drive.ToString()];
                    if (driveENG.Contains(part) || driveUKR.Contains(part))
                        match = true;
                    foreach (KeyValuePair<string, List<string>> gearbox in gearboxTranslations)
                    {
                        foreach (string keyword in gearbox.Value)
                        {
                            if (keyword.ToLower().Contains(part) || part.Contains(keyword.ToLower()))
                            {
                                if (vehicle.Gearbox.ToString().ToLower().Contains(gearbox.Key.ToLower()))
                                {
                                    match = true;
                                    break;
                                }
                            }
                        }
                        if (match)
                            break;
                    }
                    if (part.Length >= 2 && char.IsLetter(part[0]) && int.TryParse(part.Substring(1), out int cylinder))
                    {
                        string typeOfEngine = part[0].ToString().ToUpper();
                        if (vehicle is Car car)
                        {
                            if (car.TypeOfEngine.ToString().ToUpper() == typeOfEngine && car.Cylinder == cylinder)
                                match = true;
                        }
                        if (vehicle is Hybrid hybrid)
                        {
                            if (hybrid.TypeOfEngine.ToString().ToUpper() == typeOfEngine && hybrid.Cylinder == cylinder)
                                match = true;
                        }
                    }
                    if (vehicle is Car car1)
                    {
                        if (car1.TypeOfEngine.ToString().ToLower().Contains("wankel") || car1.TypeOfEngine.ToString().ToLower().Contains("роторний"))
                            match = true;
                    }
                    if (vehicle is Hybrid hybrid1)
                    {
                        if (hybrid1.TypeOfEngine.ToString().ToLower().Contains("wankel") || hybrid1.TypeOfEngine.ToString().ToLower().Contains("роторний"))
                            match = true;
                    }
                    if (vehicle is Car car2)
                    {
                        if (car2.EngineCapacity.ToString().ToLower().Contains(part))
                            match = true;
                    }
                    if (vehicle is Hybrid hybrid2)
                    {
                        if (hybrid2.EngineCapacity.ToString().ToLower().Contains(part))
                            match = true;
                    }
                    if (vehicle is Car car3)
                    {
                        if (car3.FuelConsumption.ToString().ToLower().Contains(part))
                            match = true;
                    }
                    if (vehicle is Hybrid hybrid3)
                    {
                        if (hybrid3.FuelConsumption.ToString().ToLower().Contains(part))
                            match = true;
                    }
                    if (vehicle is Car car4)
                    {
                        string fuelKey = car4.Fuel.ToString();
                        string fuelENG = fuelKey.ToString();
                        string fuelUKR = "";
                        if (fuelTranslations.ContainsKey(car4.Fuel.ToString()))
                            fuelUKR = fuelTranslations[car4.Fuel.ToString()];
                        if (fuelENG.Contains(part) || fuelUKR.Contains(part))
                            match = true;
                    }
                    if (vehicle is Hybrid hybrid4)
                    {
                        string fuelKey = hybrid4.Fuel.ToString();
                        string fuelENG = fuelKey.ToString();
                        string fuelUKR = "";
                        if (fuelTranslations.ContainsKey(hybrid4.Fuel.ToString()))
                            fuelUKR = fuelTranslations[hybrid4.Fuel.ToString()];
                        if (fuelENG.Contains(part) || fuelUKR.Contains(part))
                            match = true;
                    }
                    if (vehicle is Hybrid hybrid5)
                    {
                        if (hybrid5.Range.ToString().ToLower().Contains(part))
                            match = true;
                    }
                    if (vehicle is ECar eCar)
                    {
                        if (eCar.Range.ToString().ToLower().Contains(part))
                            match = true;
                    }
                    if (!match)
                    {
                        allMatch = false;
                        break;
                    }
                }
                if (allMatch)
                {
                    filteredList.Add(vehicle);
                }
            }
            VehicleItemsControl.ItemsSource = filteredList;
            CurrentList = filteredList;
        }
        private void Button_Search_Click(object sender, RoutedEventArgs e)
        {
            Button_Search_Deny.Visibility = Visibility.Visible;
            string search = TextBox_Search.Text;
            SearchVehicles(search);
        }

        private void Button_Search_Deny_Click(object sender, RoutedEventArgs e)
        {
            Button_Search_Deny.Visibility = Visibility.Collapsed;
            VehicleItemsControl.ItemsSource = OriginalList;
            CurrentList = new List<Vehicle>(OriginalList);
        }

        private void Button_Search_Clear_Click(object sender, RoutedEventArgs e)
        {
            TextBox_Search.Clear();
            TextBox_PriceFrom.Clear();
            TextBox_PriceTo.Clear();
            TextBox_HorsepowerFrom.Clear();
            TextBox_HorsepowerTo.Clear();
            CheckBox_Car.IsChecked = true;
            CheckBox_ECar.IsChecked = true;
            CheckBox_Hybrid.IsChecked = true;
            Button_Search_Deny.Visibility = Visibility.Collapsed;
            VehicleItemsControl.ItemsSource = OriginalList;
            CurrentList = new List<Vehicle>(OriginalList);
        }

        private void Button_Compare_Click(object sender, RoutedEventArgs e)
        {
            List<Vehicle> selectedVehicles = new List<Vehicle>();
            foreach (Vehicle vehicle in CurrentList)
            {
                if (vehicle.IsSelected)
                    selectedVehicles.Add(vehicle);
            }
            if (selectedVehicles.Count > 4 || selectedVehicles.Count < 2)
            {
                MessageBox.Show("Оберіть, будь ласка, від 2-ох до 4-ох авто для порівняння", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            CompareVehicleWindow compareWindow = new CompareVehicleWindow(selectedVehicles);
            compareWindow.Show();
        }

        private void Button_Login_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow window = new LoginWindow();
            bool? result = window.ShowDialog();
            if (result == true)
            {
                CurrentUser = window.LoggedUser;
                MessageBox.Show($"Вітаємо, {CurrentUser.Name}, Ви увійшли", "Вітання!", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
                MessageBox.Show("Ви не увійшли в акаунт", "Повідомлення!", MessageBoxButton.OK, MessageBoxImage.Warning);
            if (CurrentUser != null && CurrentUser.Role == UserType.Admin)
            {
                Button_Add.Visibility = Visibility.Visible;
                RadioButton_Car.Visibility = Visibility.Visible;
                RadioButton_ECar.Visibility = Visibility.Visible;
                RadioButton_Hybrid.Visibility = Visibility.Visible;
            }
            if (CurrentUser != null)
            {
                Button_Exit.Visibility = Visibility.Visible;
                Button_Login.Visibility = Visibility.Collapsed;
            }
        }

        private void Button_Exit_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Ви точно хочете вийти з акаунту?", "Застереження!", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                Button_Add.Visibility = Visibility.Collapsed;
                RadioButton_Car.Visibility = Visibility.Collapsed;
                RadioButton_ECar.Visibility = Visibility.Collapsed;
                RadioButton_Hybrid.Visibility = Visibility.Collapsed;
                CurrentUser = null;
                Button_Exit.Visibility = Visibility.Collapsed;
                Button_Login.Visibility = Visibility.Visible;
                MessageBox.Show($"Ви вийшли з акаунту", "Повідомлення!", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else return;
        }
    }
}
