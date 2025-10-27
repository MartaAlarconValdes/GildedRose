namespace GildedRoseMarta.Models
{
    public class Item
    {
        public string Name { get; set; } = string.Empty;
        public int SellIn { get; set; }
        public int Quality { get; set; }
        public override string ToString() => $"| {Name,-50} | {SellIn,6} | {Quality,8} |";


    }
}
