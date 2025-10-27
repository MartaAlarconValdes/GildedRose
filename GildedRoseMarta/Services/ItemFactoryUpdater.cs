using GildedRoseMarta.Models;
using GildedRoseMarta.Updaters.Contracts;
using GildedRoseMarta.Updaters.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GildedRoseMarta.Services
{
    public class ItemFactoryUpdater
    {
        public static IUpdater UpdateItem(Item item) => item.Name switch
        {
            "Aged Brie" => new AgedBrieUpdater(),
            string name when name.StartsWith("Sulfuras") => new SulfurasUpdater(),
            string name when name.StartsWith("Backstage") => new BackstageUpdater(),
            string name when name.StartsWith("Conjured") => new ConjuredUpdater(),
            _ => new DefaultUpdater()
        };
    }
}
