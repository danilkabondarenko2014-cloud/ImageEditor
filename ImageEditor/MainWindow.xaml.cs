using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using Emgu.CV;
using Emgu.CV.Structure;

namespace ImageEditor
{
    public partial class MainWindow : Window
    {
        
        private Image<Bgr, byte>? currentImage;
        
        private Image<Bgr, byte>? previousImage;

        public MainWindow()
        {
            InitializeComponent();

            
            BrightnessSlider.Value = 0;
            ContrastSlider.Value = 1;
            RedSlider.Value = 0;
            GreenSlider.Value = 0;
            BlueSlider.Value = 0;
        }

        
        private BitmapSource? ToBitmapSource(Image<Bgr, byte>? image)
        {
            if (image == null) return null;

            var mat = image.Mat;
            return BitmapSource.Create(
                mat.Width,
                mat.Height,
                96d,
                96d,
                PixelFormats.Bgr24,
                null,
                mat.DataPointer,
                mat.Step * mat.Height,
                mat.Step);
        }

        
        private void SaveState()
        {
            if (currentImage != null)
            {
                previousImage = currentImage.Clone();
            }
        }

        
        private void UpdateDisplay()
        {
            if (currentImage != null)
            {
                MainImage.Source = ToBitmapSource(currentImage);
            }
        }

        
        private void Undo()
        {
            if (previousImage != null)
            {
                currentImage = previousImage.Clone();
                UpdateDisplay();
            }
        }

        
        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp";
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    SaveState();
                    currentImage = new Image<Bgr, byte>(dialog.FileName);
                    UpdateDisplay();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки: " + ex.Message);
                }
            }
        }

        
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Нет изображения для сохранения");
                return;
            }

            var dialog = new SaveFileDialog();
            dialog.Filter = "JPEG Image|*.jpg|PNG Image|*.png";
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    currentImage.Save(dialog.FileName);
                    MessageBox.Show("Изображение сохранено!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message);
                }
            }
        }

        
        private void UndoButton_Click(object sender, RoutedEventArgs e)
        {
            Undo();
        }

        
        private void InvertButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentImage == null) return;

            SaveState();
            var result = currentImage.Clone();

            for (int y = 0; y < result.Rows; y++)
            {
                for (int x = 0; x < result.Cols; x++)
                {
                    Bgr pixel = result[y, x];
                    pixel.Blue = (byte)(255 - pixel.Blue);
                    pixel.Green = (byte)(255 - pixel.Green);
                    pixel.Red = (byte)(255 - pixel.Red);
                    result[y, x] = pixel;
                }
            }

            currentImage = result;
            UpdateDisplay();
        }

        
        private void GrayAvgButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentImage == null) return;

            SaveState();
            var result = currentImage.Clone();

            for (int y = 0; y < result.Rows; y++)
            {
                for (int x = 0; x < result.Cols; x++)
                {
                    Bgr pixel = result[y, x];
                    byte gray = (byte)((pixel.Blue + pixel.Green + pixel.Red) / 3);
                    pixel.Blue = gray;
                    pixel.Green = gray;
                    pixel.Red = gray;
                    result[y, x] = pixel;
                }
            }

            currentImage = result;
            UpdateDisplay();
        }

        
        private void GrayLumaButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentImage == null) return;

            SaveState();
            var result = currentImage.Clone();

            for (int y = 0; y < result.Rows; y++)
            {
                for (int x = 0; x < result.Cols; x++)
                {
                    Bgr pixel = result[y, x];
                    byte gray = (byte)(pixel.Red * 0.299 + pixel.Green * 0.587 + pixel.Blue * 0.114);
                    pixel.Blue = gray;
                    pixel.Green = gray;
                    pixel.Red = gray;
                    result[y, x] = pixel;
                }
            }

            currentImage = result;
            UpdateDisplay();
        }

        
        private void ApplyBrightnessContrastButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentImage == null) return;

            SaveState();
            int brightness = (int)Math.Round(BrightnessSlider.Value);
            double contrast = ContrastSlider.Value;
            var result = currentImage.Clone();

            for (int y = 0; y < result.Rows; y++)
            {
                for (int x = 0; x < result.Cols; x++)
                {
                    Bgr pixel = result[y, x];

                    int b = (int)Math.Round(pixel.Blue * contrast) + brightness;
                    int g = (int)Math.Round(pixel.Green * contrast) + brightness;
                    int r = (int)Math.Round(pixel.Red * contrast) + brightness;

                    pixel.Blue = (byte)Math.Max(0, Math.Min(255, b));
                    pixel.Green = (byte)Math.Max(0, Math.Min(255, g));
                    pixel.Red = (byte)Math.Max(0, Math.Min(255, r));

                    result[y, x] = pixel;
                }
            }

            currentImage = result;
            UpdateDisplay();
        }

        
        private void ApplyChannelsButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentImage == null) return;

            SaveState();
            int rDelta = (int)Math.Round(RedSlider.Value);
            int gDelta = (int)Math.Round(GreenSlider.Value);
            int bDelta = (int)Math.Round(BlueSlider.Value);
            var result = currentImage.Clone();

            for (int y = 0; y < result.Rows; y++)
            {
                for (int x = 0; x < result.Cols; x++)
                {
                    Bgr pixel = result[y, x];

                    int b = (int)(pixel.Blue + bDelta);
                    int g = (int)(pixel.Green + gDelta);
                    int r = (int)(pixel.Red + rDelta);

                    pixel.Blue = (byte)Math.Max(0, Math.Min(255, b));
                    pixel.Green = (byte)Math.Max(0, Math.Min(255, g));
                    pixel.Red = (byte)Math.Max(0, Math.Min(255, r));

                    result[y, x] = pixel;
                }
            }

            currentImage = result;
            UpdateDisplay();
        }
    }
}