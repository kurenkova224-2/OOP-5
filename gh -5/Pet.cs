using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gh__5
{
    internal class Pet
    {
        private string name;
        private int energy;

        public string Name
        { get { return name; } 
          set { name = value; }
        }
        public int Energy
        { 
            get { return energy; } 
            set
            {
                if (value > 0 && value <= 100)
                    energy = value;
                else
                    Console.WriteLine("Error");
            }
        }
        public Pet(string name, int energy)
        {
            Name = name;
            Energy = energy >= 0 ? energy : 0;
        }
        public void Play()
        {
            energy = energy - 20;
            Console.WriteLine($"{name} играет, энергия: {energy}");
        }
        public void Rest()
        {
            energy = energy + 30;
            Console.WriteLine($"{name} отдыхает, энергия: {energy}");
        }
    }
}
