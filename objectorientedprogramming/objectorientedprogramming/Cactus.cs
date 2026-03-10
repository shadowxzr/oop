using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantHierarchy
{
    // Класс Cactus (наследник Plant, реализует IWaterable)
    public class Cactus : Plant, IWaterable
    {
        // Приватное поле
        private int _spikeCount;

        // Публичное свойство
        public int SpikeCount
        {
            get { return _spikeCount; }
            private set // private set - только внутри класса
            {
                if (value >= 0)
                    _spikeCount = value;
                else
                    throw new ArgumentException("Количество колючек не может быть отрицательным");
            }
        }

        // Конструктор
        public Cactus(string name, double height, int spikeCount)
            : base(name, height)
        {
            SpikeCount = spikeCount;
        }

        // Реализация метода полива из интерфейса
        public void Water(double amount)
        {
            if (amount < 0)
                throw new ArgumentException("Количество воды не может быть отрицательным");

            double adjustedAmount = amount * 0.2;
            Console.WriteLine($"Кактус {Name} полит {adjustedAmount:F2} литрами воды (требуется очень мало).");

            // Вызов защищенного метода из базового класса
            Photosynthesis();
        }

        // Переопределение виртуального метода DisplayInfo
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"  Тип: Кактус, Количество колючек: {SpikeCount}");
        }

        // Реализация абстрактного метода Grow
        public override void Grow()
        {
            Height += 0.05; // Кактусы растут очень медленно
            Console.WriteLine($"{Name} медленно растет! Новая высота: {Height:F2} м");
        }
    }
}