using Microsoft.VisualBasic;
using System.Runtime.Intrinsics.X86;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.IO;


namespace NathanHewittGamingChallenges
{
    /*
    Nathan Hewitt
    Assignment 4: gaming challenges extended
    2026.11.29
    COSC2100
    */
    
    // The child window used to display elapsed time, completed rules, and the current goal.
    public partial class SecondWindow : Window
    {

        // This int is used to store the count of completed rules.
        static int rulesCount = 0;
        public SecondWindow()
        {
            InitializeComponent();
        }

        // This method is used to get the contents stored within the json file, then apply them to each of the relevant fields.
        public void StartupSetter()
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            string jsonString = File.ReadAllText("SaveData.json");

            User? user = JsonSerializer.Deserialize<User>(jsonString);

            timeElapsed.Content = TimeSpan.FromSeconds(user.timeElapsed).ToString(@"mm\:ss");

            rulesCompleted.Content = user.finishedRules;
            // Applies the saves value to the rulesCount value used within this class.
            rulesCount = user.finishedRules;

            currentGoal.Content = user.currentGoal;
        }

        // Sets elapsed time.
        public void SetTimeElapsed(string elapsed)
        {
            timeElapsed.Content = elapsed;
        }

        // Gets elapsed time.
        public int GetTimeElapsed()
        {
            return MainWindow.elapsedTime;
        }

        // prompts user to set goal.
        public void SetGoal()
        {
            string input = Interaction.InputBox("Input your goal.");

            if (!string.IsNullOrWhiteSpace(input))
            {
                currentGoal.Content = input;
            }
        }

        // Overloaded method for the button.
        public void SetGoal(object sender, EventArgs e)
        {
            string input = Interaction.InputBox("Input your goal.");

            if (!string.IsNullOrWhiteSpace(input))
            {
                currentGoal.Content = input;
            }
        }


        // Method to get goal.
        public string GetGoal()
        {
            return currentGoal.Content.ToString();
        }

        public void IncrementFinishedRules()
        {
            rulesCount++;
            rulesCompleted.Content = rulesCount;
        }

        // Method to get the cunt of finished rules.
        public int GetFinishedRules()
        {
            return rulesCount;
        }

        // Record for saved information. Only a few values, mainly to prove I know how.
        public record User(int finishedRules, int timeElapsed, string currentGoal);

        // Method to save all information, then close both windows and exit.
        public void SaveAndExit(object sender, RoutedEventArgs e)
        {
            var profile = new User(GetFinishedRules(), GetTimeElapsed(), GetGoal());
            string jsonString = JsonSerializer.Serialize(profile);
            File.WriteAllText("SaveData.json", jsonString);
            Window parentWindow = Window.GetWindow(this);
            parentWindow?.Close();
            Close();
        }
    }       
}