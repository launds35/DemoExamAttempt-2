using DemoExamAttempt_2.Models;
using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace DemoExamAttempt_2
{
    /// <summary>
    /// Interaction logic for AddEditWindow.xaml
    /// </summary>
    public partial class AddEditWindow : Window
    {
        bool IsEdited;
        int CurrentId;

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
                PhotoLabel.Content += $" ({good.Photo})";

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
                    Photo = null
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
    }
}
