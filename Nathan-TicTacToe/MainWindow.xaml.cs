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

namespace Nathan_TicTacToe
{

    // Interaction logic for MainWindow.xaml

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            /// Glewep
        }
        private bool turn = true;
        private string currentSquare;

        private void Rectangle_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            turn = !turn;
            if (sender is Rectangle)
            {
                var rect = sender as Rectangle;
                rect.Fill = System.Windows.Media.Brushes.DarkGray;

                char lastChar = (rect.Name)[^1];

                string labelName = ("text" + (lastChar));

                if (this.FindName(labelName) is Label myLabel)
                {
                    if (turn == true)
                    {
                        myLabel.Content = "X";
                    }
                    else
                    {
                        myLabel.Content = "0";
                    }

                }
            }
        }

        private void Reset(object sender, RoutedEventArgs e)
        {
        }

        private void Exit(object sender, RoutedEventArgs e)
        {
        }
    }
}