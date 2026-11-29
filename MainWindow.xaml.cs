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

namespace WPF_C_
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow() {}

        private void CheckAnswer(object sender, RoutedEventArgs e) 
        {
            int points = 0;
            if (FirstCorrect.IsChecked == true) 
            {
                points += 10;
            }

            if (SecondCorrect.IsChecked == true)
            {
                points += 10;
            }

            if (ThirdSecond.IsChecked == true && ThirdThird.IsChecked == true)
            {
                points += 20;
            }
            else if (ThirdSecond.IsChecked == true || ThirdThird.IsChecked == true)
            {
                points += 10;
            }

            if (FourtnSecond.IsChecked == true && FourthFourth.IsChecked == true)
            {
                points += 20;
            }
            else if (FourtnSecond.IsChecked == true || FourthFourth.IsChecked == true) 
            {
                points += 10;
            }
            
            OutputPoints.Text = "Кол-во баллов -> " + points.ToString() + "/60";
            
        }
    }   
}