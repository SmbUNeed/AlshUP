using AlshUP.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AlshUP.Views
{
    /// <summary>
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        public CatalogPage()
        {
            InitializeComponent();
            Init();
            ProductsListView.SelectionChanged += (_, _) =>
            {
                if (Session.CurrentUser?.RoleId != 1) return;
                if (ProductsListView.SelectedItem is not ProductItem pi) return;
                var w = new ProductEditWindow(pi.Id);
                w.ShowDialog();
                ProductsListView.SelectedItem = null;
                Init();
            };
            AddBtn.Visibility = Session.CurrentUser?.RoleId == 1 ? Visibility.Visible : Visibility.Hidden;
        }

        private void Init()
        {
            var products = Core.Context.Products
                .Include(p => p.Manufacturer)
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.ProductScaleStocks)
                .Select(ToDto).ToList();
            ProductsListView.ItemsSource = products;
        }

        private ProductItem ToDto(Product p) =>
            new ProductItem
            {
                Id = p.Id,
                Article = p.Article,
                ProductName = p.Name,
                Price = p.Price,
                Unit = p.Unit,
                Supplier = p.Supplier.Name,
                Manufacturer = p.Manufacturer.Name,
                CategoryName = p.Category.Name,
                Description = p.Description,
                Discount = p.Discount,
                Photo = p.Photo,

                Quantity = p.ProductScaleStocks.Sum(ps => ps.Stock)
            };

        public class ProductItem
        {
            public int Id { get; set; }

            public string Article { get; set; } = "";

            public string ProductName { get; set; } = "";

            public string Unit { get; set; } = "";

            public decimal Price { get; set; }

            public string Supplier { get; set; } = "";

            public string Manufacturer { get; set; } = "";

            public string CategoryName { get; set; } = "";

            public int Discount { get; set; }

            public string AllScales { get; set; } = "";

            public string Description { get; set; } = "";
            public string Photo { get; set; } = "/images/icon.png";
            public int Quantity { get; set; } = 0;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Session.CurrentUser?.RoleId != 1) return;
            var w = new ProductEditWindow(null);
            w.ShowDialog();
            ProductsListView.SelectedItem = null;
            Init();
        }
    }
}
