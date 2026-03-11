using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantHierarchy
{
    public abstract class Plant
    {
        public string Name { get; set; }
        public double Height { get; set; }

        public Plant(string name, double height)
        {
            Name = name;
            Height = height;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Растение: {Name}, Высота: {Height} м");
        }

        public abstract void Grow();
    }
}