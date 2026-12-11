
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

            //Load products from database and get fuel prices from polttoaine.net
            loadProducts();
            GetFuelPrice();

        }

        private void loadProducts()
        {
            //Helper for loading products clear the list and load products from database.

            using var db = new AppDb();

            products.Clear();
            foreach (var p in db.Products)
            {
                products.Add(p);
            }
        }


        private void fuel_Click(object sender, RoutedEventArgs e)
        {
            //Fuel button click event handler, get the fuel name from the button tag and load the fuel from database.

            using var db = new AppDb();

            //Switched over to Tag property since i wanted to change the button content to show the price as well.
            string fuel = (string)((Button)sender).Tag;

            selectedFuel = db.Fuels.First(f => f.Name == fuel);

            //Set the indicator so you know what you have selected.
            itemTextBlock.Text = fuel;

        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            //Handle the add button click event. adding it to the shopping list and calculating the total price.

            float qty = float.Parse(qtyBox.Text);

            //Check if fuel or product is selected and add it to the cart.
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

            //Reset the selected fuel and product and clear the indicator textblock.
            qtyBox.Value = 1;
            selectedFuel = null;
            selectedProduct = null;
            itemTextBlock.Text = "";

            //Calculate the total price of the items in the cart.
            countTotal();
        }

        async private void edit_Click(object sender, RoutedEventArgs e)
        {
            //Return if no product is selected.
            if (selectedProduct == null) return;

            //Dialogbox setup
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

            //Show the dialog and if the user clicks save, update the product in the database.

            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                //Check if the name and price are valid before updating the product.
                if (nameBox.Text == "" || double.IsNaN(numberBox.Value)) return;
                using var db = new AppDb();

                var productToUpdate = db.Products.First(p => p.Id == selectedProduct.Id);
                productToUpdate.Name = nameBox.Text;
                productToUpdate.Price = (float)numberBox.Value;
                db.SaveChanges();

                //Reset the selected product and clear the indicator textblock.
                selectedProduct = null;
                itemTextBlock.Text = "";
                loadProducts();
            }
         }

        private void delete_Click(object sender, RoutedEventArgs e)
        {
            //Return if no product is selected.
            if (selectedProduct == null) return;

            //Remove the selected product from the database
            using var db = new AppDb();
            db.Remove(selectedProduct);
            db.SaveChanges();

            //Reset the selected product and clear the indicator textblock.
            selectedProduct = null;
            itemTextBlock.Text = "";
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

            //Show the dialog
            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                //return if the name or price is empty or invalid.
                if (nameBox.Text == "" || double.IsNaN(numberBox.Value)) return;

                //Add the new product to the database and reload the products list.
                using var db = new AppDb();
                Products newProduct = new Products
                {
                    Name = nameBox.Text,
                    Price = (float)numberBox.Value
                };
                db.Products.Add(newProduct);
                db.SaveChanges();

                //Reload the product list
                loadProducts();
            }
        }



        private void productsListView_select(object sender, SelectionChangedEventArgs e)
        {
            //Handle selection change for products
            if (productsListView.SelectedItem is Products product)
            {
                itemTextBlock.Text = product.Name;
                selectedProduct = product;
            }
        }

        private void productsListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            //Handle item click for products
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
            //Web´scraping!!!
            HtmlDocument polttoainen = await new HtmlWeb().LoadFromWebAsync("https://polttoaine.net/Vaasa");

            //Get all the tale rows
            var stationer = polttoainen.DocumentNode.SelectNodes("//tr");
            if (stationer == null) return;
            
            //first plan was to get abc but it some times had no fuel data so i changed it to Keskihinnat.
            HtmlNode abc = stationer.First(r => r.InnerText.Contains("Keskihinnat:"));

            //setting up a dictonary cuz thats fun to use
            string[] fuelNames = { "E95", "E98", "Diesel" };
            Dictionary<string, float> fuelPrices = new Dictionary<string, float>();
            
            //Original plan failed so we itter through with intervalls  
            int i = 0;
            var cells = abc.SelectNodes("td");
            foreach (var item in cells)
            {
                //Happy day when Keskihinnat dont have the PVM date soo i can just check if its a number and be happy with it.
                if (float.TryParse(item.InnerText.Trim(), CultureInfo.InvariantCulture, out float price)) 
                {
                    fuelPrices[fuelNames[i]] = price;
                    i++;
                }

            }

            //Update the fuel prices in the database
            using var db = new AppDb();

            foreach (var fuel in fuelPrices)
            {
                db.Fuels.First(f => f.Name == fuel.Key).Price = fuel.Value;
            }
            
            db.SaveChanges();

            //Setting the button to show the price cuz that looks nice.. then i had to use tags for function higher up cuz of this but it looks nice now sooo thats gut!
            E95Button.Content = $"E95\n{fuelPrices["E95"]:F2}€";
            E98Button.Content = $"E98\n{fuelPrices["E98"]:F2}€";
            DieselButton.Content = $"Diesel\n{fuelPrices["Diesel"]:F2}€";

        }

        private void PayUpButton_Click(object sender, RoutedEventArgs e)
        {
            //Make sure there is something to pay for before running code,
            if (totalBox.Value == 0) return;
            if (cart.Count == 0) return;

            //Get the total sale and hope there is no bug somewhere so this is wrong
            float totalSale = (float)totalBox.Value;

            //Creating the sale first so i can get the ID for the items further down.
            using var db = new AppDb();
            Sales newSale = new Sales
            {
                Date = DateTime.Now,
                Total = totalSale
            };

            int saleid = newSale.Id;
            db.Sales.Add(newSale);
            db.SaveChanges();

            //Itter through the cart and add items.. easy with fuel / product having null if its the other one so i dont need to dubble check this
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

            //setting up things i need for the dialogbox before the ittering begins
            List<string> lines = new List<string>();
            float total = 0;

            //getting the todays sales
            var sales = db.Sales.Where(s => s.Date >= DateTime.Today).ToList();



            foreach (var sale in sales)
            {
                //Yea i know not best design.. but if it works it works...
                lines.Add($"------------------------ \n Kvitto: {sale.Id} \n Datum: {sale.Date:HH:mm} \n Total: {sale.Total:F2} € \n ------------------------");

                //getting the items for the sale.
                var items = db.SaleItems.Where(i => i.SalesId == sale.Id).ToList();
                //Just cuz i wanted the L or st at the end.
                string itemText = "";
                string name = "N/A";
                string type = "";

                foreach (var item in items)
                {
                    //Determining the type of item (Fuel or Product) and setting the appropriate name and type.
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
                    //Soo nice design!!
                    itemText += $" * {name} {item.Qty} {type} x {item.UnitPrice:F2} €\n";


                }
                lines.Add(itemText);

                total += sale.Total;
            }

            //Setting up the dialogbox to show the sales and total for today.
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
