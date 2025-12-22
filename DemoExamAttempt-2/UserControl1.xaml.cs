using DemoExamAttempt_2.Models;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DemoExamAttempt_2
{
    /// <summary>
    /// Interaction logic for UserControl1.xaml
    /// </summary>
    public partial class UserControl1 : UserControl
    {
        public event Action Edited;
        private Good CurrentGood;
        private void RefreshItem()
        {
            Category.Content = CurrentGood.Category + " | " + CurrentGood.Label;
            Description.Content = "Описание: " + CurrentGood.Description;
            Fabric.Content = "Производитель: " + CurrentGood.Fabric;
            Provider.Content = "Поставщик: " + CurrentGood.Provider;
            Discount.Content = CurrentGood.Discount;
            if (CurrentGood.Discount > 15)
            {
                DiscountBorder.Background = (Brush)Application.Current.Resources["DiscountBr"];
            }
            UnitOfMeasure.Content = "Единица измерения: " + CurrentGood.UnitOfMeasure;
            Count.Content = "Количество на складе: " + CurrentGood.Count;

            BasePrice.Text = CurrentGood.Price.ToString();
            if ((CurrentGood.Discount > 0) && (CurrentGood.Discount <= 100))
            {
                double newPrice = CurrentGood.Price - CurrentGood.Price * CurrentGood.Discount / 100;
                NewPrice.Text = newPrice.ToString();
                BasePrice.TextDecorations = TextDecorations.Strikethrough;
                BasePrice.Foreground = Brushes.Red;
            }
            else
            {
                NewPrice.Visibility = Visibility.Collapsed;
            }

            if (!(CurrentGood.Photo is null))
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Pictures", CurrentGood.Photo);

                if (File.Exists(path))
                {
                    BitmapImage bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.UriSource = new Uri(path);
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.EndInit();
                    ImageBox.Source = bmp;
                }
            }
        }
        public UserControl1(Good good, int roleId)
        {
            InitializeComponent();
            CurrentGood = good;
            if (roleId == 1)
            {
                MouseDoubleClick += UserControl_MouseDoubleClick;
            }
            RefreshItem();


        }

        private void UserControl_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            AddEditWindow wnd = new AddEditWindow(
                true, 
                CurrentGood.Id, 
                CurrentGood
            )
            {
                Owner = Application.Current.MainWindow
            };
            wnd.Closed += (s, args) =>
            {
                Edited?.Invoke();
            };
            wnd.ShowDialog();
        }
    }
}
