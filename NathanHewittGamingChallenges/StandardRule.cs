using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;

namespace NathanHewittGamingChallenges
{
    internal class StandardRule : Rule
    {

        // The standard rule constructor.
        public StandardRule(string action, string consequence, double time)
        {
            try { Action = action; } 
            catch (InvalidRuleException e) { Console.WriteLine("The action for this rule is invalid"); }

            try { Consequence = consequence; }
            catch (InvalidRuleException e) { Console.WriteLine("The consequence for this rule is invalid"); }
            if (time > 0)
            {
                try { Time = time; }
                catch (InvalidRuleException e) { Console.WriteLine("The time for this rule is invalid"); }
            } else
            {
                Console.WriteLine("The time for this rule is invalid");
            }
        }
    }
}
