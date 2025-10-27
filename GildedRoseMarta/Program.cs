using GildedRoseMarta.Models;
using GildedRoseMarta.Services;

namespace GildedRoseKata;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("WELCOME TO GILDED ROSE!");
        Console.WriteLine();

        List<Item> items = CreateStock();
        var app = new GildedRose(items);

        for (int days = 0; days < 10; days++)
        {
            Console.WriteLine($"-------- DAY {days} --------");
            Console.WriteLine("| Name                                               | SellIn | Quality  |");
            Console.WriteLine("|----------------------------------------------------|--------|----------|");
            foreach (var item in items)
            {
                Console.WriteLine(item.ToString());
            }
            Console.WriteLine();
            app.UpdateQuality();
        }
    }
    private static List<Item> CreateStock()
    {
        List<Item> items = new List<Item>
        {
            new Item {Name = "+5 Dexterity Vest", SellIn = 10, Quality = 20},
            new Item {Name = "Aged Brie", SellIn = 2, Quality = 0},
            new Item {Name = "Elixir of the Mongoose", SellIn = 5, Quality = 7},
            new Item {Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80},
            new Item {Name = "Sulfuras, Hand of Ragnaros", SellIn = -1, Quality = 80},
            new Item
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 15,
                Quality = 20
            },
            new Item
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 10,
                Quality = 49
            },
            new Item
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 5,
                Quality = 40
            },
            new Item {Name = "Conjured Mana Cake", SellIn = 3, Quality = 6}
        };
        return items;
    }
}