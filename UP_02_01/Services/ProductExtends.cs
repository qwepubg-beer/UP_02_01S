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
        private static readonly Brush HighDiscountBrush = new SolidColorBrush(Color.FromRgb(0xFF, 0xDE, 0xAD));
        private static readonly Brush OutOfStockBrush = Brushes.LightBlue;
        public bool IsOutOfStock => Amount <= 0;
        public bool HasDiscount => Discount > 0;
        public bool HasHighDiscount => Discount > 17;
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

                string fullPath = Path.Combine(baseDir, "Images", Path.GetFileName(ImageUrl));
                return File.Exists(fullPath) ? fullPath : Path.Combine(baseDir, "Images", "picture.png");
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !File.Exists(value))
                    return;

                try
                {
                    string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                    string imagesFolder = Path.Combine(baseDir, "Images");
                    if (!Directory.Exists(imagesFolder))
                        Directory.CreateDirectory(imagesFolder);

                    // удалить старое (кроме дефолтной картинки)
                    if (!string.IsNullOrWhiteSpace(ImageUrl) && Path.GetFileName(ImageUrl) != "picture.png")
                    {
                        string oldFullPath = Path.Combine(imagesFolder, Path.GetFileName(ImageUrl));
                        if (File.Exists(oldFullPath))
                        {
                            try { File.Delete(oldFullPath); }
                            catch (IOException) { /* файл занят — пропускаем */ }
                        }
                    }

                    string extension = Path.GetExtension(value);
                    if (string.IsNullOrEmpty(extension)) extension = ".png";

                    string newFileName = $"{Guid.NewGuid()}{extension}";
                    string destinationPath = Path.Combine(imagesFolder, newFileName);

                    File.Copy(value, destinationPath, overwrite: true);
                    ImageUrl = newFileName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении изображения: {ex.Message}");
                }
            }
        }
    }
}
