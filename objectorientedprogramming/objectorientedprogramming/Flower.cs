using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace salfetka5
{
    public class Flower
    {
        private string _name;
        private string _species;
        private string _color;
        private double _height;
        private string _floweringPeriod;
        private double _soilMoisture;
        private bool _isBlooming;

        public string Name
        {
            get { return _name; }
            set { _name = string.IsNullOrWhiteSpace(value) ? "Неизвестно" : value; }
        }

        public string Species
        {
            get { return _species; }
            set { _species = value ?? "Неизвестно"; }
        }

        public string Color
        {
            get { return _color; }
            set { _color = value ?? "Неизвестно"; }
        }

        public double Height
        {
            get { return _height; }
            set { _height = value < 0 ? 0 : value; }
        }

        public string FloweringPeriod
        {
            get { return _floweringPeriod; }
            set { _floweringPeriod = value ?? "Неизвестно"; }
        }

        public double SoilMoisture
        {
            get { return _soilMoisture; }
            private set { _soilMoisture = Math.Max(0, Math.Min(100, value)); }
        }

        public bool IsBlooming => _isBlooming;

        public Flower()
        {
            Name = "Неизвестный цветок";
            Species = "Неизвестный вид";
            Color = "Неизвестно";
            Height = 10;
            FloweringPeriod = "Неизвестно";
            SoilMoisture = 50;
        }

        public Flower(string name, string species, string color, double height, string period)
        {
            Name = name;
            Species = species;
            Color = color;
            Height = height;
            FloweringPeriod = period;
        }

        public void Water(double amount)
        {
            Console.WriteLine($"\nПолив {Name}: +{amount} мл");
            SoilMoisture += amount / 10;
            Console.WriteLine($"Влажность: {SoilMoisture:F1}%");
        }

        public void Fertilize(string type, double amount, out string recommendation)
        {
            Console.WriteLine($"\nУдобрение {Name}: {type} {amount}г");
            recommendation = amount switch
            {
                > 50 => "Слишком много!",
                < 10 => "Мало",
                _ => "Нормально"
            };
            Console.WriteLine($"Рекомендация: {recommendation}");
        }

        public void CutFlower(ref double cutLength)
        {
            Console.WriteLine($"\nСрезка {Name}: {cutLength}см");
            if (cutLength > Height) cutLength = Height;
            Height -= cutLength;
            _isBlooming = false;
            Console.WriteLine($"Новая высота: {Height}см");
        }

        public bool CheckWaterNeed(out double deficit)
        {
            deficit = 0;
            if (_soilMoisture >= 50) return false;
            deficit = 60 - _soilMoisture;
            return true;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"\n{Name}");
            Console.WriteLine($"Вид: {Species}, Цвет: {Color}");
            Console.WriteLine($"Высота: {Height}см, Влажность: {SoilMoisture:F1}%");
            Console.WriteLine($"Цветение: {FloweringPeriod}");
        }
    }
}
