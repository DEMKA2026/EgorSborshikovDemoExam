using EgorSborshikovDemoExam.BDModel;
using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace EgorSborshikovDemoExam.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddEditWindow.xaml
    /// </summary>
    public partial class AddEditWindow : Window
    {
        private DemoEntity _database;
        private Tovar _product;
        private string _photo;
        public AddEditWindow(Tovar product)
        {
            InitializeComponent();
            _database = new DemoEntity();
            _product = product;
            PrepareLists();
            FillFields();
        }
        private void PrepareLists()
        {
            cbCategory.ItemsSource = _database.TovarCategory.ToList();
            cbCategory.DisplayMemberPath = "TovarCategoryName";
            cbCategory.SelectedValuePath = "IDTovarCategory";
            cbManufacturer.ItemsSource = _database.Proizvoditeli.ToList();
            cbManufacturer.DisplayMemberPath = "NameProizvoditelia";
            cbManufacturer.SelectedValuePath = "IDProizvoditelia";
            cbSupplier.ItemsSource = _database.Postavshik.ToList();
            cbSupplier.DisplayMemberPath = "PostavshikName";
            cbSupplier.SelectedValuePath = "IDPostavshik";
            cbUnit.ItemsSource = _database.EdIzmer.ToList();
            cbUnit.DisplayMemberPath = "Edzm";
            cbUnit.SelectedValuePath = "IDEdIzm";
        }
        private void FillFields()
        {
            tbId.Text = _product.IDTovar.ToString();
            tbName.Text = _product.TovarName;
            tbArticle.Text = _product.Article;
            tbDescription.Text = _product.Description;
            tbCost.Text = _product.Cost.ToString();
            tbStock.Text = _product.KolvoNaSklade.ToString();
            tbDiscount.Text = _product.Discount.ToString();
            cbCategory.SelectedValue = _product.IDTovarCategory;
            cbManufacturer.SelectedValue = _product.IDProizvoditelia;
            cbSupplier.SelectedValue = _product.IDPostavshik;
            cbUnit.SelectedValue = _product.IDEdIzm;
            _photo = _product.Image;
            ShowImage();
        }
        private void ShowImage()
        {
            string path;

            if (string.IsNullOrEmpty(_photo))
            {
                path = "/Res/picture.png";
            }
            else
            {
                path = "/Res/" + _photo;
            }

            imgPhoto.Source =
                new BitmapImage(new Uri(path, UriKind.Relative));
        }
        private void BtnChooseImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "Изображения|*.png;*.jpg;*.jpeg";
            if (dialog.ShowDialog() != true)
                return;
            string name = System.IO.Path.GetFileName(dialog.FileName);
            string folder = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Res");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);
            string newFile = System.IO.Path.Combine(folder, name);
            File.Copy(dialog.FileName, newFile, true);
            _photo = name;
            ShowImage();
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckInput())
                return;
            UpdateProduct();
            try
            {
                _database.SaveChanges();

                DialogResult = true;
                Close();
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException error)
            {
                MessageBox.Show(
                    error.InnerException?.InnerException?.Message
                    ?? error.Message);
            }
        }
        private bool CheckInput()
        {
            decimal price;
            int count;
            int discount;
            if (!decimal.TryParse(tbCost.Text, out price) ||
                !int.TryParse(tbStock.Text, out count) ||
                !int.TryParse(tbDiscount.Text, out discount))
            {
                MessageBox.Show("Введите корректные числа");
                return false;
            }
            if (price < 0 || count < 0 || discount < 0)
            {
                MessageBox.Show("Значения не могут быть отрицательными");
                return false;
            }
            if (cbCategory.SelectedValue == null ||
                cbManufacturer.SelectedValue == null ||
                cbSupplier.SelectedValue == null ||
                cbUnit.SelectedValue == null)
            {
                MessageBox.Show("Заполните списки");
                return false;
            }


            if (tbArticle.Text.Length != 6)
            {
                MessageBox.Show("Артикул должен содержать 6 символов");
                return false;
            }


            return true;
        }
        private void UpdateProduct()
        {
            if (_product.IDTovar == 0)
            {
                _product.IDTovar =
                    _database.Tovar.Any()
                    ? _database.Tovar.Max(x => x.IDTovar) + 1
                    : 1;
                _database.Tovar.Add(_product);
            }
            _product.TovarName = tbName.Text;
            _product.Description = tbDescription.Text;
            _product.Article = tbArticle.Text;
            _product.Cost = decimal.Parse(tbCost.Text);
            _product.KolvoNaSklade = int.Parse(tbStock.Text);
            _product.Discount = int.Parse(tbDiscount.Text);
            _product.IDTovarCategory =
                (int)cbCategory.SelectedValue;
            _product.IDProizvoditelia =
                (int)cbManufacturer.SelectedValue;
            _product.IDPostavshik =
                (int)cbSupplier.SelectedValue;
            _product.IDEdIzm =
                (int)cbUnit.SelectedValue;
            _product.Image = _photo;
        }
    }
}