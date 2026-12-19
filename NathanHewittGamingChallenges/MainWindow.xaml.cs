using System.CodeDom;
using System.Runtime.Intrinsics.X86;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.IO;
using System.Text.Json;


namespace NathanHewittGamingChallenges
{
    /*
    Nathan Hewitt
    Assignment 2: gaming challenges
    2026.11.29
    COSC2100
    */

    public partial class MainWindow : Window
    {
        // Setting up initial rules and rule attributes they are made static for easier program access
        //
        // Each of the two top lists has 10 possible results related to TLOZ:BOTW.
        // Additionally, the order from left to right constitutes their difficulty level used within the program.
        static string[] actionList = ["If you find a korok, ", "If you get hit, ", "If you die, ","If you trigger a cutscene, ","If you use any elements, ", "If you use a bomb, ", "If you fail a parry, ", "If you open a chest, ", "If you break a weapon, ", "If you take fall damage, ","If you kill an enemy, "];
        static string[] consequenceList = ["buy a bottle of milk.", "you can't use your shiekah slate until time ends.", "donate 50 dollars to charity.", "equip random gear.", "teleport to a random shrine.", "unequip your armor.", "shoot an expensive gem with your bow.", "reset to your most recent save.", "sell all of your arrows.", "put on a blindfold"];
        static int[] timeList = [300, 600, 900];

        // All three of these blocks are used to initialize the rules, using randomly selected results.
        static int action1Severity = Random.Shared.Next(0, actionList.Length - 1);
        static int consequence1Severity = Random.Shared.Next(0, consequenceList.Length - 1);
        static string action1 = actionList[action1Severity];
        static string consequence1 = consequenceList[consequence1Severity];
        static int time1 = timeList[0];

        static int action2Severity = Random.Shared.Next(0, actionList.Length - 1);
        static int consequence2Severity = Random.Shared.Next(0, consequenceList.Length - 1);
        static string action2 = actionList[action2Severity];
        static string consequence2 = consequenceList[consequence2Severity];
        static int time2 = timeList[1];

        static int action3Severity = Random.Shared.Next(0, actionList.Length - 1);
        static int consequence3Severity = Random.Shared.Next(0, consequenceList.Length - 1);
        static string action3 = actionList[action3Severity];
        static string consequence3 = consequenceList[consequence3Severity];
        static int time3 = timeList[2];

        int actionSeverity;
        int consequenceSeverity;
        int secondsElapsed;

        // The initialization of the three rules.
        static SeverityRule ruleOne = new SeverityRule(action1, consequence1, time1, (action1Severity + consequence1Severity));
        static SeverityRule ruleTwo = new SeverityRule(action2, consequence2, time2, (action2Severity + consequence2Severity));
        static SeverityRule ruleThree = new SeverityRule(action3, consequence3, time3, (action3Severity + consequence3Severity));

        // Storing the rule's times as more accessible variables.
        double seconds1 = ruleOne.Time;
        double seconds2 = ruleTwo.Time;
        double seconds3 = ruleThree.Time;
        public static int elapsedTime = 0;

        // A dictionary used to store the rules with text names, for easier relation to wpf stuff.
        static Dictionary<string, SeverityRule> rules = new Dictionary<string, SeverityRule>{
                { "rule1", ruleOne },
                { "rule2", ruleTwo },
                { "rule3", ruleThree }
            };

        // Initializes the main window.
        public MainWindow()
        {
            // Initializing the main window.
            InitializeComponent();
            this.Show();

            // Creates the child window and assigns its parent as this window.
            var window = new SecondWindow
            {
                DataContext = this,
                Owner = this
            };
            window.Show();

            // Prompts user to choose whether to use old data or new data.
            MessageBoxResult result = MessageBox.Show("Would you like to load previous data?", "", MessageBoxButton.YesNo, MessageBoxImage.Question);

            // Checks if there is valid saved data.
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    window.StartupSetter();
                    elapsedTime = window.GetTimeElapsed();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: No valid save.");
                }
            }
            else
            {
                // Calls the set goal method to get a fresh goal if data cant be retrieved.
                window.SetGoal();
            }

            // Checks for severity, assigning a skull if applicable.
            rule1.Content = (ruleOne.Action + ruleOne.Consequence);
            if (ruleOne.SeverityLevel > 14)
            {
                label1.Content = "Rule 1 💀";
            }
            rule2.Content = (ruleTwo.Action + ruleTwo.Consequence);
            if (ruleTwo.SeverityLevel > 14)
            {
                label2.Content = "Rule 2 💀";
            }
            rule3.Content = (ruleThree.Action + ruleThree.Consequence);
            if (ruleThree.SeverityLevel > 14)
            {
                label3.Content = "Rule 1 💀";
            }

            TickDown(window);
        }

        

        // This method is used to make the timer go down by one second each second.
        private async Task TickDown(SecondWindow window)
        {

            // Assigns the countdown timespan.
            using var countdown = new PeriodicTimer(TimeSpan.FromSeconds(1));

            // This loop runs after every second.
            while (await countdown.WaitForNextTickAsync())
            {
                if (!paused)
                {
                    elapsedTime++;
                    window.SetTimeElapsed(TimeSpan.FromSeconds(elapsedTime).ToString(@"mm\:ss"));
                }

                // Each of these statements checks if the application is paused, and doesnt update it if so.
                if (!paused && seconds1 >= 0)
                {
                    // Gets and outputs the seconds in proper format.
                    string formattedMinutes1 = TimeSpan.FromSeconds(seconds1).ToString(@"mm\:ss");
                    timer1.Content = formattedMinutes1;
                    // Reduces the second value by 1.
                    seconds1--;
                }
                // Each of these else statements replaces a rule when it runs out of time, while also updating the timer.
                else if (seconds1 <= 0)
                {
                    // Reassigns the seconds value.
                    seconds1 = ruleOne.Time;
                    // Assigns new random values to the expiring rule.
                    actionSeverity = Random.Shared.Next(0, actionList.Length - 1);
                    consequenceSeverity = Random.Shared.Next(0, consequenceList.Length - 1);
                    ruleOne.Action = actionList[actionSeverity];
                    ruleOne.Consequence = consequenceList[consequenceSeverity];
                    ruleOne.SeverityLevel = actionSeverity + consequenceSeverity;

                    // Updates the rule element in wpf.
                    rule1.Content = (ruleOne.Action + ruleOne.Consequence);

                    // Changes the corresponding label accordingly
                    if (ruleOne.SeverityLevel > 14)
                    {
                        label1.Content = "Rule 1 &#x1F480;";
                    }
                    else
                    {
                        label1.Content = "Rule 1";
                    }

                    // Same as above, updates the wpf element for the timer.
                    string formattedMinutes1 = TimeSpan.FromSeconds(seconds1).ToString(@"mm\:ss");
                    timer1.Content = formattedMinutes1;
                    window.IncrementFinishedRules();
                    seconds1--;
                }

                // Same as above but for rule 2.
                if (!paused && seconds2 >= 0)
                {
                    string formattedMinutes2 = TimeSpan.FromSeconds(seconds2).ToString(@"mm\:ss");
                    timer2.Content = formattedMinutes2;
                    seconds2--;
                }
                else if (seconds2 <= 0)
                {
                    seconds2 = ruleTwo.Time;
                    actionSeverity = Random.Shared.Next(0, actionList.Length - 1);
                    consequenceSeverity = Random.Shared.Next(0, consequenceList.Length - 1);
                    ruleTwo.Action = actionList[actionSeverity];
                    ruleTwo.Consequence = consequenceList[consequenceSeverity];
                    ruleTwo.SeverityLevel = actionSeverity + consequenceSeverity;

                    // Updats the rule element in wpf.
                    rule2.Content = (ruleTwo.Action + ruleTwo.Consequence);

                    // Changes the corresponding label accordingly
                    if (ruleTwo.SeverityLevel > 14)
                    {
                        label2.Content = "Rule 2 &#x1F480;";
                    }
                    else
                    {
                        label2.Content = "Rule 2";
                    }
                    string formattedMinutes2 = TimeSpan.FromSeconds(seconds2).ToString(@"mm\:ss");
                    timer2.Content = formattedMinutes2;
                    window.IncrementFinishedRules();
                    seconds2--;
                }

                // For rule 3.
                if (!paused && seconds3 >= 0)
                {
                    string formattedMinutes3 = TimeSpan.FromSeconds(seconds3).ToString(@"mm\:ss");
                    timer3.Content = formattedMinutes3;
                    seconds3--;
                }
                else if (seconds3 <= 0)
                {
                    seconds3 = ruleThree.Time;
                    actionSeverity = Random.Shared.Next(0, actionList.Length - 1);
                    consequenceSeverity = Random.Shared.Next(0, consequenceList.Length - 1);
                    ruleThree.Action = actionList[action3Severity];
                    ruleThree.Consequence = consequenceList[consequenceSeverity];
                    ruleThree.SeverityLevel = actionSeverity + consequenceSeverity;

                    // Updats the rule element in wpf.
                    rule3.Content = (ruleThree.Action + ruleThree.Consequence);

                    // Changes the corresponding label accordingly
                    if (ruleThree.SeverityLevel > 14)
                    {
                        label3.Content = "Rule 3 &#x1F480;";
                    }
                    else
                    {
                        label3.Content = "Rule 3";
                    }
                    string formattedMinutes3 = TimeSpan.FromSeconds(seconds3).ToString(@"mm\:ss");
                    timer3.Content = formattedMinutes3;
                    window.IncrementFinishedRules();
                    seconds3--;
                }
            }
        }

        // This button method will reroll the corresponding rule.
        public void Reroll(object sender, EventArgs e)
        {
            // Checks if the sender is a button.
            if (sender is Button)
            {
                // Assigns the button as a variable for easier access.
                var button = sender as Button;
                // Gets the last character of the button xname, then uses it to find the relevant rule.
                char lastChar = (button.Name)[^1];
                string buttonName = ("reroll" + (lastChar));
                string labelName = ("label" +  (lastChar));
                if (rules.TryGetValue("rule"+lastChar, out SeverityRule selectedRule))
                {
                    // Rerolls all aspects of the rule except the timer
                    actionSeverity = Random.Shared.Next(0, actionList.Length - 1);
                    consequenceSeverity = Random.Shared.Next(0, consequenceList.Length - 1);
                    selectedRule.Action = actionList[actionSeverity];
                    selectedRule.Consequence = consequenceList[consequenceSeverity];
                    selectedRule.SeverityLevel = actionSeverity + consequenceSeverity;
                    
                    if (screen.FindName(labelName) is Label ruleLabel) 
                    {
                        if (selectedRule.SeverityLevel > 14)
                        {
                            ruleLabel.Content = "Rule "+lastChar+" &#x1F480;";
                        }
                        else
                        {
                            ruleLabel.Content = "Rule " + lastChar;
                        }
                    }
                    
                    // Determines which is the last character and resets the timer of that rule properly.
                    if (lastChar == '1')
                    {
                        seconds1 = selectedRule.Time;
                    }
                    else if (lastChar == '2')
                    {
                        seconds2 = selectedRule.Time;
                    }
                    else if (lastChar == '3')
                    {
                        seconds3 = selectedRule.Time;
                    }

                    if (screen.FindName("rule" + lastChar) is Label selectedLabel)
                    {
                        // Assigns the new values to the rule if the rule is valid.
                        selectedLabel.Content = (selectedRule.Action + selectedRule.Consequence);
                    }
                }

                // This section resets the corresponding timer.
                if (screen.FindName(buttonName) is Button labelClicked)
                {
                    string resetTimer = ("timer" + lastChar);
                    if (screen.FindName(resetTimer) is Label ruleTimer)
                    {
                        ruleTimer.Content = TimeSpan.FromSeconds(selectedRule.Time).ToString(@"mm\:ss");

                    }
                }
            }
        }

        // A bool used through the program to indicate if the program is paused.
        bool paused = true;
        public void Pause(object sender, RoutedEventArgs e) {
            // Changes the label of the button between unpause and pause.
            if (!paused)
            {
                pauseButton.Content = "Unpause";
            } 
            else
            {
                pauseButton.Content = "Pause";
            }

            // Toggles the pause value.
            paused = !paused;
        }

        // Method to pause the program, and fully remake all rules and timers..
        public void Reset(object sender, RoutedEventArgs e)
        {
            Pause(sender, e);
            Reroll(reroll1, e);
            Reroll(reroll2, e);
            Reroll(reroll3, e);
        }

    }
}