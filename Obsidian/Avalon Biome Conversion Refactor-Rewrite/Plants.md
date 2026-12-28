- [x] Make all plants use the same template

- [ ] They currently grow on slabs/slopes and then immediately break, not sure if I broke smth but this needs to be eliminated

- [ ] Do tall plants need to convert to other tall plants? Or any other unique behaviour? Make sure they don't get turned into mushrooms? (Or rather, that the mushroom frame never gets created)

- [x] Implement MushroomFrameX in the template instead of as consts for each plant tile

- [ ] Example mod does not properly convert the crimson's mushroom frame, make PR

- [ ] Terraria.WorldGen.KillTile_GetItemDrops()
	Jungle grass seeds line 59261

- [ ] GetItemDrops()
	Only purity grass and tall grass drop blowpipe seeds

- [ ] DropCritterChance()
	This is inadequate for making tiles drop critters, as it does not allow customisation of the critter's npc id