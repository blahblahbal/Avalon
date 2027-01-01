- [x] Make all plants use the same template

- [x] They currently grow on slabs/slopes and then immediately break, not sure if I broke smth but this needs to be eliminated

- [ ] Do tall plants need to convert to other tall plants? Or any other unique behaviour? Make sure they don't get turned into mushrooms? (Or rather, that the mushroom frame never gets created)

- [x] Implement MushroomFrameX in the template instead of as consts for each plant tile
	- [x] Should savanna's jungle spore alt count? Yes it should, jungle spores convert to and from evil mushrooms

- [ ] Savanna Plants growing into tall plants (should savanna even have tall plants?)

- [ ] Example mod does not properly convert the crimson's mushroom frame, make PR

- [x] Terraria.WorldGen.KillTile_GetItemDrops()
	Jungle grass seeds line 59261

- [x] GetItemDrops()
	Only purity grass and tall grass drop blowpipe seeds

- [ ] DropCritterChance()
	This is inadequate for making tiles drop critters, as it does not allow customisation of the critter's npc id

- [x] Terraria.WorldGen.PlaceTile()
	There's some bullshit in here with placing plants idk make sure our plants have parity

- [x] Terraria.WorldGen.IsFitToPlaceFlowerIn()
	Not needed for plant growth, and Flower Seeds only work for purity grasses