using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantHierarchy
{
    public class Tree : Plant, IWaterable
    {
        public double TrunkDiameter { get; set; }

        public Tree(string name, double height, double trunkDiameter)
            : base(name, height)
        {
            TrunkDiameter = trunkDiameter;
        }

        public void Water(double amount)
        {
            double adjustedAmount = amount * 2.0;
            Console.WriteLine($"Дерево {Name} полит {adjustedAmount} литрами воды (требуется больше воды).");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"  Тип: Дерево, Диаметр ствола: {TrunkDiameter} м");
        }

        public override void Grow()
        {
            Height += 0.5; 
            TrunkDiameter += 0.02;
            Console.WriteLine($"{Name} растет! Новая высота: {Height:F2} м, новый диаметр ствола: {TrunkDiameter:F2} м");
        }
    }
}