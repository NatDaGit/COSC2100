using System;
using System.Collections.Generic;
using System.Text;

namespace NathanHewittGamingChallenges
{
    internal class SeverityRule : StandardRule
    {
        // The severity level value unique to this subclass.
        protected double severityLevel;

        // Get/Set method
        public double SeverityLevel
        {
            get { return severityLevel; }
            set { severityLevel = value; }
        }

        // The severity rule constructor.
        public SeverityRule(string action, string consequence, double time, double severityLevel) : base(action, consequence, time)
        {
            try { SeverityLevel = severityLevel; }
            catch (InvalidRuleException e) { Console.WriteLine("The severity level for this rule is invalid"); }
        }
    }
}
