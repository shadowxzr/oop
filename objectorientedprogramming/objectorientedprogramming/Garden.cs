using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantHierarchy;

public class Garden<T> where T : Plant, IWaterable

{
	public List<T> Plants = new List<T>();
	public static int TotalPlants = 0; // стат поле для подсчёта

	public Garden()
	{
		Console.WriteLine($" создан сад типа {typeof(T).Name}");
	}

	// адд растение
	public void AddPlant(T plant)
	{
		if (plant == null)
			throw new ArgumentNullException(nameof(plant));

		Plants.Add(plant);
		TotalPlants++; // Увеличиваем статический счетчик
		Console.WriteLine($" {plant.Name} добавлено в сад");
	}

	// полить всё
	public void WaterAll(double amount)
	{
		Console.WriteLine($"\n полив всех растений в саду ({amount}л) ");

		if (Plants.Count == 0)
		{
			Console.WriteLine(" в саду нет растений ");
			return;
		}

		foreach (var plant in Plants)
		{
			plant.Water(amount); // позднее связывание
		}
	}

	// поиск по высоте
	public List<T> FindByHeight(double max)
	{
		Console.WriteLine($"\n поиск растений высотой до {max}м ");

		List<T> result = new List<T>();

		foreach (T plant in Plants)
		{
			if (plant.Height <= max)
			{
				result.Add(plant);
			}
		}
		Console.WriteLine($" всего растений найдено: {result.Count}");
		return result;
	}

	// показать все растения
	public void DisplayAllPlants()
	{
		Console.WriteLine($"\n все растения в саду (всего: {Plants.Count}) ");

		if (Plants.Count == 0)
		{
			Console.WriteLine(" сад пуст ");
			return;
		}

		foreach (var plant in Plants)
		{
			plant.DisplayInfo();
			Console.WriteLine();
		}
	}
}