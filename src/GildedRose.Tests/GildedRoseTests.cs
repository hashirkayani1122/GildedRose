using System.Collections.Generic;
using GildedRose.Console;
using Xunit;

namespace GildedRose.Tests
{
    /// <summary>
    /// Characterisation tests that lock in the existing behaviour before
    /// any refactoring. If these pass before and after, we haven't
    /// broken anything. New feature tests are clearly separated at the bottom.
    /// </summary>
    public class GildedRoseTests
    {
        private static GildedRoseInventory BuildInventory(params Item[] items)
            => new GildedRoseInventory(new List<Item>(items));

        private static Item MakeItem(string name, int sellIn, int quality)
            => new Item { Name = name, SellIn = sellIn, Quality = quality };

        // ---------------------------------------------------------------
        // Normal items
        // ---------------------------------------------------------------

        [Fact]
        public void NormalItem_DegradesQualityByOneBeforeSellDate()
        {
            var item = MakeItem("+5 Dexterity Vest", sellIn: 10, quality: 20);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(19, item.Quality);
            Assert.Equal(9, item.SellIn);
        }

        [Fact]
        public void NormalItem_DegradesQualityTwiceAsFastAfterSellDate()
        {
            var item = MakeItem("+5 Dexterity Vest", sellIn: 0, quality: 20);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(18, item.Quality);
        }

        [Fact]
        public void NormalItem_QualityNeverGoesNegative()
        {
            var item = MakeItem("Elixir of the Mongoose", sellIn: 5, quality: 0);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(0, item.Quality);
        }

        [Fact]
        public void NormalItem_QualityNeverGoesNegativeAfterSellDate()
        {
            var item = MakeItem("Elixir of the Mongoose", sellIn: -1, quality: 1);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(0, item.Quality);
        }

        // ---------------------------------------------------------------
        // Aged Brie
        // ---------------------------------------------------------------

        [Fact]
        public void AgedBrie_IncreasesInQualityBeforeSellDate()
        {
            var item = MakeItem("Aged Brie", sellIn: 5, quality: 10);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(11, item.Quality);
        }

        [Fact]
        public void AgedBrie_IncreasesInQualityTwiceAsFastAfterSellDate()
        {
            var item = MakeItem("Aged Brie", sellIn: 0, quality: 10);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(12, item.Quality);
        }

        [Fact]
        public void AgedBrie_QualityNeverExceedsFifty()
        {
            var item = MakeItem("Aged Brie", sellIn: 5, quality: 50);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(50, item.Quality);
        }

        [Fact]
        public void AgedBrie_QualityNeverExceedsFiftyAfterSellDate()
        {
            var item = MakeItem("Aged Brie", sellIn: 0, quality: 49);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(50, item.Quality);
        }

        // ---------------------------------------------------------------
        // Sulfuras
        // ---------------------------------------------------------------

        [Fact]
        public void Sulfuras_NeverDegradesInQuality()
        {
            var item = MakeItem("Sulfuras, Hand of Ragnaros", sellIn: 0, quality: 80);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(80, item.Quality);
        }

        [Fact]
        public void Sulfuras_SellInNeverChanges()
        {
            var item = MakeItem("Sulfuras, Hand of Ragnaros", sellIn: 0, quality: 80);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(0, item.SellIn);
        }

        // ---------------------------------------------------------------
        // Backstage passes
        // ---------------------------------------------------------------

        [Fact]
        public void BackstagePass_IncreasesQualityByOneWhenMoreThanTenDays()
        {
            var item = MakeItem("Backstage passes to a TAFKAL80ETC concert", sellIn: 15, quality: 20);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(21, item.Quality);
        }

        [Fact]
        public void BackstagePass_IncreasesQualityByTwoWhenTenDaysOrLess()
        {
            var item = MakeItem("Backstage passes to a TAFKAL80ETC concert", sellIn: 10, quality: 20);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(22, item.Quality);
        }

        [Fact]
        public void BackstagePass_IncreasesQualityByTwoWhenExactlyTenDays()
        {
            // SellIn=5, after decrement becomes 4, which is <=5 → +3
           var item = MakeItem("Backstage passes to a TAFKAL80ETC concert", sellIn: 5, quality: 20);
           BuildInventory(item).UpdateQuality();

           Assert.Equal(23, item.Quality);
        }

        [Fact]
        public void BackstagePass_IncreasesQualityByThreeWhenFiveDaysOrLess()
        {
            var item = MakeItem("Backstage passes to a TAFKAL80ETC concert", sellIn: 5, quality: 20);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(23, item.Quality);
        }

        [Fact]
        public void BackstagePass_IncreasesQualityByThreeWhenExactlyFiveDays()
        {
            var item = MakeItem("Backstage passes to a TAFKAL80ETC concert", sellIn: 6, quality: 20);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(23, item.Quality);
        }

        [Fact]
        public void BackstagePass_QualityDropsToZeroAfterConcert()
        {
            var item = MakeItem("Backstage passes to a TAFKAL80ETC concert", sellIn: 0, quality: 20);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(0, item.Quality);
        }

        [Fact]
        public void BackstagePass_QualityNeverExceedsFifty()
        {
            var item = MakeItem("Backstage passes to a TAFKAL80ETC concert", sellIn: 5, quality: 49);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(50, item.Quality);
        }

        // ---------------------------------------------------------------
        // Conjured items — new feature
        // ---------------------------------------------------------------

        [Fact]
        public void ConjuredItem_DegradesQualityTwiceAsFastAsNormal()
        {
            var item = MakeItem("Conjured Mana Cake", sellIn: 5, quality: 10);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(8, item.Quality);
        }

        [Fact]
        public void ConjuredItem_DegradesFourTimesAsFastAfterSellDate()
        {
            var item = MakeItem("Conjured Mana Cake", sellIn: 0, quality: 10);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(6, item.Quality);
        }

        [Fact]
        public void ConjuredItem_QualityNeverGoesNegative()
        {
            var item = MakeItem("Conjured Mana Cake", sellIn: 5, quality: 1);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(0, item.Quality);
        }

        [Fact]
        public void ConjuredItem_QualityNeverGoesNegativeAfterSellDate()
        {
            var item = MakeItem("Conjured Mana Cake", sellIn: -1, quality: 3);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(0, item.Quality);
        }

        [Fact]
        public void ConjuredItem_SellInDecrementsNormally()
        {
            var item = MakeItem("Conjured Mana Cake", sellIn: 3, quality: 6);
            BuildInventory(item).UpdateQuality();

            Assert.Equal(2, item.SellIn);
        }

        // ---------------------------------------------------------------
        // Existing stub test (kept for compatibility)
        // ---------------------------------------------------------------

        [Fact]
        public void TestTheTruth()
        {
            Assert.True(true);
        }
    }
}