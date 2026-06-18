using System;
using System.Collections.Generic;
using System.Text;

namespace C__Inheritance
{
    internal class Republic : State
    {
        private string _republicType;

        public string RepublicType
        {
            get { return _republicType; }
            set { _republicType = value; }
        }

        public Republic() : base() { }

        public Republic(string leader, string name, string wayToPower, int population, string termInPower, string republicType)
            : base(leader, name, wayToPower, population, termInPower)
        {
            _republicType = republicType;
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine($"Republic type: {_republicType}");
        }
        public override void ChangeLeader(string newLeader, string newTerm)
        {
            _leader = newLeader;
            _termInPower = newTerm;
        }
    }
}
