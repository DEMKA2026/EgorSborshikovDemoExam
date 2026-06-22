using EgorSborshikovDemoExam.BDModel;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace EgorSborshikovDemoExam.Windows
{
    public partial class ProductsWindows : Window
    {
        private readonly DemoEntity _db = new DemoEntity();
        private readonly ObservableCollection<ProductItem> _data = new ObservableCollection<ProductItem>();

        private ICollectionView _view;
        private readonly User _user;
        private AddEditWindow _opened;

        private string _search = "";
       
        private string _discountMode = "Все диапазоны";

        private bool _isGuest;
        private bool _isClient;
        private bool _isAdmin;
        private bool _isManager;

        public ProductsWindows(User user)
        {
            InitializeComponent();

            _user = user;

            DetectRole();
            SetUserInfo();
            SetPermissions();

            _view = CollectionViewSource.GetDefaultView(_data);
            _view.Filter = FilterItem;

            lvProducts.ItemsSource = _view;

            cbDiscount.SelectedIndex = 0;
            LoadData();
        }

        private void DetectRole()
        {
            _isGuest = _user == null;

            if (_user?.Role != null)
            {
                _isClient = _user.Role.RoleName == "Авторизированный клиент";
                _isAdmin = _user.Role.RoleName == "Администратор";
                _isManager = _user.Role.RoleName == "Менеджер";
            }
        }

        private void SetUserInfo()
        {
            if (_user == null)
            {
                tbUser.Text = "Гость";
                tbRole.Text = "Неавторизованный пользователь";
            }
            else
            {
                tbUser.Text = $"{_user.Familia} {_user.Imya} {_user.Otchestvo}";
                tbRole.Text = _user.Role.RoleName;
            }
        }

        private void SetPermissions()
        {
            bool canFilter = _isAdmin || _isManager;

            tbSearch.Visibility = canFilter ? Visibility.Visible : Visibility.Collapsed;
            cbDiscount.Visibility = canFilter ? Visibility.Visible : Visibility.Collapsed;
            cbSort.Visibility = canFilter ? Visibility.Visible : Visibility.Collapsed;
            btnOrders.Visibility = canFilter ? Visibility.Visible : Visibility.Collapsed;

            btnAdd.Visibility = _isAdmin ? Visibility.Visible : Visibility.Collapsed;
            btnDelete.Visibility = _isAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadData()
        {
            _data.Clear();

            foreach (var p in _db.Tovar.ToList())
            {
                decimal cost = p.Cost;
                int discount = p.Discount ?? 0;
                int stock = p.KolvoNaSklade ?? 0;
                decimal final = cost - (cost * discount / 100);

                Brush row = Brushes.Transparent;

                if (stock == 0)
                {
                    row = Brushes.Gray;
                }
                else if (discount > 15)
                {
                    row = (Brush)new BrushConverter().ConvertFrom("#008080");
                }

                _data.Add(new ProductItem
                {
                    Id = p.IDTovar,
                    TovarName = p.TovarName,
                    Description = p.Description,
                    CategoryName = p.TovarCategory?.TovarCategoryName ?? "",
                    Manufacturer = p.Proizvoditeli?.NameProizvoditelia ?? "",
                    Supplier = p.Postavshik?.PostavshikName ?? "",
                    Cost = cost,
                    FinalPrice = final,
                    Discount = discount,
                    Unit = p.EdIzmer?.Edzm ?? "",
                    Stock = stock,
                    ImagePath = "/Res/" + (p.Image ?? "picture.png"),
                    RowBrush = row
                });
            }

            _view?.Refresh();
        }

        private bool FilterItem(object obj)
        {
            ProductItem p = obj as ProductItem;

            if (p == null)
                return false;

            bool searchOk =
                string.IsNullOrWhiteSpace(_search)
                || (p.TovarName ?? "").ToLower().Contains(_search)
                || (p.Description ?? "").ToLower().Contains(_search)
                || (p.Manufacturer ?? "").ToLower().Contains(_search)
                || (p.Supplier ?? "").ToLower().Contains(_search);

            
            bool discountOk = true;

            if (_discountMode == "0-11.99")
                discountOk = p.Discount < 12;

            if (_discountMode == "12-18.99")
                discountOk = p.Discount >= 12 && p.Discount < 19;

            if (_discountMode == "19+")
                discountOk = p.Discount >= 19;

            return searchOk  && discountOk;
        }

        private void ApplyFilter()
        {
            if (_view == null)
                return;

            _view.Refresh();
        }

        private void tbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _search = tbSearch.Text.Trim().ToLower();
            ApplyFilter();
        }

        private void cbDiscount_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbDiscount.SelectedItem == null)
                return;

            _discountMode = (cbDiscount.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Все диапазоны";
            ApplyFilter();
        }

        private void cbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_view == null)
                return;

            _view.SortDescriptions.Clear();

            switch (cbSort.SelectedIndex)
            {
                case 0:
                    _view.SortDescriptions.Add(new SortDescription("Cost", ListSortDirection.Ascending));
                    break;

                case 1:
                    _view.SortDescriptions.Add(new SortDescription("Cost", ListSortDirection.Descending));
                    break;

                case 2:
                    _view.SortDescriptions.Add(new SortDescription("Stock", ListSortDirection.Ascending));
                    break;

                case 3:
                    _view.SortDescriptions.Add(new SortDescription("Stock", ListSortDirection.Descending));
                    break;

                case 4:
                    _view.SortDescriptions.Add(new SortDescription("TovarName", ListSortDirection.Ascending));
                    break;

                case 5:
                    _view.SortDescriptions.Add(new SortDescription("TovarName", ListSortDirection.Descending));
                    break;
            }
        }

        private void lvProducts_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ProductItem selected = lvProducts.SelectedItem as ProductItem;

            if (selected == null)
                return;

            if (!_isAdmin)
            {
                MessageBox.Show("Только администратор может редактировать");
                return;
            }

            var entity = _db.Tovar.FirstOrDefault(x => x.IDTovar == selected.Id);

            if (entity == null)
                return;

            AddEditWindow win = new AddEditWindow(entity);

            if (win.ShowDialog() == true)
            {
                _db.SaveChanges();
                LoadData();
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Tovar t = new Tovar();
            AddEditWindow w = new AddEditWindow(t);

            if (w.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            ProductItem selected = lvProducts.SelectedItem as ProductItem;

            if (selected == null)
                return;

            var entity = _db.Tovar.FirstOrDefault(x => x.IDTovar == selected.Id);

            if (entity == null)
                return;

            if (_db.Zakaz.Any(x => x.IDTovar == entity.IDTovar))
            {
                MessageBox.Show("Нельзя удалить товар есть в заказах");
                return;
            }

            if (MessageBox.Show("Удалить товар?", "Удаление", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            _db.Tovar.Remove(entity);
            _db.SaveChanges();

            LoadData();
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            new OrdersWindow(_user).Show();
            Close();
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }

        public class ProductItem
        {
            public int Id { get; set; }
            public string CategoryName { get; set; }
            public string TovarName { get; set; }
            public string Description { get; set; }
            public string Manufacturer { get; set; }
            public string Supplier { get; set; }
            public decimal Cost { get; set; }
            public decimal FinalPrice { get; set; }
            public int Discount { get; set; }
            public string Unit { get; set; }
            public int Stock { get; set; }
            public string ImagePath { get; set; }
            public Brush RowBrush { get; set; }
        }
    }
}