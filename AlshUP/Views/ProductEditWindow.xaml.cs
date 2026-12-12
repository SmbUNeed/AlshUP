using AlshUP.Models;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static AlshUP.Views.CatalogPage;

namespace AlshUP.Views
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private bool _isCreate = false;
        public Product Product { get; set; }
        public ProductEditWindow(int? productId)
        {
            if (productId == null)
            {
                _isCreate = true;
                Product = new Product();
            }
            else
            {
                var p = Core.Context.Products.Find(productId);
                if (p != null) {
                    Product = p;
                }
                else {
                    MessageBox.Show("Товар не найден");
                    Close();
                    return;
                }
            }
            InitializeComponent();

            DataContext = Product;
            Init();
        }

        private void Init() {
            var db = Core.Context;
            AddToSp(EditSp,
                Pair("Артикул", s => Product.Article = s, Product.Article),
                Pair("Наименование", s => Product.Name = s, Product.Name),
                Pair("Единица измерения", s => Product.Unit = s, Product.Unit),
                Pair("Цена", s =>
                {
                    if (decimal.TryParse(s, out decimal price))
                        Product.Price = price;
                }, Product.Price.ToString()),
                Pair("Размеры (прим \"36-41\")", s => Product.AllScales = s, Product.AllScales),
                Combo(db.Suppliers.ToList(), "Поставщик", s => Product.Supplier = s, selected: Product.Supplier),
                Combo(db.Manufacturers.ToList(), "Производитель", m => Product.Manufacturer = m, selected: Product.Manufacturer),
                Combo(db.Categories.ToList(), "Категория", c => Product.Category = c, selected: Product.Category),
                Pair("Скидка", d =>
                {
                    if (int.TryParse(d, out int discount))
                        Product.Discount = discount;
                }, Product.Discount.ToString()),
                Pair("Описание", s => Product.Description = s, Product.Description)
                );
        }

        private void AddToSp(StackPanel sp, params UIElement[] elements) {
            foreach (UIElement element in elements) sp.Children.Add(element);
        }

        private StackPanel Pair(string label, Action<string> onChange, string val = "") {
            var tb = new TextBlock { Text = label };
            var tbx = new TextBox { Text = val };
            tbx.TextChanged += (_, _) => onChange(tbx.Text);

            var sp = new StackPanel();
            sp.Children.Add(tb);
            sp.Children.Add(tbx);

            return sp;
        }

        private StackPanel Combo<TProp>(
            IEnumerable<TProp> items,
            string label,
            Action<TProp> onSelect,
            string displayPath = "Name",
            TProp? selected = default)
        {
            var cb = new ComboBox
            {
                ItemsSource = items,
                DisplayMemberPath = displayPath,
                SelectedItem = selected
            };

            cb.SelectionChanged += (_, _) =>
            {
                if (cb.SelectedItem is TProp item)
                    onSelect(item);
            };

            return new StackPanel
            {
                Children =
                {
                    new TextBlock { Text = label },
                    cb
                }
            };
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isCreate) {
                Core.Context.Products.Add(Product);
                _isCreate = false;
            }
            try {
                Core.Context.SaveChanges();
                Close();
            } catch (DbException ex) {
                MessageBox.Show("Ошибка сохранения:\n" + ex.InnerException, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBoxResult.Yes != MessageBox.Show("Вы уверены что хотите удалить " + Product.Name + "?", "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning)) return;
            if (_isCreate) return;

            Core.Context.Products.Remove(Product);
            Core.Context.SaveChanges();
            Close();
        }
    }
}
