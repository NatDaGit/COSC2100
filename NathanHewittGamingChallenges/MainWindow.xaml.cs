using System.Windows;
using System.Windows.Controls;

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
        static string[] actionList = ["If you get hit, ", "If you break a weapon, ", "If you take fall damage, ","If you use a bomb, ","If you fail a parry, ","If you find a korok, ","If you open a chest, ","If you die, ","If you trigger a cutscene, ","If you use any elements, ","If you kill an enemy, "];
        static string[] consequenceList = ["unequip your armor.", "buy a bottle of milk.", "reset to your most recent save.","you can't use your shiekah slate until time ends.","sell all of your arrows.","shoot an expensive gem with your bow.","put on a blindfold","donate 50 dollars to charity.","equip random gear.","teleport to a random shrine."];
        static double[] timeList = [300, 600, 900];

        // All three of these blocks are used to initialize the rules, using randomly selected results.
        static string action1 = actionList[Random.Shared.Next(0, 10)];
        static string consequence1 = consequenceList[Random.Shared.Next(0, 10)];
        static double time1 = timeList[0];

        static string action2 = actionList[Random.Shared.Next(0, 10)];
        static string consequence2 = consequenceList[Random.Shared.Next(0, 10)];
        static double time2 = timeList[1];

        static string action3 = actionList[Random.Shared.Next(0, 10)];
        static string consequence3 = consequenceList[Random.Shared.Next(0, 10)];
        static double time3 = timeList[2];


        // The initialization of the three rules.
        static Rule ruleOne = new Rule(action1, consequence1, time1);
        static Rule ruleTwo = new Rule(action2, consequence2, time2);
        static Rule ruleThree = new Rule(action3, consequence3, time3);

        // A dictionary used to store the rules with text names, for easier relation to wpf stuff.
        static Dictionary<string, Rule> rules = new Dictionary<string, Rule>{
                { "rule1", ruleOne },
                { "rule2", ruleTwo },
                { "rule3", ruleThree }
            };

        // Initializes the main window.
        public MainWindow()
        {
            // Initializing the main window.
            InitializeComponent();

            rule1.Content = (ruleOne.Action + ruleOne.Consequence);
            rule2.Content = (ruleTwo.Action + ruleTwo.Consequence);
            rule3.Content = (ruleThree.Action + ruleThree.Consequence);

            TickDown();
        }

        // This method is used to make the timer go down by one second each second.
        private async Task TickDown()
        {
            // Storing the rule's times as more accessible variables.
            double seconds1 = ruleOne.Time;
            double seconds2 = ruleTwo.Time;
            double seconds3 = ruleThree.Time;

            // Assigns the countdown timespan.
            using var countdown = new PeriodicTimer(TimeSpan.FromSeconds(1));

            // This loop runs after every second.
            while (await countdown.WaitForNextTickAsync())
            {
                // Each of these statements checks if the application is paused, and doesnt update it if so.
                if (!paused && seconds1 >= 0)
                {
                    // Gets and outputs the seconds in proper format.
                    string formattedMinutes1 = TimeSpan.FromSeconds(seconds1).ToString(@"mm\:ss");
                    timer1.Content = formattedMinutes1;
                    // Reduces the second value by 1.
                    seconds1--;
                // Each of these else statements replaces a rule when it runs out of time, while also updating the timer.
                } else if (seconds1 <= 0)
                {
                    // Reassigns the seconds value.
                    seconds1 = ruleOne.Time;
                    // Assigns new random values to the expiring rule.
                    ruleOne.Action = actionList[Random.Shared.Next(0, 10)];
                    ruleOne.Consequence = consequenceList[Random.Shared.Next(0, 10)];
                    // Updats the rule element in wpf.
                    rule1.Content = (ruleOne.Action + ruleOne.Consequence);

                    // Same as above, updates the wpf element for the timer.
                    string formattedMinutes1 = TimeSpan.FromSeconds(seconds1).ToString(@"mm\:ss");
                    timer1.Content = formattedMinutes1;
                    seconds1--;
                }

                // Same as above but for rule 2.
                if (!paused && seconds2 >= 0)
                {
                    string formattedMinutes2 = TimeSpan.FromSeconds(seconds2).ToString(@"mm\:ss");
                    timer2.Content = formattedMinutes2;
                    seconds2--;
                } else if (seconds2 <= 0)
                {
                    seconds2 = ruleTwo.Time;
                    ruleTwo.Action = actionList[Random.Shared.Next(0, 10)];
                    ruleTwo.Consequence = consequenceList[Random.Shared.Next(0, 10)];
                    rule2.Content = (ruleTwo.Action + ruleTwo.Consequence);
                    string formattedMinutes2 = TimeSpan.FromSeconds(seconds2).ToString(@"mm\:ss");
                    timer2.Content = formattedMinutes2;
                    seconds2--;
                }

                // For rule 3.
                if (!paused && seconds3 >= 0)
                {
                    string formattedMinutes3 = TimeSpan.FromSeconds(seconds3).ToString(@"mm\:ss");
                    timer3.Content = formattedMinutes3;
                    seconds3--;
                }else if (seconds3 <= 0)
                {
                    seconds3 = ruleThree.Time;
                    ruleThree.Action = actionList[Random.Shared.Next(0, 10)];
                    ruleThree.Consequence = consequenceList[Random.Shared.Next(0, 10)];
                    rule3.Content = (ruleThree.Action + ruleThree.Consequence);
                    string formattedMinutes3 = TimeSpan.FromSeconds(seconds3).ToString(@"mm\:ss");
                    timer3.Content = formattedMinutes3;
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
                if (rules.TryGetValue("rule"+lastChar, out Rule selectedRule))
                {
                    // Rerolls all aspects of the rule excep the timer.
                    selectedRule.Action = actionList[Random.Shared.Next(0, 10)];
                    selectedRule.Consequence = consequenceList[Random.Shared.Next(0, 10)];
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
        bool paused = false;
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