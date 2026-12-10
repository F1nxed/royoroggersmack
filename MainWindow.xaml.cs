
using HtmlAgilityPack;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using royoroggersmack.Data;
using royoroggersmack.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;


namespace royoroggersmack
{
    public sealed partial class MainWindow : Window
    {
        ObservableCollection<CartItems> cart = new();
        ObservableCollection<Products> products = new();
        Fuels? selectedFuel;
        Products? selectedProduct;


        public MainWindow()
        {
            InitializeComponent();
            new AppDb().Database.EnsureCreated();
            shopingCart.ItemsSource = cart;
            productsListView.ItemsSource = products;
            loadProducts();
            GetFuelPrice();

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
            string fuel = (string)((Button)sender).Tag;
            using var db = new AppDb();
            selectedFuel = db.Fuels.First(f => f.Name == fuel);
            itemTextBlock.Text = fuel;

        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
           float qty = float.Parse(qtyBox.Text);

           
           if (selectedFuel != null)
            {
                cart.Add(new CartItems
                {
                    FuelId = selectedFuel.Id,
                    Name = selectedFuel.Name,
                    Qty = qty,
                    UnitPrice = selectedFuel.Price,
                    Price = MathF.Round(qty * selectedFuel.Price, 2)
                });
            }
           else if (selectedProduct != null)
            {
                cart.Add(new CartItems
                {
                    ProductId = selectedProduct.Id,
                    Name = selectedProduct.Name,
                    Qty = qty,
                    UnitPrice = selectedProduct.Price,
                    Price = MathF.Round(qty * selectedProduct.Price, 2)
                });
            }

            qtyBox.Value = 1;
            selectedFuel = null;
            selectedProduct = null;
            itemTextBlock.Text = "";

            countTotal();
        }

        async private void edit_Click(object sender, RoutedEventArgs e)
        {
            //Edit Item Cart item
            if (selectedProduct == null) return;

            string name = selectedProduct.Name;
            float price = selectedProduct.Price;

            TextBox nameBox = new TextBox { Header = "Name", Text=name};
            NumberBox numberBox = new NumberBox { Header = "Price", Value=price};

            ContentDialog dialog = new ContentDialog
            {
                Title = "Ändra Produkt",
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

                var productToUpdate = db.Products.First(p => p.Id == selectedProduct.Id);
                productToUpdate.Name = nameBox.Text;
                productToUpdate.Price = (float)numberBox.Value;
                db.SaveChanges();

                selectedProduct = null;
                itemTextBlock.Text = "";
                loadProducts();
            }
         }

        private void delete_Click(object sender, RoutedEventArgs e)
        {
            //Delete Cart item
            if (selectedProduct == null) return;

            using var db = new AppDb();
            db.Remove(selectedProduct);
            db.SaveChanges();
            selectedProduct = null;
            loadProducts();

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



        private void select_item(object sender, SelectionChangedEventArgs e)
        {
            if(productsListView.SelectedItem is Products product)
            {
                itemTextBlock.Text = product.Name;
                selectedProduct = product;
            }
        }

        private void productsListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is Products product)
            {
                itemTextBlock.Text = product.Name;
                selectedProduct = product;
            }

        }

        private void shopingcartDelete_Click(object sender, RoutedEventArgs e)
        {
            CartItems item = (CartItems)((Button)sender).DataContext;

            if (item != null)
            {
                cart.Remove(item);
                countTotal();
            }
        }

        private void countTotal()
        {         
            totalBox.Value = Math.Round((double)cart.Sum(c => c.Price), 2);
        }

        private async void GetFuelPrice()
        {
            HtmlDocument polttoainen = await new HtmlWeb().LoadFromWebAsync("https://polttoaine.net/Vaasa");

            var stationer = polttoainen.DocumentNode.SelectNodes("//tr");
            if (stationer == null) return;
            
            HtmlNode abc = stationer.First(r => r.InnerText.Contains("Keskihinnat:"));

            string[] fuelNames = { "E95", "E98", "Diesel" };
            Dictionary<string, float> fuelPrices = new Dictionary<string, float>();

            int i = 0;
            var cells = abc.SelectNodes("td");
            foreach (var item in cells)
            {
                if (float.TryParse(item.InnerText.Trim(), CultureInfo.InvariantCulture, out float price)) 
                {
                    fuelPrices[fuelNames[i]] = price;
                    i++;
                }

            }

            using var db = new AppDb();

            foreach (var fuel in fuelPrices)
            {
                db.Fuels.First(f => f.Name == fuel.Key).Price = fuel.Value;
            }
            
            db.SaveChanges();

            E95Button.Content = $"E95\n{fuelPrices["E95"]:F2}€";
            E98Button.Content = $"E98\n{fuelPrices["E98"]:F2}€";
            DieselButton.Content = $"Diesel\n{fuelPrices["Diesel"]:F2}€";

        }

        private void PayUpButton_Click(object sender, RoutedEventArgs e)
        {
            if (totalBox.Value == 0) return;
            if (cart.Count == 0) return;

            float totalSale = (float)totalBox.Value;

            using var db = new AppDb();
            Sales newSale = new Sales
            {
                Date = DateTime.Now,
                Total = totalSale
            };

            int saleid = newSale.Id;
            db.Sales.Add(newSale);
            db.SaveChanges();


            foreach (CartItems c in cart)
            {
                SaleItems newSaleItem = new SaleItems
                {
                    SalesId = newSale.Id,
                    FuelId = c.FuelId,
                    ProductId = c.ProductId,
                    Qty = c.Qty,
                    UnitPrice = c.UnitPrice
                };
                db.SaleItems.Add(newSaleItem);
            }
            db.SaveChanges();
            cart.Clear();
            totalBox.Value = 0;

        }

        async private void showMeTheMoneyButton_Click(object sender, RoutedEventArgs e)
        {
            using var db = new AppDb();

            List<string> lines = new List<string>();
            float total = 0;

            var sales = db.Sales.Where(s => s.Date >= DateTime.Today).ToList();

            foreach (var sale in sales)
            {
                lines.Add($"------------------------ \n Kvitto: {sale.Id} \n Datum: {sale.Date:HH:mm} \n Total: {sale.Total:F2} € \n ------------------------");

                var items = db.SaleItems.Where(i => i.SalesId == sale.Id).ToList();
                string itemText = "";

                foreach (var item in items)
                {
                    string name = "N/A";
                    string type = "";

                    if (item.FuelId != null)
                    {
                        var fuel = db.Fuels.FirstOrDefault(f => f.Id == item.FuelId);
                        name = fuel.Name;
                        type = "L";
                    }
                    else if (item.ProductId != null)
                    {
                        var product = db.Products.FirstOrDefault(p => p.Id == item.ProductId);
                        name = product.Name;
                        type = "st";
                    }
                    itemText += $" * {name} {item.Qty}  x {item.UnitPrice:F2} €\n";


                }
                lines.Add(itemText);

                total += sale.Total;
            }

            TextBlock header = new TextBlock
            {
                Text = $"Dagens Försäljning:",
                FontSize = 20,
                Margin = new Thickness(0, 0, 0, 10)
            };

            ListView list = new ListView
            {
                Height = 400,
                ItemsSource = lines
            };

            TextBlock totalText = new TextBlock
            {
                Text = $"Totalt: {total:F2} €",
                FontSize = 20
            };

            ContentDialog dialog = new ContentDialog
            {
                Content = new StackPanel
                {
                    Spacing = 10,
                    Children =
            {
                header,
                list,
                totalText
            }
                },
                CloseButtonText = "Stäng",
                XamlRoot = Content.XamlRoot
            };

            await dialog.ShowAsync();

        }
    }
}
