using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace UP_02_01
{
    public partial class Product
    {
        private static readonly Brush HighDiscountBrush = new SolidColorBrush(Color.FromRgb(0xB8, 0x86, 0x0B));
        private static readonly Brush OutOfStockBrush = Brushes.LightBlue;
        public bool IsOutOfStock => Amount <= 0;
        public bool HasDiscount => Discount > 0;
        public bool HasHighDiscount => Discount > 12;
        public double FinalPrice
        {
            get
            {
                if (!HasDiscount) return Price;
                return Price * (1.0 - Discount / 100.0);
            }
        }
        public Brush RowBackground
        {
            get
            {
                if (IsOutOfStock) return OutOfStockBrush;
                if (HasHighDiscount) return HighDiscountBrush;
                return Brushes.Transparent;
            }
        }
        public string ImageP
        {
            get
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                if (string.IsNullOrWhiteSpace(ImageUrl))
                    return Path.Combine(baseDir, "Images", "picture.png");
                string relativePath = ImageUrl.TrimStart('\\', '/');
                string fullPath = Path.Combine(baseDir, "Images", relativePath);
                return File.Exists(fullPath) ? fullPath : Path.Combine(baseDir, "Images", "picture.png");
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !File.Exists(value))
                    return;
                try
                {
                    string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                    string productsFolder = Path.Combine(baseDir, "products");
                    if (!Directory.Exists(productsFolder))
                        Directory.CreateDirectory(productsFolder);
                    if (!string.IsNullOrWhiteSpace(ImageUrl))
                    {
                        string oldFileName = Path.GetFileName(ImageUrl);
                        if (oldFileName != "picture.png")
                        {
                            string oldFullPath = Path.Combine(baseDir, ImageUrl.TrimStart('\\', '/'));
                            if (File.Exists(oldFullPath))
                            {
                                try
                                {
                                    File.Delete(oldFullPath);
                                }
                                catch (IOException)
                                {
                                }
                            }
                        }
                    }
                    string extension = Path.GetExtension(value);
                    if (string.IsNullOrEmpty(extension)) extension = ".png";
                    string newFileName = $"{Guid.NewGuid()}{extension}";
                    string destinationPath = Path.Combine(productsFolder, newFileName);
                    File.Copy(value, destinationPath, true);
                    ImageUrl = $"{newFileName}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении изображения: {ex.Message}");
                }
            }
        }
    }
}

