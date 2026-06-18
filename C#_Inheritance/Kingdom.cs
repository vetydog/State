using System;
using System.Collections.Generic;
using System.Text;

namespace C__Inheritance
{
    internal class Kingdom : State
    {
        public Kingdom() : base() { }

        public Kingdom(string leader, string name, string wayToPower, int population, string termInPower)
            : base(leader, name, wayToPower, population, termInPower)
        {
        }
        public override void ChangeLeader(string newLeader, string newTerm)
        {
            Console.WriteLine("Error: In a kingdom, leader cannot be changed manually!");
        }

    }
}
