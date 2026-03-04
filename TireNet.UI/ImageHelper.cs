using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.Windows.Controls;

namespace TireNet.UI
{
    public static class ImageHelper
    {
        public static string SelectImagePath()
        {
            OpenFileDialog select_image = new OpenFileDialog();
            select_image.Filter = "Image (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

            if (select_image.ShowDialog() == true)
            {
                return select_image.FileName;
            }

            return null;
        }
        public static void UpdateImageControl(Image imageControl, string path)
        {
            if (string.IsNullOrEmpty(path)) return;

            BitmapImage image = new BitmapImage();
            image.BeginInit();
            image.UriSource = new Uri(path);
            image.EndInit();
            imageControl.Source = image;
        }
    }
}
