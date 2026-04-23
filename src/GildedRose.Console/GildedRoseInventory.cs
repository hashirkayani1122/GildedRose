using System.Collections.Generic;

namespace GildedRose.Console
{
    /// <summary>
    /// Updates the quality of all items every day.
    /// Each item type follows its own rules based on its name.
    /// This was moved out of Program so it can be tested easily.
    /// </summary>
    public class GildedRoseInventory
    {
        private readonly IList<Item> _items;

        public GildedRoseInventory(IList<Item> items)
        {
            _items = items;
        }

        public void UpdateQuality()
        {
            foreach (var item in _items)
            {
                UpdateItem(item);
            }
        }

        private static void UpdateItem(Item item)
        {
            if (item.Name == "Sulfuras, Hand of Ragnaros")
                return;

            if (item.Name == "Aged Brie")
            {
                UpdateAgedBrie(item);
                return;
            }

            if (item.Name == "Backstage passes to a TAFKAL80ETC concert")
            {
                UpdateBackstagePass(item);
                return;
            }

            if (item.Name.StartsWith("Conjured"))
            {
                UpdateConjured(item);
                return;
            }

            UpdateNormal(item);
        }

        private static void UpdateNormal(Item item)
        {
            item.SellIn--;

            var degradeBy = item.SellIn < 0 ? 2 : 1;
            item.Quality = Clamp(item.Quality - degradeBy, 0, 50);
        }

        private static void UpdateConjured(Item item)
        {
            item.SellIn--;

            // Conjured items degrade at double the normal rate,
            // so 4x after sell-by date.
            var degradeBy = item.SellIn < 0 ? 4 : 2;
            item.Quality = Clamp(item.Quality - degradeBy, 0, 50);
        }

        private static void UpdateAgedBrie(Item item)
        {
            item.SellIn--;

            var increaseBy = item.SellIn < 0 ? 2 : 1;
            item.Quality = Clamp(item.Quality + increaseBy, 0, 50);
        }

        private static void UpdateBackstagePass(Item item)
        {
            item.SellIn--;

            if (item.SellIn < 0)
            {
                item.Quality = 0;
                return;
            }

            int increaseBy;
            if (item.SellIn <= 5)
             increaseBy = 3;
           else if (item.SellIn <= 10)
             increaseBy = 2;
           else
             increaseBy = 1;

            item.Quality = Clamp(item.Quality + increaseBy, 0, 50);
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}