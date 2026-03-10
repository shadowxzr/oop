using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantHierarchy
{
    // Класс Tree (наследник Plant, реализует IWaterable)
    public class Tree : Plant, IWaterable
    {
        // Приватное поле
        private double _trunkDiameter;

        // Публичное свойство
        public double TrunkDiameter
        {
            get { return _trunkDiameter; }
            protected set // protected set - доступно классу и наследникам
            {
                if (value >= 0)
                    _trunkDiameter = value;
                else
                    throw new ArgumentException("Диаметр ствола не может быть отрицательным");
            }
        }

        // Конструктор
        public Tree(string name, double height, double trunkDiameter)
            : base(name, height)
        {
            TrunkDiameter = trunkDiameter;
        }

        // Реализация метода полива из интерфейса
        public void Water(double amount)
        {
            if (amount < 0)
                throw new ArgumentException("Количество воды не может быть отрицательным");

            double adjustedAmount = amount * 2.0;
            Console.WriteLine($"Дерево {Name} полит {adjustedAmount} литрами воды (требуется больше воды).");

            // Вызов защищенного метода из базового класса
            Photosynthesis();
        }

        // Переопределение виртуального метода DisplayInfo
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"  Тип: Дерево, Диаметр ствола: {TrunkDiameter} м");
        }

        // Реализация абстрактного метода Grow
        public override void Grow()
        {
            Height += 0.5; // Деревья растут медленнее
            TrunkDiameter += 0.02;
            Console.WriteLine($"{Name} растет! Новая высота: {Height:F2} м, новый диаметр ствола: {TrunkDiameter:F2} м");
        }
    }
}