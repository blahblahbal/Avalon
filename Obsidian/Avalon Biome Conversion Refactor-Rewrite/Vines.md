ContagionVines.cs | etc

- [ ] For some reason the savanna vines drop dirt blocks when broken during jungle conversion, may not be an issue but maaaaaaybe concerning

- [x] Not sure if these use the new vines examples in example mod

- [x] Make sure these use alt lib

- [ ] il edit for GrowMoreVines to handle cases where we might want to change the max amount of vines in proximity before they stop growing (this is ONLY different for the hanging mushrooms, so not strictly necessary)

- [x] VineGrowthChanceSettings/GrowChanceSettings
	Not sure if the arrays in this work as I want... though they seem to. Ask somebody else to give me a sanity check on this
	- [ ] Asked for sanity check, they work better now. Need to make sure the ID sets get resized during ReinitializeDuringResizeArrays

- [ ] Terraria.WorldGen
	- [ ] UpdateWorld_UndergroundTile()
		For some vines underground it seems to erroneously have duplicate code for growing them, inspect whether some of it runs or not
	- [ ] KillTile_DropBait()
		Jungle vines drop bait in here

- [x] Common.Templates.VineTemplate.cs
	- [x] This has an Anchors array which could possibly be changed to use TileSets later on, and possibly even share the same TileSets with plants, because they would require the same anchors
	- [x] TileFrame()
		Make sure this code is needed and not repeated what alt lib already does

- [x] Tiles.Contagion.ContagionVines.cs
	- [x] CanGrowFromTile()
		Used in an il edit inside Hooks.ContagionConversionHook.cs for some purpose
		May need to make this a generic part of the template?
		Determine what it does first, for now being kept inside ContagionVines.cs and excluded from the template
		Also if it IS necessary, make sure it uses an id set instead of manually checking the ids, since it just manually checks a bunch of grass types (not even all of them) and add xml docs

- [x] Tiles.Savanna.SavannaVines.cs
	- [x] RandomUpdate()
	- [x] KillTile()
	- [x] TileFrame()
		These methods have some extra checks that other vines don't have idk, removing for now, add to the template if needed

- [ ] Avalon.Tiles.Hellcastle.Ectovines.cs
	- [ ] Has an extra PreDraw() override which is fully commented out, I believe it makes them draw fullbright and with a sine wave offset?
	- [ ] Predraw()
		Has some weird frameX/Y checks, I think it's just incorrect so probably not important
	- [x] RandomUpdate()
	- [x] KillTile()
	- [x] TileFrame()
		Same as savanna vines

- [x] AltLibrary.Common.Hooks.AltVines
	- [x] AddVine()
		Does some stuff with TileFrame() and adds it to TileID.Sets.IsVine

- [ ] WorldGeneration.Helpers.VinesHelper
	This class is gone, but it had "TODO: ChlorophyteDefense, hardUpdateWorld spread, RandomUpdate spread from wall" inside it (the class itself handled RandomUpdate code)