using GildedRoseMarta.Models;
using GildedRoseMarta.Updaters.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GildedRoseMarta.Updaters.Implementations
{
    public class BackstageUpdater : BaseUpdater
    {
        protected override void UpdateQuality(Item item)
        {
            if (item.SellIn > 10)
            {
                IncreaseQuality(item);
            }
            else if (item.SellIn > 5)
            {
                IncreaseQuality(item, 2);
            }
            else if (item.SellIn >= 0)
            {
                IncreaseQuality(item, 3);
            }
        }
        protected override void HandleExpired(Item item)
        {
            if (item.SellIn < 0)
            {
                item.Quality = 0;
            }
        }
    }
}
