using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantHierarchy
{
    // Абстрактный базовый класс Plant
    public abstract class Plant
    {
        // Приватные поля для инкапсуляции
        private string _name;
        private double _height;

        // Публичные свойства с аксессорами
        public string Name
        {
            get { return _name; }
            protected set // protected set - доступен только классу и наследникам
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название не может быть пустым");
                _name = value;
            }
        }

        public double Height
        {
            get { return _height; }
            protected set // protected set для инкапсуляции
            {
                if (value >= 0)
                    _height = value;
                else
                    throw new ArgumentException("Высота не может быть отрицательной");
            }
        }

        // Конструктор
        public Plant(string name, double height)
        {
            Name = name;
            Height = height;
        }

        // Виртуальный метод - может быть переопределен в наследниках
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Растение: {Name}, Высота: {Height} м");
        }

        // Абстрактный метод - обязательно должен быть реализован в наследниках
        public abstract void Grow();

        // Защищенный метод - доступен только классу и наследникам
        protected void Photosynthesis()
        {
            Console.WriteLine($"{Name} фотосинтезирует...");
        }
    }
}