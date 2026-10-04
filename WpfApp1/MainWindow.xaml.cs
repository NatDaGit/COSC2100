// Author:  Nathan
// Created: September 20, 2026
// Updated: September 25, 2026
// Description: Outputs the area and perimeter of two values

using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Calculate(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(textWidth.Text, out double width) && double.TryParse(textLength.Text, out double length))
            {
                double perimeter = (length + width)*2;
                double area = length*width;
                textPerimiter.Text = perimeter.ToString();
                textArea.Text = area.ToString();
            } else
            {
                textPerimiter.Text = "error";
                textArea.Text = "error";
            }
        }

        private void ResetClick(object sender, RoutedEventArgs e)
        {
            textLength.Text = "";
            textWidth.Text = "";
            textArea.Text = "";
            textPerimiter.Text = "";
        }
    }
}