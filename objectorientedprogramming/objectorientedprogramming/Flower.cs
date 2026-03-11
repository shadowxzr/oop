using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantHierarchy
{
    public class Flower : Plant, IWaterable
    {
        public string Color { get; set; }
        public string FloweringPeriod { get; set; }

        public Flower(string name, double height, string color, string floweringPeriod)
            : base(name, height)
        {
            Color = color;
            FloweringPeriod = floweringPeriod;
        }

        public void Water(double amount)
        {
            Console.WriteLine($"Цветок {Name} полит {amount} литрами воды.");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo(); 
            Console.WriteLine($"  Тип: Цветок, Цвет: {Color}, Период цветения: {FloweringPeriod}");
        }

        public override void Grow()
        {
            Height += 0.1; 
            Console.WriteLine($"{Name} цветет и растет! Новая высота: {Height:F2} м");
        }
    }
}