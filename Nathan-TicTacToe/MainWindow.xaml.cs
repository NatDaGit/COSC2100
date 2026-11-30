using Microsoft.VisualBasic;
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;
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
            // NamesGet prompts the players to input their names.
            NamesGet();
            // Glewep
        }
        // This boolean tracks which turn it is, with true and false correlating to player 1 and 2 respectively
        private bool turn = true;
        // This character is tied to which the most recently placed character was.
        private char contentChar = 'X';
        // These strings store both player names.
        private string player1;
        private string player2;
        private bool resetCheck = false;
        // Winnerfound tracks whether a winner has been found yet.
        private bool winnerFound = false;
        // This int tracks how many squares have been pressed.
        private int filledCount = 0;

        // This method covers the action of clicking a square on the board, and all possible results.
        private void Rectangle_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is Rectangle)
            {
                // Gets the rectangle that the user clicked and makes it dark grey.
                var rectSelected = sender as Rectangle;
                rectSelected.Fill = System.Windows.Media.Brushes.DarkGray;

                // Gets the last character of the rectangle name, that being the number.
                char lastChar = (rectSelected.Name)[^1];

                // Assigns the full name of the rectangle's corresponding label.
                string labelName = ("text" + (lastChar));

                // Checks if the name is valid, and if it is, assigns it as labelclicked.
                if (board.FindName(labelName) is Label labelClicked)
                {
                    // Assigns the label value and assigns the correct valueto contentChar.
                    if (turn == true)
                    {
                        labelClicked.Content = "X";
                        contentChar = 'X';
                    }
                    else
                    {
                        labelClicked.Content = "0";
                        contentChar = '0';
                    }
                    // This series of statements checks whether any line has a row of the current player's letter
                    if (CheckLine("1", "2", "3", contentChar))
                    {
                        // If any of these find a row, winnerFound is set to true.
                        winnerFound = true;
                    }
                    if (CheckLine("4", "5", "6", contentChar))
                    {
                        winnerFound = true;
                    }
                    if (CheckLine("7", "8", "9", contentChar))
                    {
                        winnerFound = true;
                    }
                    if (CheckLine("1", "4", "7", contentChar))
                    {
                        winnerFound = true;
                    }
                    if (CheckLine("2", "5", "8", contentChar))
                    {
                        winnerFound = true;
                    }
                    if (CheckLine("3", "6", "9", contentChar))
                    {
                        winnerFound = true;
                    }
                    if (CheckLine("1", "5", "9", contentChar))
                    {
                        winnerFound = true;
                    }
                    if (CheckLine("3", "5", "7", contentChar))
                    {
                        winnerFound = true;
                    }

                    // If a winner is found, this section will output a box stating the winner, giving them a point, then reset the board.
                    if (winnerFound == true)
                    {
                        if (contentChar == 'X')
                        {
                            MessageBox.Show(player1 + " wins!");
                            xPointsNumber.Content = int.Parse(xPointsNumber.Content.ToString())+1;
                        } else
                        {
                            MessageBox.Show(player2 + " wins!");
                            oPointsNumber.Content = int.Parse(oPointsNumber.Content.ToString()) + 1;
                        }
                        BoardReset();
                        winnerFound = false;
                        // If no winner was found, and the board is filled, the game is tied and the board is reset.
                    } else if (filledCount == 8)
                    {
                        MessageBox.Show("Tie! Try again.");
                        BoardReset();
                    }
                    else
                    {
                        filledCount++;
                    }
                }
            }



            // Aternates the turn.
            turn = !turn;
            // Alternates the playerTurn content.
            if (contentChar == '0')
            {
                playerTurn.Content = ("Player turn: " + player1);
            }
            else
            {
                playerTurn.Content = ("Player turn: " + player2);
            }
        }

        // This method is called and returns true if all selected boxes have the same content character
        private bool CheckLine(string box1, string box2, string box3, char contentChar)
        {
            // Turns all 3 box numbers into their full xname
            string box1Name = ("text" + (box1));
            string box2Name = ("text" + (box2));
            string box3Name = ("text" + (box3));

            // used to confirm that the names correspond to labels, then uses the labels
            if ((board.FindName(box1Name) is Label label1) && (board.FindName(box2Name) is Label label2) && (board.FindName(box3Name) is Label label3))
            {
                string turn = contentChar.ToString();
                // The full check to match each content with the current turn, then returns the corresponding boolean
                if ((label1.Content.ToString() == turn) && 
                    (label2.Content.ToString() == turn) && 
                    (label3.Content.ToString() == turn))
                {
                    return true;
                } else {
                    return false;
                }
            }


            return false;
        }

        
        private void NamesGet()
        {
            // Prompts players for names, applies them, then sets the player turn indicator
            player1 = Interaction.InputBox("Enter player X's name:");
            player2 = Interaction.InputBox("Enter player O's name:");
            xName.Content = player1;
            oName.Content = player2;
            if (contentChar == 'X')
            {
                playerTurn.Content = ("Player turn: " + player1);
            }
            else
            {
                playerTurn.Content = ("Player turn: " + player2);
            }
        }

        // This method resets just the board and related variables.
        private void BoardReset()
        {
            text1.Content = string.Empty;
            text2.Content = string.Empty;
            text3.Content = string.Empty;
            text4.Content = string.Empty;
            text5.Content = string.Empty;
            text6.Content = string.Empty;
            text7.Content = string.Empty;
            text8.Content = string.Empty;
            text9.Content = string.Empty;
            square1.Fill = System.Windows.Media.Brushes.White;
            square2.Fill = System.Windows.Media.Brushes.White;
            square3.Fill = System.Windows.Media.Brushes.White;
            square4.Fill = System.Windows.Media.Brushes.White;
            square5.Fill = System.Windows.Media.Brushes.White;
            square6.Fill = System.Windows.Media.Brushes.White;
            square7.Fill = System.Windows.Media.Brushes.White;
            square8.Fill = System.Windows.Media.Brushes.White;
            square9.Fill = System.Windows.Media.Brushes.White;
            filledCount = 0;
            
        }

        // Full application reset.
        private void Reset(object sender, RoutedEventArgs e)
        {
            BoardReset();
            xName.Content = "";
            oName.Content = "";
            xPointsNumber.Content = "0";
            oPointsNumber.Content = "0";
            contentChar = 'X';
            playerTurn.Content = "Player turn: ";
            NamesGet();

        }

        // Closes the application window.
        private void Exit(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}