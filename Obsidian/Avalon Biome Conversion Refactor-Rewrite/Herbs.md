Barfbush.cs | Bloodberry.cs | Holybird.cs | vanilla herbs

- [x] Does not work whatsoever with the staff of regrowth thanks to a dumb check with the alchemy tile id set that converts anything that isn't the vanilla herb tile id into blinkroot

- [ ] Potential placement issues

- [ ] Make the anchors use existing tileid sets

- [ ] Herb template sets Main.tileSpelunker to true, but example mod does not, I'm pretty sure this is correct behaviour but double check
	Only fully grown herbs are spelunkerable apparently, according to example mod code

- [ ] GetItemDrops()
	Example mod seems to always drop seeds, for some reason. this seems wrong?

- [ ] PreDraw()
	Is this needed?

- [ ] Terraria.Player.PlaceThings_Tiles_BlockPlacementForAssortedThings()
	- [ ] Line 34091 matches the CanPlace() logic in example mod somewhat, verify it all works correctly

- [ ] Terraria.WorldGen.PlaceAlch()
	- [ ] Make sure vanilla herbs can be placed on avalon planter boxes

- [ ] Grass growth on planter boxes

- [ ] Common.Templates.PlanterBoxTemplate.PlanterBoxHooks
	- [ ] Replace with il edits where appropriate

- [ ] TileID.Sets.TileCutIgnore.Regrowth
	Is this needed? Example mod does not have it

- [ ] Vanilla Herbs
	- [x] Make sure blinkroot can grow and be placed on pindan
	- [ ] Make sure deathweed can grow on corrupt savanna grass
	- [ ] Make sure deathweed can't grow or be placed on crimson tiles
	- [ ] Figure out if fireblossom should grow on ectograss, blasted stone, and lazite (I say it shouldn't)
	- [ ] Make sure shiverthorn can grow and be placed on avalon ice tiles

- [ ] Herb Bag
	Terraria.Player.DropFromItem() is called by herb bag, make sure avalon uses this

- [ ] Deathweed seeds can't be placed on crimson tiles, check where we do this, improve if needed