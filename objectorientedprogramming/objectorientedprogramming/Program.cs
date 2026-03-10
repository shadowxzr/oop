using System;
using System.Collections.Generic;

namespace PlantHierarchy
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Plant> plants = new List<Plant>();

            plants.Add(new Flower("Роза", 0.8, "Красный", "Июнь-Август"));
            plants.Add(new Flower("Тюльпан", 0.4, "Желтый", "Апрель-Май"));
            plants.Add(new Tree("Дуб", 15.5, 1.2));
            plants.Add(new Tree("Береза", 12.0, 0.8));
            plants.Add(new Cactus("Кактус-Цереус", 2.5, 150));
            plants.Add(new Cactus("Опунция", 1.2, 200));

            Console.WriteLine("Информация\n");

            foreach (var plant in plants)
            {
                plant.DisplayInfo(); // Вызывается метод соответствующего класса
            }

            Console.WriteLine("\nРост\n");

            foreach (var plant in plants)
            {
                plant.Grow(); // Вызывается реализация конкретного класса
            }

            Console.WriteLine("\nПолив\n");

            foreach (var plant in plants)
            {
                // Проверяем, реализует ли растение интерфейс IWaterable
                if (plant is IWaterable waterablePlant)
                {
                    Console.WriteLine($"Полив: {plant.Name}");

                    // Разное количество воды для разных типов
                    if (plant is Tree)
                        waterablePlant.Water(10);
                    else if (plant is Cactus)
                        waterablePlant.Water(10);
                    else
                        waterablePlant.Water(5);

                    Console.WriteLine();
                }
            }
        }
    }
}