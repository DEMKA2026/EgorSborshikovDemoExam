using EgorSborshikovDemoExam.BDModel;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace EgorSborshikovDemoExam.Windows
{
    /// <summary>
    /// Логика взаимодействия для OrdersWindow.xaml
    /// </summary>
    public partial class OrdersWindow : Window
    {
        private DemoEntity db = new DemoEntity();
        private ObservableCollection<OrderItem> list;

        private User currentUser;

        public OrdersWindow(User user)
        {
            InitializeComponent();

            currentUser = user;

            LoadOrders();

            if (currentUser == null || currentUser.Role.RoleName != "Администратор")
            {
               
                btnDelete.Visibility = Visibility.Collapsed;
            }
        }

        private void ReloadDb()
        {
            db.Dispose();
            db = new DemoEntity();
        }

        private void LoadOrders()
        {
            list = new ObservableCollection<OrderItem>();

            foreach (var item in db.Zakaz.AsNoTracking().ToList())
            {
                string address = "";

                if (item.PunktVidachi != null)
                {
                    address =
                        item.PunktVidachi.AdressIndex + ", " +
                        item.PunktVidachi.Street + " " +
                        (item.PunktVidachi.StreetNumber.HasValue
                            ? item.PunktVidachi.StreetNumber.ToString()
                            : "");
                }

                list.Add(new OrderItem
                {
                    Id = item.IDZakaza,
                    Number = item.NomerZakaza.ToString(),
                    Article = item.Tovar != null ? item.Tovar.Article : "",
                    Status = item.StatusZakaza != null ? item.StatusZakaza.StatusZakazaName : "",
                    Address = address,
                    OrderDate = item.DateZakaza,
                    DeliveryDate = item.DateDelivery,
                    Count = item.Kolvo ?? 0
                });
            }

            lvOrders.ItemsSource = null;
            lvOrders.ItemsSource = list;
        }

     
       
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            OrderItem selected = lvOrders.SelectedItem as OrderItem;
            if (selected == null) return;

            Zakaz order = db.Zakaz.First(x => x.IDZakaza == selected.Id);

            if (MessageBox.Show("Удалить заказ?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                db.Zakaz.Remove(order);
                db.SaveChanges();

                ReloadDb();
                LoadOrders();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            ProductsWindows p = new ProductsWindows(currentUser);
            p.Show();
            Close();
        }

        public class OrderItem
        {
            public int Id { get; set; }
            public string Number { get; set; }
            public string Article { get; set; }
            public string Status { get; set; }
            public string Address { get; set; }
            public DateTime? OrderDate { get; set; }
            public DateTime? DeliveryDate { get; set; }
            public int Count { get; set; }
        }
    }
}