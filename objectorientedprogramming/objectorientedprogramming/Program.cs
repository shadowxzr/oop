using salfetka5;

class Program
{
    static void Main()
    {
        Flower rose = new Flower("Роза", "Rosa", "Красный", 80, "Июнь-Август");
        Flower tulip = new Flower("Тюльпан", "Tulipa", "Желтый", 45, "Май");

        rose.ShowInfo();
        tulip.ShowInfo();

        rose.Water(100);
        tulip.Water(30);

        string rec;
        rose.Fertilize("Минеральное", 25, out rec);

        double cut = 10;
        tulip.CutFlower(ref cut);

        double deficit;
        if (rose.CheckWaterNeed(out deficit))
            Console.WriteLine($"\nРозе нужен полив! Дефицит: {deficit:F1}%");
    }
}