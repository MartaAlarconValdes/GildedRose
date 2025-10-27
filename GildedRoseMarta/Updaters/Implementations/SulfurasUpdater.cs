using GildedRoseMarta.Models;
using GildedRoseMarta.Updaters.Contracts;

namespace GildedRoseMarta.Updaters.Implementations
{
    public class SulfurasUpdater : BaseUpdater
    {
        public override void Update(Item item)
        {
            // As it does not change, we do nothing here, not even updating SellIn, so we don't call base.Update(item)
        }
    }
}
