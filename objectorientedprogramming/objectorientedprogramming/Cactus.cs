using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantHierarchy
{
    public class Cactus : Plant, IWaterable
    {
        public int SpikeCount { get; set; }

        public Cactus(string name, double height, int spikeCount)
            : base(name, height)
        {
            SpikeCount = spikeCount;
        }

        public void Water(double amount)
        {
            double adjustedAmount = amount * 0.2;
            Console.WriteLine($"Кактус {Name} полит {adjustedAmount:F2} литрами воды (требуется очень мало).");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"  Тип: Кактус, Количество колючек: {SpikeCount}");
        }

        public override void Grow()
        {
            Height += 0.05; 
            Console.WriteLine($"{Name} медленно растет! Новая высота: {Height:F2} м");
        }
    }
}