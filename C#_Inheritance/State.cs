using System;
using System.Collections.Generic;
using System.Text;

namespace C__Inheritance
{
    internal abstract class State
    {
        protected string _leader;
        protected string _name;
        protected string _wayToPower;
        protected int _population;
        protected string _termInPower;

        public State() { }
        public State(string leader, string name, string wayToPower, int population, string termInPower)
        {
            _leader = leader;
            _name = name;
            _wayToPower = wayToPower;
            _population = population;
            _termInPower = termInPower;
        }

        public string Leader
        {
            get { return _leader; } 
            set { _leader = value; }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public string WayToPower
        {
            get { return _wayToPower; }
            set { _wayToPower = value; }
        }
        public int Population
        {
            get { return _population; }
            set { if (value >= 10) _population = value; }
        }
        public string TermInPower
        {
            get { return _termInPower; }
            set { _termInPower = value; }
        }
        
        public virtual void Show()
        {
            Console.WriteLine($"Leader: {_leader}");
            Console.WriteLine($"Name: {_name}");
            Console.WriteLine($"Way to power: {_wayToPower}");
            Console.WriteLine($"Population: {_population}");
            Console.WriteLine($"Term in power: {_termInPower}");

        }
        public bool IsBiggerThan(State other)
        {
            return this._population > other._population;
        }
        public virtual void ChangeLeader(string newLeader, string newTerm)
        {
            _leader = newLeader;
            _termInPower = newTerm;
        }
    }
}
