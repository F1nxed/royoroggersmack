
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.EntityFrameworkCore;
using royoroggersmack.Data;
using royoroggersmack.Model;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace royoroggersmack
{
    public sealed partial class MainWindow : Window
    {
        private readonly ObservableCollection<Tankning> tankningar = new();
        public double dagskassa = 0;

        public MainWindow()
        {
            InitializeComponent();

            FuelListView.ItemsSource = tankningar;

            using (var db = new data())
            {
                db.Database.EnsureCreated();
            }

            LoadTankningar();
        }

        private void LoadTankningar()
        {
            using var db = new data();

            var savedTankningar = db.Tankningar;

            tankningar.Clear();

            foreach (var tankning in savedTankningar)
            {
                tankningar.Add(tankning);
            }
        }

        private void calculate_Click(
            object sender, RoutedEventArgs e)
        {
            string fuel;
            double price;

            if (e95Radio.IsChecked == true)
            {
                fuel = "E95";
                price = bensin95.Value;
            }
            else if (e98Radio.IsChecked == true)
            {
                fuel = "E98";
                price = bensin98.Value;
            }
            else if (dieselRadio.IsChecked == true)
            {
                fuel = "Diesel";
                price = diesel.Value;
            }
            else
            {
                totalpriceBox.Text = "Välj bränsle";
                return;
            }

            float liters = (float)antalLiter.Value;
            double total = antalLiter.Value * price;
            DateTime datum = DateTime.Now;

            totalpriceBox.Text = $"{total:F2} €";
            dagskassa += total;
            var newTankning = new Tankning
            {
                Fuel = fuel,
                Liters = liters,
                Price = total,
                LiterPrice = price,
                Datum = datum
            };

            using (var db = new data())
            {
                db.Tankningar.Add(newTankning);
                db.SaveChanges();
            }

            LoadTankningar();
        }

        private async void visaDagskassa_Click(object sender, RoutedEventArgs e)
        {
            ContentDialog dagskassaDialog = new ContentDialog
            {
                Title = "Dagskassa",
                Content = new StackPanel
                {
                    Spacing = 10,
                    Children =
                    {
                        new TextBlock
                        {
                            Text = "Mycket pengar du tjäna i da"
                        },
                        new TextBox
                        {
                            Text = $"{dagskassa:F2} €",
                            IsReadOnly = true,
                            FontSize = 20
                        }
                    }

                },
                CloseButtonText = "Stäng",
                XamlRoot = this.Content.XamlRoot



            };
            await dagskassaDialog.ShowAsync();
        }

        private void avsluta_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void FuelListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        { 

        }
    }
}
