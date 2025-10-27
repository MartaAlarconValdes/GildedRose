using GildedRoseMarta.Models;
using GildedRoseMarta.Updaters.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GildedRoseMarta.Updaters.Implementations
{
    public class ConjuredUpdater : BaseUpdater
    {
        protected override void UpdateQuality(Item item)
        {
            DecreaseQuality(item, 2);
        }
        protected override void HandleExpired(Item item)
        {
            if (item.SellIn < 0)
            {
                DecreaseQuality(item, 2);
            }
        }
    }
}
