using System;
using System.Collections.Generic;
using System.Text;

namespace C__Inheritance
{
    internal class Monarchy : State
    {
        private string _dynasty;

        public string Dynasty
        {
            get { return _dynasty; }
            set { _dynasty = value; }
        }

        public Monarchy() : base() { }

        public Monarchy(string leader, string name, string wayToPower, int population, string termInPower, string dynasty)
            : base(leader, name, wayToPower, population, termInPower)
        {
            _dynasty = dynasty;
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine($"Dynasty: {_dynasty}");
        }
        public override void ChangeLeader(string newLeader, string newTerm)
        {
            Console.WriteLine("Error: In a monarchy, leader cannot be changed manually!");
        }
    }
}
