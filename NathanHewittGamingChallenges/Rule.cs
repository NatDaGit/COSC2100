using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;

namespace NathanHewittGamingChallenges
{
    // The rule class, used to store each of the 3 rules.
    internal abstract class Rule
    {
        // The three components of a rule; the action, the consequence, and the time (in seconds).
        protected string action;
        protected string consequence;
        protected double time;
        protected bool IsDisabled = false;
        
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

        public class InvalidRuleException : Exception
        {
            public InvalidRuleException() {
                
            }

            public InvalidRuleException(string message) : base(message)
            {

            }

            public InvalidRuleException(string message, Exception innerException) : base(message, innerException)
            {

            }
        }
    }
}
