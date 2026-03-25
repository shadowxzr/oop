using System;
using System.Collections.Generic;

namespace PlantHierarchy
{
	class Program
	{
		static void Main(string[] args)
		{
			// создаем сад для цветов
			Garden<Flower> flowerGarden = new Garden<Flower>();

			// создаем цветы
			Flower rose = new Flower("роза", 0.8, "красный", "июнь-фвгуст");
			Flower tulip = new Flower("тюльпан", 0.5, "жёлтый", "май");
			Flower orchid = new Flower("трхидея", 0.3, "белый", "круглогодично");

			// цветы в сад
			flowerGarden.AddPlant(rose);
			flowerGarden.AddPlant(tulip);
			flowerGarden.AddPlant(orchid);

			Console.WriteLine($"\n всего растений во всех садах: {Garden<Flower>.TotalPlants}");

			// поливаем всё
			flowerGarden.WaterAll(1.5);

			// цветы по высоте
			var smallFlowers = flowerGarden.FindByHeight(0.6);
			Console.WriteLine(" найденные цветы: ");
			foreach (var flower in smallFlowers)
			{
				Console.WriteLine($" {flower.Name} ({flower.Height}м)");
			}

			// все растения
			flowerGarden.DisplayAllPlants();

			Console.WriteLine("\n создаем сад для деревьев ");

			// сад для деревьев
			Garden<Tree> treeGarden = new Garden<Tree>();

			// создаем деревья
			Tree oak = new Tree(" дуб ", 15.0, 1.2);
			Tree birch = new Tree(" берёза ", 12.0, 0.8);

			// добавляем деревья
			treeGarden.AddPlant(oak);
			treeGarden.AddPlant(birch);

			Console.WriteLine($"\n всего растений во всех садах: {Garden<Tree>.TotalPlants}");

			// поливаем деревья
			treeGarden.WaterAll(10.0);

			// деревья по высоте
			var smallTrees = treeGarden.FindByHeight(13.0);
			Console.WriteLine(" найденные деревья: ");
			foreach (var tree in smallTrees)
			{
				Console.WriteLine($" {tree.Name} ({tree.Height}м)");
			}

			Console.WriteLine($" всего цветов: {Garden<Flower>.TotalPlants}");
			Console.WriteLine($" всего деревьев: {Garden<Tree>.TotalPlants}");

			// Обратите внимание: статическое поле разное для разных типов T!
			// Garden<Flower>.TotalPlants и Garden<Tree>.TotalPlants - это разные счетчики
		}
	}
}