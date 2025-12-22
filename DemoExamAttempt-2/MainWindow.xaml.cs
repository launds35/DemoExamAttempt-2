using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using DemoExamAttempt_2.Models;


namespace DemoExamAttempt_2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    
    public partial class MainWindow : Window
    {
        private User CurrentUser {  get; set; }
        public List<Good> Goods { get; set; }
        private ICollectionView goodsView;

        public MainWindow(User user)
        {
            InitializeComponent();
            CurrentUser = user;
            Goods = Crud.GetGoods();
            goodsView = CollectionViewSource.GetDefaultView(Goods);
            goodsView.Filter += FilterGood;
            LoadGoods();
            if (CurrentUser == null)
            {
                FullNameLabel.Visibility = Visibility.Collapsed;
                AddButton.Visibility = Visibility.Collapsed;
                ExitButton.Content = "Назад";
                this.Title = "Главное окно (Гость)";
                Search.Visibility = Visibility.Collapsed;
                Filter.Visibility = Visibility.Collapsed;
                Sorting.Visibility = Visibility.Collapsed;
            }
            else 
            {
                FullNameLabel.Content = CurrentUser.Surname + " " + CurrentUser.Name + " " + CurrentUser.LastName;
                InitRoleComponents();
                InitFilterBox();

            }
        }

        
        public int GetNextId()
        {
            return Crud.GetMaxId() + 1; 
        }

        private void InitFilterBox()
        {
            List<ComboBoxItems> items = new List<ComboBoxItems>();
            items.Insert(0, new ComboBoxItems { Id = 0, Name = "Все поставщики" });
            List<int> added = new List<int>();

            foreach (Good good in Goods)
            {
                if(!added.Contains(good.IdProvider))
                {
                    added.Add(good.IdProvider);
                    items.Add(new ComboBoxItems
                    {
                        Id = good.IdProvider,
                        Name = good.Provider,
                    });
                }
                
            }
            Filter.ItemsSource = items;
            Filter.DisplayMemberPath = "Name";
            Filter.SelectedValuePath = "Id";
            Filter.SelectedIndex = 0;
        }
        private bool FilterGood(object obj)
        {
            if(!(obj is Good good))
                return false;
            string search = Search.Text?.ToLower();

            bool searchMatch = string.IsNullOrWhiteSpace(search) ||
                good.Category?.ToLower().Contains(search) == true ||
                good.Fabric?.ToLower().Contains(search) == true ||
                good.Description?.ToLower().Contains(search) == true ||
                good.Provider?.ToLower().Contains(search) == true ||
                good.Label?.ToLower().Contains(search) == true ||
                good.Article?.ToLower().Contains(search) == true;

            bool providerMatch = true;

            if(Filter.SelectedItem is ComboBoxItems selectedProvider)
            {
                if(selectedProvider.Id == 0)
                {
                    providerMatch = true;
                }
                else
                {
                    providerMatch = good.Provider == selectedProvider.Name;
                }
            }

            return searchMatch && providerMatch;
        }
        public void AddGood(object obj)
        {
            if (!(obj is Good good))
                return; 

            Goods.Add(good);
        }
        private void LoadGoods()
        {
            if(!(Goods is null)){

                ItemsPanel.Children.Clear();
                foreach (Good good in goodsView)
                {
                    var item = new UserControl1(good, CurrentUser is null ? 0 : CurrentUser.RoleId);
                    item.Edited += RefreshGoods;
                    ItemsPanel.Children.Add(item);
                }
            }
            else
            {
                Goods = Crud.GetGoods();
            }
            
        }

        private void RefreshGoods()
        {
            if (!(Goods is null))
            {
                Goods = Crud.GetGoods();
                ItemsPanel.Children.Clear();
                foreach (Good good in Goods)
                {
                    var item = new UserControl1(good, CurrentUser is null ? 0 : CurrentUser.RoleId);
                    item.Edited += RefreshGoods;
                    ItemsPanel.Children.Add(item);
                }
            }

        }

        private void InitRoleComponents()
        {
            if (CurrentUser.RoleId == 1) 
            {
                this.Title = "Главное окно (Администратор)";
            }
            else if (CurrentUser.RoleId == 2)
            {
                this.Title = "Главное окно (Менеджер)";
                AddButton.Visibility = Visibility.Collapsed;
            }
            else if (CurrentUser.RoleId == 3)
            {
                this.Title = "Главное окно (Авторизированный клиент)";
                Search.Visibility = Visibility.Collapsed;
                Filter.Visibility = Visibility.Collapsed;
                Sorting.Visibility = Visibility.Collapsed;
                AddButton.Visibility = Visibility.Collapsed;
            }
        }
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AddEditWindow wnd = new AddEditWindow(false, GetNextId(), null)
            {
                Owner = Application.Current.MainWindow
            };
            wnd.Closed += (s, args) => RefreshGoods();
            wnd.ShowDialog();
        }

        private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (goodsView == null)
                return;

            goodsView.Refresh();
            LoadGoods();
        }

        private void Search_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (goodsView == null)
                return;

            goodsView.Refresh();
            LoadGoods();
        }

        private void Sorting_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (goodsView == null) return;

            goodsView.SortDescriptions.Clear();

            switch (Sorting.SelectedIndex)
            {
                case 1:
                    goodsView.SortDescriptions.Add(new SortDescription(nameof(Good.Count), ListSortDirection.Ascending)); 
                    break;
                case 2:
                    goodsView.SortDescriptions.Add(new SortDescription(nameof(Good.Count), ListSortDirection.Descending)); 
                    break;
            }
            goodsView.Refresh();
            LoadGoods();
        }
    }
}
