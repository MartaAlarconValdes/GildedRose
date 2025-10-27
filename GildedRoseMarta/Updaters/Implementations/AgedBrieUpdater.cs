using GildedRoseMarta.Models;
using GildedRoseMarta.Updaters.Contracts;

namespace GildedRoseMarta.Updaters.Implementations
{
    public class AgedBrieUpdater : BaseUpdater
    {
        protected override void UpdateQuality(Item item)
        {
            IncreaseQuality(item);
        }
        protected override void HandleExpired(Item item)
        {
            if (item.SellIn < 0)
            {
                IncreaseQuality(item);
            }
        }
    }
}
