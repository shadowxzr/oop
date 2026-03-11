using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantHierarchy
{
    // Класс Flower (наследник Plant, реализует IWaterable)
    public class Flower : Plant, IWaterable
    {
        // Приватные поля
        private string _color;
        private string _floweringPeriod;

        // Публичные свойства
        public string Color
        {
            get { return _color; }
            private set // private set - устанавливается только в конструкторе или внутри класса
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Цвет не может быть пустым");
                _color = value;
            }
        }

        public string FloweringPeriod
        {
            get { return _floweringPeriod; }
            private set { _floweringPeriod = value; }
        }

        // Конструктор
        public Flower(string name, double height, string color, string floweringPeriod)
            : base(name, height)
        {
            Color = color;
            FloweringPeriod = floweringPeriod;
        }

        // Реализация метода полива из интерфейса
        public void Water(double amount)
        {
            if (amount < 0)
                throw new ArgumentException("Количество воды не может быть отрицательным");

            Console.WriteLine($"Цветок {Name} полит {amount} литрами воды.");

            // Вызов защищенного метода из базового класса
            Photosynthesis();
        }

        // Переопределение виртуального метода DisplayInfo
        public override void DisplayInfo()
        {
            base.DisplayInfo(); // Вызов метода базового класса
            Console.WriteLine($"  Тип: Цветок, Цвет: {Color}, Период цветения: {FloweringPeriod}");
        }

        // Реализация абстрактного метода Grow
        public override void Grow()
        {
            Height += 0.1; // Цветы растут быстро
            Console.WriteLine($"{Name} цветет и растет! Новая высота: {Height:F2} м");
        }
    }
}