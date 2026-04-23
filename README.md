# Gilded Rose Refactoring Kata

What I changed and why
The problem with the original code
The original UpdateQuality method was a single block of deeply nested if/else statements — around 50 lines with no clear separation between item types. It worked, but adding the Conjured item rule meant touching that same block and making it even harder to follow. There was also no test coverage beyond a placeholder assertion.
My approach
Step 1 — Write characterisation tests first
Before touching anything, I wrote tests to nail down the exact existing behaviour. This gave me confidence that any refactoring wouldn't quietly break something. The tests cover all item types, boundary conditions (SellIn = 0, Quality = 0, Quality = 50), and the double-degradation rule after sell-by date.
Step 2 — Extract GildedRoseInventory
I pulled the update logic out of Program into its own GildedRoseInventory class. This makes it testable without needing a console app to run. The Item class and Items property are untouched (as per the spec).
Step 3 — Replace the nested if-chain with named private methods
Each item type now has a single clearly-named method:
UpdateNormal()
UpdateAgedBrie()
UpdateBackstagePass()
UpdateConjured()
A top-level UpdateItem() method dispatches to the right one. This is easy to follow and easy to extend — adding a new item type means adding one new method and one new condition at the top.
Step 4 — Add the Conjured feature
With the structure in place, adding Conjured was straightforward: degrade by 2 before sell-by date, 4 after. I used Name.StartsWith("Conjured") so it handles any future Conjured items, not just "Conjured Mana Cake".
Step 5 — Add a Clamp helper
Rather than repeating the quality boundary checks in every method, I added a small Clamp(value, min, max) helper. This keeps each update method focused on the logic that matters.

What I deliberately didn't do
The kata sometimes invites a full strategy pattern with interfaces and a class per item type. I considered it, but for a codebase this small it felt like over-engineering. The goal was readable, maintainable code — not architecture astronautics. If this inventory grew to 20 item types, that would be the right time to revisit.

Running the project
bashdotnet build
dotnet test
All tests should pass. The test project covers:

Normal item degradation (before and after sell-by)
Quality floor (never negative) and ceiling (never above 50)
Aged Brie increasing in quality
Sulfuras never changing
Backstage pass tiered increases and post-concert drop
Conjured item double-degradation (the new feature)


Original README
Hi and welcome to team Gilded Rose. As you know, we are a small inn with a prime location in a prominent city ran by a friendly innkeeper named Allison. We also buy and sell only the finest goods. Unfortunately, our goods are constantly degrading in quality as they approach their sell by date. We have a system in place that updates our inventory for us. It was developed by a no-nonsense type named Leeroy, who has moved on to new adventures. Your task is to add the new feature to our system so that we can begin selling a new category of items. First an introduction to our system:

All items have a SellIn value which denotes the number of days we have to sell the item
All items have a Quality value which denotes how valuable the item is
At the end of each day our system lowers both values for every item

Pretty simple, right? Well this is where it gets interesting:

Once the sell by date has passed, Quality degrades twice as fast
The Quality of an item is never negative
"Aged Brie" actually increases in Quality the older it gets
The Quality of an item is never more than 50
"Sulfuras", being a legendary item, never has to be sold or decreases in Quality
"Backstage passes", like aged brie, increases in Quality as its SellIn value approaches; Quality increases by 2 when there are 10 days or less and by 3 when there are 5 days or less but Quality drops to 0 after the concert
"Conjured" items degrade in Quality twice as fast as normal items Implemented

License
MIT
