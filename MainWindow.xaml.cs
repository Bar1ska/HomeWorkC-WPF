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
        public MainWindow()
        {
            
            var expression = "123 + 112 * 5 / 3 / 2";

            var expressionElements1 = expression.Split(' ', StringSplitOptions.TrimEntries).ToList();
            var expressionElements2 = expression.Split(['+', '-', '*', '/'], StringSplitOptions.TrimEntries).ToList();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            mathExpressionTextBlock.Text += "7";
            Answer.Text = null;
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            mathExpressionTextBlock.Text += "8";
            Answer.Text = null;
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            mathExpressionTextBlock.Text += "9";
            Answer.Text = null;
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            if (mathExpressionTextBlock.Text.Length > 0 && mathExpressionTextBlock.Text[mathExpressionTextBlock.Text.Length - 1] != ' ')
            {
                mathExpressionTextBlock.Text += " / ";
                Answer.Text = null;
            }
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            mathExpressionTextBlock.Text += "4";
            Answer.Text = null;
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            mathExpressionTextBlock.Text += "5";
            Answer.Text = null;
        }

        private void Button_Click_7(object sender, RoutedEventArgs e)
        {
            mathExpressionTextBlock.Text += "6";
            Answer.Text = null;
        }

        private void Button_Click_8(object sender, RoutedEventArgs e)
        {
            if (mathExpressionTextBlock.Text.Length > 0 && mathExpressionTextBlock.Text[mathExpressionTextBlock.Text.Length - 1] != ' ')
            {
                mathExpressionTextBlock.Text += " * ";
                Answer.Text = null;
            }
        }

        private void Button_Click_9(object sender, RoutedEventArgs e)
        {
            mathExpressionTextBlock.Text += "1";
            Answer.Text = null;
        }
        private void Button_Click_10(object sender, RoutedEventArgs e)
        {
            mathExpressionTextBlock.Text += "2";
            Answer.Text = null;
        }

        private void Button_Click_11(object sender, RoutedEventArgs e)
        {
            mathExpressionTextBlock.Text += "3";
            Answer.Text = null;
        }

        private void Button_Click_12(object sender, RoutedEventArgs e)
        {
            if (mathExpressionTextBlock.Text.Length > 0 && mathExpressionTextBlock.Text[mathExpressionTextBlock.Text.Length - 1] != ' ')
            {
                mathExpressionTextBlock.Text += " - ";
                Answer.Text = null;
            }
        }

        private void Button_Click_13(object sender, RoutedEventArgs e)
        {
            mathExpressionTextBlock.Text += "0";
            Answer.Text = null;
        }

        private void Button_Click_14(object sender, RoutedEventArgs e)
        {
            var expression = mathExpressionTextBlock.Text;

            var expressionElements1 = expression.Split(' ', StringSplitOptions.TrimEntries).ToList();
            while (expressionElements1.Count > 1) 
            {
                if (expressionElements1.Contains("*") || expressionElements1.Contains("/"))
                {
                    for (int i = 0; i < expressionElements1.Count; ++i)
                    {
                        if (expressionElements1[i] == "*")
                        {
                            expressionElements1.Insert(i, Convert.ToString(Convert.ToInt32(expressionElements1[i - 1]) * Convert.ToInt32(expressionElements1[i + 1])));
                            expressionElements1.RemoveAt(i - 1);
                            expressionElements1.RemoveAt(i);
                            expressionElements1.RemoveAt(i);
                            break;
                        }

                        if (expressionElements1[i] == "/")
                        {
                            try
                            {
                                expressionElements1.Insert(i, Convert.ToString(Convert.ToInt32(expressionElements1[i - 1]) / Convert.ToInt32(expressionElements1[i + 1])));
                                expressionElements1.RemoveAt(i - 1);
                                expressionElements1.RemoveAt(i);
                                expressionElements1.RemoveAt(i);
                                break;
                            }
                            catch
                            {
                                expressionElements1.Clear();
                                expressionElements1.Add("Error!!!");
                                break;
                            }
                        }
                    }
                }
                else 
                {
                    for (int i = 0; i < expressionElements1.Count; ++i)
                    {
                        if (expressionElements1[i] == "+")
                        {
                            expressionElements1.Insert(i, Convert.ToString(Convert.ToInt32(expressionElements1[i - 1]) + Convert.ToInt32(expressionElements1[i + 1])));
                            expressionElements1.RemoveAt(i - 1);
                            expressionElements1.RemoveAt(i);
                            expressionElements1.RemoveAt(i);
                            break;
                        }

                        if (expressionElements1[i] == "-")
                        {
                            expressionElements1.Insert(i, Convert.ToString(Convert.ToInt32(expressionElements1[i - 1]) - Convert.ToInt32(expressionElements1[i + 1])));
                            expressionElements1.RemoveAt(i - 1);
                            expressionElements1.RemoveAt(i);
                            expressionElements1.RemoveAt(i);
                            break;
                        }
                    }
                }
            }

            mathExpressionTextBlock.Text = null;
            Answer.Text = expressionElements1[0];
        }

        private void Button_Click_15(object sender, RoutedEventArgs e)
        {
            if (mathExpressionTextBlock.Text.Length > 0 && mathExpressionTextBlock.Text[mathExpressionTextBlock.Text.Length - 1] != ' ')
            {
                mathExpressionTextBlock.Text += " + ";
                Answer.Text = null;
            }
        }
    }
}