using GildedRoseMarta.Models;

namespace GildedRoseMarta.Updaters.Contracts
{
    public abstract class BaseUpdater : IUpdater
    {
        public virtual void Update(Item item)
        {
            UpdateQuality(item);
            UpdateSellIn(item);
            HandleExpired(item);
        }

        protected virtual void UpdateQuality(Item item) { }
        protected virtual void UpdateSellIn(Item item) => item.SellIn--;
        protected virtual void HandleExpired(Item item) { }

        protected void IncreaseQuality(Item item, int amount = 1)
        {
            item.Quality = Math.Min(50, item.Quality + amount); 
        }

        protected void DecreaseQuality(Item item, int amount = 1)
        {
            item.Quality = Math.Max(0, item.Quality - amount);
        }
    }
}
