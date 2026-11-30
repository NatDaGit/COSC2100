using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;

namespace NathanHewittGamingChallenges
{
    // The rule class, used to store each of the 3 rules.
    internal class Rule
    {
        // The three components of a rule; the action, the consequence, and the time (in seconds).
        private string action;
        private string consequence;
        private double time;

        // get/set methods for each of these values.
        public string Action 
        {
            get { return action; }
            set { action = value; }
        }

        public string Consequence
        {
            get { return consequence; }
            set { consequence = value; }
        }

        public double Time
        {
            get { return time; }
            set { time = value; }
        }

        // The rule constructor.
        public Rule(string action, string consequence, double time)
        {
            Action = action;
            Consequence = consequence;
            Time = time;
        }

    }
}
