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
using System.Windows.Media;
namespace WPF_C_
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Pet> pets = new ObservableCollection<Pet>
            {
                new Pet
                {
                    Name = "Барсик",
                    Description = "Красивый кот",
                    Age = 3
                },
                new Pet
                {
                    Name = "Барсик",
                    Description = "Красивый кот",
                    Age = 3
                },
                new Pet
                {
                    Name = "Барсик",
                    Description = "Красивый кот",
                    Age = 3
                },
                new Pet
                {
                    Name = "Барсик",
                    Description = "Красивый кот",
                    Age = 3
                },
                new Pet
                {
                    Name = "Барсик",
                    Description = "Красивый кот",
                    Age = 3
                }
            };

        private int _index = 0;
        public MainWindow()
        {
            InitializeComponent();
            
            DataGridPets.ItemsSource = pets;
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e) 
        {
            if (sender is Button && DataGridPets.SelectedItem is Pet pet) 
            {
                pets.Remove(pet);
            }
        }

        private void NewPet(object sender, RoutedEventArgs e)
        {
            if (sender is Button) 
            {
                Pet newPet = new Pet();
                if (NewName.Text != null && NewName.Text.Replace(" ", "") != "") 
                {
                    newPet.Name = NewName.Text;
                }
                else { return; }

                if (NewDescription.Text != null && NewDescription.Text.Replace(" ", "") != "")
                {
                    newPet.Description = NewDescription.Text;
                }
                else { return; }

                if (!string.IsNullOrEmpty(NewAge.Text) && NewAge.Text.Replace(" ", "").All(char.IsDigit))
                {
                    newPet.Age = Convert.ToInt32(NewAge.Text);
                }
                else { return; }

                pets.Add(newPet);
            }
        }

        public void ModifiedPet(object sender, RoutedEventArgs e) 
        {
            if (sender is Button && _index < pets.Count())
            {
                Pet newPet = new Pet();
                if (ModifiedName.Text != null && ModifiedName.Text.Replace(" ", "") != "")
                {
                    newPet.Name = ModifiedName.Text;
                }
                else { return; }

                if (ModifiedDescription.Text != null && ModifiedDescription.Text.Replace(" ", "") != "")
                {
                    newPet.Description = ModifiedDescription.Text;
                }
                else { return; }

                if (!string.IsNullOrEmpty(ModifiedAge.Text) && ModifiedAge.Text.Replace(" ", "").All(char.IsDigit))
                {
                    newPet.Age = Convert.ToInt32(ModifiedAge.Text);
                }
                else { return; }

                pets[_index] = newPet;
            }
        }

        private void DataGridRow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is DataGridRow row && row.Item is Pet selectedPet)
            {
                ModifiedName.Text = selectedPet.Name;
                ModifiedDescription.Text = selectedPet.Description;
                ModifiedAge.Text = selectedPet.Age.ToString();
                _index = pets.IndexOf(selectedPet);
            }
        }
    }
}