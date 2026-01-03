using DemoExamAttempt_2.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DemoExamAttempt_2
{
    /// <summary>
    /// Interaction logic for AddEditWindow.xaml
    /// </summary>
    public partial class AddEditWindow : Window
    {
        private bool IsEdited;
        private int CurrentId;
        private BitmapEncoder Encoder = null;
        private string TargetPath = null;
        private string FileName = null;

        public AddEditWindow(
            bool isEdited, 
            int id, 
            Good good)
        {
            InitializeComponent();
            IsEdited = isEdited;
            CurrentId = id;
            var categories = Crud.GetItems("categories", "category");
            var labels = Crud.GetItems("labels", "label");
            var fabrics = Crud.GetItems("fabrics", "fabric");
            var providers = Crud.GetItems("providers", "provider");
            categories.Insert(0, new ComboBoxItems { Id = 0, Name = "Не выбрано" });
            labels.Insert(0, new ComboBoxItems { Id = 0, Name = "Не выбрано" });
            fabrics.Insert(0, new ComboBoxItems { Id = 0, Name = "Не выбрано" });
            providers.Insert(0, new ComboBoxItems { Id = 0, Name = "Не выбрано" });

            CategoryBox.ItemsSource = categories;
            LabelBox.ItemsSource = labels;
            FabricBox.ItemsSource = fabrics;
            ProviderBox.ItemsSource = providers;

            CategoryBox.DisplayMemberPath = "Name";
            CategoryBox.SelectedValuePath = "Id";
            LabelBox.DisplayMemberPath = "Name";
            LabelBox.SelectedValuePath = "Id";
            FabricBox.DisplayMemberPath = "Name";
            FabricBox.SelectedValuePath = "Id";
            ProviderBox.DisplayMemberPath = "Name";
            ProviderBox.SelectedValuePath = "Id";

            if (IsEdited && !(good is null))
            {
                this.Title = "Редактирование товара";
                AddEditButton.Content = "Редактировать";

                IdLabel.Content = $"ID: {id}";
                ArticleBox.Text = good.Article;
                UnitOfMeasureBox.Text = good.UnitOfMeasure;
                PriceBox.Text = good.Price.ToString();
                DiscountBox.Text = good.Discount.ToString();
                CountBox.Text = good.Count.ToString();
                DescriptionBox.Text = good.Description;
                if (good.Photo != null)
                {
                    PhotoLabel.Content += $" ({good.Photo})";
                }
                else
                {
                    PhotoLabel.Content += $" (Отсутствует)";
                }

                for (int i = 0; i < categories.Count; i++)
                    {
                        if (categories[i].Name == good.Category)
                        {
                            CategoryBox.SelectedIndex = i;
                        }
                    }
                for (int i = 0; i < labels.Count; i++)
                {
                    if (labels[i].Name == good.Label)
                    {
                        LabelBox.SelectedIndex = i;
                    }
                }
                for (int i = 0; i < fabrics.Count; i++)
                {
                    if (fabrics[i].Name == good.Fabric)
                    {
                        FabricBox.SelectedIndex = i;
                    }
                }
                for (int i = 0; i < providers.Count; i++)
                {
                    if (providers[i].Name == good.Provider)
                    {
                        ProviderBox.SelectedIndex = i;
                    }
                }
            }
            else
            {
                this.Title = "Добавление товара";
                IdLabel.Content = $"New ID: {id}";
                DeleteButton.Visibility = Visibility.Collapsed;
                CategoryBox.SelectedIndex = 0;
                LabelBox.SelectedIndex = 0;
                FabricBox.SelectedIndex = 0;
                ProviderBox.SelectedIndex = 0;
            }
        }

        private void Choose_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Title = "Выберите изображение";
                openFileDialog.Filter = "Изображения (*.jpg;*.png)|*.jpg;*.png";
                openFileDialog.Multiselect = false;

                if(openFileDialog.ShowDialog() != true)
                {
                    return;
                }

                string sourcePath = openFileDialog.FileName;
                string pictureDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Pictures");
                Directory.CreateDirectory(pictureDir);

                FileName = $"{CurrentId}.jpg";
                TargetPath = Path.Combine(pictureDir, FileName);

                //Изменение разрешения изображения
                BitmapImage bitmap = new BitmapImage();

                using(FileStream fs = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
                {
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = fs;
                    bitmap.DecodePixelHeight = 200;
                    bitmap.DecodePixelWidth = 300;
                    bitmap.EndInit();
                }

                //Сохранение нового изображения
                Encoder = new JpegBitmapEncoder();

                Encoder.Frames.Add(BitmapFrame.Create(bitmap));

                PhotoLabel.Content = $"Фото ({FileName})";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка работы с файлом", MessageBoxButton.OK, MessageBoxImage.Warning);

            }
        }

        private void AddEditButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var good = new Good
                {
                    Id = CurrentId,
                    Article = ArticleBox.Text,
                    IdLabel = LabelBox.SelectedIndex,
                    Label = ((ComboBoxItems)LabelBox.SelectedItem).Name,
                    UnitOfMeasure = UnitOfMeasureBox.Text,
                    IdCategory = CategoryBox.SelectedIndex,
                    Category = ((ComboBoxItems)CategoryBox.SelectedItem).Name,
                    IdFabric = FabricBox.SelectedIndex,
                    Fabric = ((ComboBoxItems)FabricBox.SelectedItem).Name,
                    IdProvider = ProviderBox.SelectedIndex,
                    Provider = ((ComboBoxItems)ProviderBox.SelectedItem).Name,
                    Price = Convert.ToDouble(PriceBox.Text),
                    Discount = Convert.ToInt32(DiscountBox.Text),
                    Count = Convert.ToInt32(CountBox.Text),
                    Description = DescriptionBox.Text,
                    Photo = FileName
                };

                var result = false;

                if (IsEdited)
                {
                    result = Crud.EditGood(good);
                }
                else
                {
                    result = Crud.AddGood(good);
                }

                if (Encoder != null)
                {
                    using (FileStream fs = new FileStream(TargetPath, FileMode.Create, FileAccess.Write))
                    {
                        Encoder.Save(fs);
                    }
                }

                if (result)
                {
                    MessageBox.Show("Успех!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Ошибка");
            }
            
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Точно хотите удалить?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                Crud.DeleteGood(CurrentId);
                MessageBox.Show("Удалено", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                string targetPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Pictures", $"{CurrentId}.jpg");
                if (File.Exists(targetPath)) 
                {
                    File.Delete(targetPath);
                }
                IdLabel.Content = "";
                ArticleBox.Text = "";
                UnitOfMeasureBox.Text = "";
                PriceBox.Text = "";
                DiscountBox.Text = "";
                CountBox.Text = "";
                DescriptionBox.Text = "";
                PhotoLabel.Content = "";

                CategoryBox.SelectedIndex = 0;
                LabelBox.SelectedIndex = 0;
                FabricBox.SelectedIndex = 0;
                
                ProviderBox.SelectedIndex = 0;
                 
            }
        }

        private void PriceBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if(!char.IsDigit(e.Text, 0) &&  e.Text != ".")
            {
                e.Handled = true;
            }
            TextBox textBox = sender as TextBox;
            if (e.Text == "." && textBox.Text.Contains(".")) 
            {
                e.Handled = true;
            }
        }

        private void DiscountBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0))
            {
                e.Handled = true;
            }
        }

        private void CountBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0))
            {
                e.Handled = true;
            }
        }
    }
}
