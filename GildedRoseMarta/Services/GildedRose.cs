using GildedRoseMarta.Models;

namespace GildedRoseMarta.Services
{
    public class GildedRose
    {
        List<Item> Items;

        public GildedRose(List<Item> items)
        {
            Items = items;
        }
        
        public void UpdateQuality()
        {
            foreach (var item in Items)
            {
                var updater = ItemFactoryUpdater.UpdateItem(item);
                updater.Update(item);
            }
        }
    
    }
}
