using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Collections.Generic;
using System.Linq;
namespace WPF_C_
{
    public partial class MainWindow : Window
    {
        private string category;
        private ObservableCollection<Game> games;
        public MainWindow()
        {
            InitializeComponent();
            countriesComboBox.ItemsSource = new List<string> {"Название","Компания", "Жанр", "Цена"};
            games = new ObservableCollection<Game>();
            

            var game1 = new Game
            {
                Name = "Devil May Cry 5",
                Company = "Capcom",
                Genre = "Slasher",
                price = "14549 ₸"
            };

            var game2 = new Game 
            {
                Name = "Grand Theft Auto 6",
                Company = "Rockstar Games",
                Genre = "Action adventure",
                price = "48000 ₸"
            };

            var game3 = new Game 
            {
                Name = "Cyberpunk 2077",
                Company = "CD Projekt RED",
                Genre = "Action RPG",
                price = "17999 ₸"
            };

            games.Add(game1);
            games.Add(game2);
            games.Add(game3);
            ListBoxProducts.ItemsSource = games;
        }
        private void countriesComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) 
        {
            if (sender is ComboBox comboBox) 
            {
                category = comboBox.SelectedItem as string;
            }
        }
        private void Button_Search(object sender, RoutedEventArgs e)
        {
            if (sender is Button) 
            {
                string search = TextBoxSerchString.Text.ToLower();
                switch (category)
                {
                    case "Название":
                        var searchNames = games.Where(g => g.Name.ToLower() == search);
                        if (searchNames.Count() > 0)
                        {
                            ListBoxProducts.ItemsSource = searchNames;
                        }
                        else 
                        {
                            ListBoxProducts.ItemsSource = games;
                        }
                        break;
                    case "Компания":
                        var searchCompany = games.Where(g => g.Company.ToLower() == search);
                        if (searchCompany.Count() > 0)
                        {
                            ListBoxProducts.ItemsSource = searchCompany;
                        }
                        else 
                        {
                            ListBoxProducts.ItemsSource = games;
                        }
                        break;

                    case "Жанр":
                        var searchGenre = games.Where(g => g.Genre.ToLower() == search);
                        if (searchGenre.Count() > 0)
                        {
                            ListBoxProducts.ItemsSource = searchGenre;
                        }
                        else 
                        {
                            ListBoxProducts.ItemsSource = games;
                        }
                        break;
                    case "Цена":
                        var searchPrice = games.Where(g => g.price[0..g.price.IndexOf(' ')] == search);
                        if (searchPrice.Count() > 0)
                        {
                            ListBoxProducts.ItemsSource = searchPrice;
                        }
                        else 
                        {
                            ListBoxProducts.ItemsSource = games;
                        }
                        break;
                }
            }
        }

        
    }
}