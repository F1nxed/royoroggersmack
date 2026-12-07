
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.EntityFrameworkCore;
using royoroggersmack.Data;
using royoroggersmack.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Diagnostics;

namespace royoroggersmack
{
    public sealed partial class MainWindow : Window
    {
        ObservableCollection<CartItems> cart = new();
        ObservableCollection<Products> products = new();
        Fuels? selectedFuel;


        public MainWindow()
        {
            InitializeComponent();
            new AppDb().Database.EnsureCreated();
            shopingCart.ItemsSource = cart;
            productsListView.ItemsSource = products;
            loadProducts();

        }

        private void loadProducts()
        {
            using var db = new AppDb();
            products.Clear();
            foreach (var p in db.Products)
            {
                products.Add(p);
            }
        }


        private void fuel_Click(object sender, RoutedEventArgs e)
        {
            string fuel = (string)((Button)sender).Content;
            using var db = new AppDb();
            selectedFuel = db.Fuels.First(f => f.Name == fuel);
            itemTextBlock.Text = fuel;

        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
           float qty = float.Parse(qtyBox.Text);

           cart.Add(new CartItems
            {
                FuelId = selectedFuel.Id,
                Name = selectedFuel.Name,
                Qty = qty,
                UnitPrice = selectedFuel.Price,
                Price = MathF.Round(qty * selectedFuel.Price, 2)
            });

            totalBox.Value = Math.Round((double)cart.Sum(c => c.Price), 2);
        }

        private void edit_Click(object sender, RoutedEventArgs e)
        {

        }

        async private void new_Click(object sender, RoutedEventArgs e)
        {
            //Dialogbox setup
            TextBox nameBox = new TextBox { Header = "Name" };
            NumberBox numberBox = new NumberBox { Header = "Price" };

            ContentDialog dialog = new ContentDialog
            {
                Title = "Lägg Till Produkt",
                Content = new StackPanel
                {
                    Children =
                        {
                            nameBox,
                            numberBox
                        }
                },
                PrimaryButtonText = "Spara",
                CloseButtonText = "Avbryt",
                XamlRoot = Content.XamlRoot
            };

            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                if (nameBox.Text == "" || double.IsNaN(numberBox.Value)) return;
                using var db = new AppDb();
                Products newProduct = new Products
                {
                    Name = nameBox.Text,
                    Price = (float)numberBox.Value
                };
                db.Products.Add(newProduct);
                db.SaveChanges();
                loadProducts();
            }
        }

        private void delete_Click(object sender, RoutedEventArgs e)
        {
        }
    }
}
