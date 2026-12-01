using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
namespace WPF_C_
{
    public partial class MainWindow : Window
    {
        private int _index = 0;
        private ObservableCollection<Game> games;
        private ObservableCollection<string> _genre = new ObservableCollection<string> { "Slasher", "Action adventure", "Action RPG" };
        public MainWindow()
        {
            InitializeComponent();
            countriesComboBox.ItemsSource = _genre;
            games = new ObservableCollection<Game>();
            

            var game1 = new Game
            {
                Name = "Devil May Cry 5",
                Company = "Capcom",
                Genre = "Slasher",
                price = "14549 ₸",
                URL = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSWLktA7smNdjE1MTITHHcdA1i3Tr-sMsS_nRts5nAguLO_I3OofsVFYmuv&s=10"
            };

            var game2 = new Game
            {
                Name = "Grand Theft Auto 6",
                Company = "17999",
                Genre = "Action adventure",
                price = "48000 ₸",
                URL = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTj4y11gm0ObUJp8B_Ejpp7INqLHv73dhJPZIHhR4Bzrg&s"
            };

            var game3 = new Game 
            {
                Name = "Cyberpunk 2077",
                Company = "CD Projekt RED",
                Genre = "Action RPG",
                price = "17999 ₸",
                URL = "https://www.cyberpunk.net/build/images/social-thumbnail-en-ddcf4d23.jpg"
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
                string genre = comboBox.SelectedItem as string;
                var sortingGenre = games.Where(g => g.Genre.ToLower() == genre.ToLower());
                ListBoxProducts.ItemsSource = sortingGenre;
            }
        }

        private void DinamicSearch(object sender, TextChangedEventArgs e) 
        {
            if (sender is TextBox textBox) 
            {
                var dinamicList = games.Where(g => g.Name.ToLower().Contains(textBox.Text.ToLower()));
                var dinamicList1 = dinamicList.Union(games.Where(g => g.Company.ToLower().Contains(textBox.Text.ToLower())));
                var dinamicList2 = dinamicList1.Union(games.Where(g => g.price[0..g.price.IndexOf(' ')].Contains(textBox.Text)));
                ListBoxProducts.ItemsSource = dinamicList2;
            }
        }

        private void DeleteGame(object sender, RoutedEventArgs e) 
        {
            if (sender is Button btn && btn.DataContext is Game item) 
            {
                games.Remove(item);
            }
        }

        private void NewGame(object sender, RoutedEventArgs e) 
        {
            if (sender is Button)
            {
                Game newGame = new Game();
                if (NewName.Text != null && NewName.Text.Replace(" ","") != "")
                {
                    newGame.Name = NewName.Text;
                }
                else 
                {
                    return;
                }
                if (NewCompany.Text != null && NewCompany.Text.Replace(" ", "") != "")
                {
                    newGame.Company = NewCompany.Text;
                }
                else
                {
                    return;
                }
                if (NewGenre.Text != null && NewGenre.Text.Replace(" ", "") != "")
                {
                    newGame.Genre = NewGenre.Text;
                    if (countriesComboBox.Items.Cast<string>().ToList().Where(g => g == NewGenre.Text).Count() == 0)
                    {
                        _genre.Add(NewGenre.Text);
                    }
                }
                else
                {
                    return;
                }
                if (NewPrice.Text.IndexOf(' ') >= 0 && !string.IsNullOrEmpty(NewPrice.Text[0..NewPrice.Text.IndexOf(' ')]) && NewPrice.Text[0..NewPrice.Text.IndexOf(' ')].All(char.IsDigit) && NewPrice.Text.Replace(" ", "") != "")
                {
                    newGame.price = NewPrice.Text;
                }
                else
                {
                    return;
                }
                if (NewURL.Text != null && NewURL.Text.Replace(" ", "") != "")
                {
                    newGame.URL = NewURL.Text;
                }
                else 
                { 
                    return; 
                }

                games.Add(newGame);
            }

        }

        private void ListBoxItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is ListBoxItem item && item.DataContext is Game data)
            {
                ModifiedName.Text = data.Name;
                ModifiedCompany.Text = data.Company;
                ModifiedGenre.Text = data.Genre;
                ModifiedPrice.Text = data.price;
                ModifiedURL.Text = data.URL;
                _index = games.IndexOf(data);
            }
        }

        private void ModifiedGame(object sender, RoutedEventArgs e) 
        {
            if (sender is Button) 
            {
                Game newGame = new Game();
                if (ModifiedName.Text != null && ModifiedName.Text.Replace(" ", "") != "")
                {
                    newGame.Name = ModifiedName.Text;
                }
                else
                {
                    return;
                }
                if (ModifiedCompany.Text != null && ModifiedCompany.Text.Replace(" ", "") != "")
                {
                    newGame.Company = ModifiedCompany.Text;
                }
                else
                {
                    return;
                }
                if (ModifiedGenre.Text != null && ModifiedGenre.Text.Replace(" ", "") != "")
                {
                    newGame.Genre = ModifiedGenre.Text;
                    if (countriesComboBox.Items.Cast<string>().ToList().Where(g => g == ModifiedGenre.Text).Count() == 0)
                    {
                        _genre.Add(ModifiedGenre.Text);
                    }
                    if (countriesComboBox.Items.Cast<string>().ToList().Where(g => g == games[_index].Genre).Count() == 1)
                    {
                        _genre.Remove(games[_index].Genre);
                    }
                }
                else
                {
                    return;
                }
                if (ModifiedPrice.Text.IndexOf(' ') >= 0 && !string.IsNullOrEmpty(ModifiedPrice.Text[0..ModifiedPrice.Text.IndexOf(' ')]) && ModifiedPrice.Text[0..ModifiedPrice.Text.IndexOf(' ')].All(char.IsDigit) && ModifiedPrice.Text.Replace(" ", "") != "")
                {
                    newGame.price = ModifiedPrice.Text;
                }
                else
                {
                    return;
                }
                if (ModifiedURL.Text != null && ModifiedURL.Text.Replace(" ", "") != "")
                {
                    newGame.URL = ModifiedURL.Text;
                }
                else
                {
                    return;
                }

                games[_index] = newGame;
            }
        }
    }
}