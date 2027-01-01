using Avalon.Data.Sets;
using Avalon.Hooks;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Common.Templates;

// This is a plant that grows naturally on ExampleGrass. The natural spawning logic for this tile is in ExampleGrass.
public abstract class PlantsTemplate : ModTile
{
	/// <summary>
	/// Valid anchor tiles for these plants.
	/// </summary>
	public virtual int[] Anchors => [];
	/// <summary>
	/// Controls draw height and quantity of hay dropped.
	/// </summary>
	public virtual bool IsTallPlant => false;
	/// <summary>
	/// TODO: list vanilla plants that drop hay.
	/// </summary>
	public virtual bool DropsHay => true;
	///// <summary>
	///// <see cref="TileID.Plants"/> / <see cref="TileID.Plants2"/> / <see cref="TileID.AshPlants"/> / <see cref="TileID.JunglePlants"/> / <see cref="TileID.JunglePlants2"/><br></br>
	///// For some reason, the ash grass critters' chance is not exposed to the user shrug.
	///// </summary>
	//public virtual bool DropsCritters => false;
	/// <summary>
	/// Handles conversion of mushrooms.<br></br>
	/// Ideally you just put the mushroom at frameX 144 (18 * 8) on the sheet and set this to the same number.
	/// </summary>
	public virtual short MushroomFrameX => -1;

	/// <summary>
	/// Can be used for <see cref="ConversionTileFrameXAdjust(ref short)"/> and <see cref="ModifyGrow(int, int, ref int, Tile, Tile, out short)"/> (multiplied by 18) for simplified readability.<br></br>
	/// Defaults to 23.
	/// </summary>
	public virtual short Variants => 23;

	/// <summary>
	/// Override this to alter the plant's frames upon conversion to this plant type from another.<br></br>
	/// Mushroom framing is handled automatically if the value of <see cref="MushroomFrameX"/> is not -1, and should not be done in this method.
	/// </summary>
	/// <param name="tileFrameX"></param>
	public virtual void ConversionTileFrameXAdjust(ref short tileFrameX)
	{
		while (tileFrameX > (Variants - 1) * 18)
		{
			tileFrameX -= (short)((Variants - 1) * 18);
		}
	}

	/// <summary>
	/// Do growth logic here. Called inside <see cref="GrassTemplate.RandomUpdate(int, int)"/>.<br></br>
	/// Return true to allow growth. Returns false by default.
	/// </summary>
	/// <param name="tileFrameX"></param>
	/// <returns></returns>
	public virtual bool ModifyGrow(int i, int j, ref int type, Tile tile, Tile below, out short tileFrameX)
	{
		tileFrameX = 0;
		return false;
	}

	public override void SetStaticDefaults()
	{
		TileID.Sets.TileCutIgnore.Regrowth[Type] = true;
		TileID.Sets.ReplaceTileBreakUp[Type] = true;
		TileID.Sets.SlowlyDiesInWater[Type] = true;
		TileID.Sets.SwaysInWindBasic[Type] = true;
		TileID.Sets.IgnoredByGrowingSaplings[Type] = true;

		Main.tileFrameImportant[Type] = true;
		Main.tileCut[Type] = true;
		Main.tileNoFail[Type] = true;
		Main.tileLavaDeath[Type] = true;
		Main.tileLighted[Type] = true;

		HitSound = SoundID.Grass;
	}

	// This is hard to implement for a template, best to just let each plant tile handle drops itself
	//public override IEnumerable<Item> GetItemDrops(int i, int j)
	//{
	//	// Drop the seeds very rarely
	//	if (Main.rand.NextBool(100))
	//	{
	//		yield return new Item(ModContent.ItemType<ExampleGrassSeeds>());
	//	}

	//	/*
	//	// Drop a Seed (50% chance) if the Blowpipe or Blowgun (ItemID.Sets.DropSeedsIfInInventory) is in the player's inventory.
	//	if (WorldGen.KillTile_ShouldDropSeeds(i, j)) {
	//		yield return new Item(ItemID.Seed);
	//	}
	//	*/
	//}

	public override void SickleDropHay(int i, int j, ref int hayStack)
	{
		if (DropsHay)
		{
			hayStack = IsTallPlant ? Main.rand.Next(2, 5) : Main.rand.Next(1, 3); // This plant drops 1-2 hay when cut with a sickle, like other 1 tile tall plants.
		}
	}

	//public override void DropCritterChance(int i, int j, ref int wormChance, ref int grassHopperChance, ref int jungleGrubChance)
	//{
	//	if (!DropsCritters)
	//	{
	//		return;
	//	}
	//	// This critter drop chance logic matches normal grass.
	//	wormChance = 400;
	//	grassHopperChance = 100;

	//	// If the player is wearing Flower Boots, drop rates are decreased drastically for "flower" styles, likely to prevent players from farming critters with Flower Boots.
	//	int playerIndex = Player.FindClosest(new Vector2(i * 16, j * 16), 16, 16);
	//	if (Main.player[playerIndex].flowerBoots && Main.tile[i, j].TileFrameX >= 6 * 18)
	//	{
	//		wormChance *= 10000;
	//		grassHopperChance *= 10000;
	//	}
	//}

	// When the tile below ExamplePlant changes to another tile, we might need to adjust it by using TileFrame.
	// If the tile below is mined or changed to a non-grass tile, we kill this plant.
	// If the tile below changes to a grass tile, we will convert to the corresponding vanilla plant tile.
	// ExampleSolutionConversion.ConvertGrass handles the opposite conversion, converting vanilla plants to ExamplePlants.
	public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
	{
		Tile tile = Main.tile[i, j];
		Tile below = Main.tile[i, j + 1];

		// Verify that the tile below is a valid placement for this tile
		int belowTileType = -1;
		if (below.HasUnactuatedTile && !below.IsHalfBlock && below.Slope == SlopeType.Solid)
			belowTileType = below.TileType;

		if (Anchors.Contains(belowTileType))
			return true;

		// If the tile below is not valid, attempt to convert to another vanilla plant tile corresponding to the grass tile
		// TileFrameX adjustments are used to control the final style varieties for the converted plants since not all plants have matching variety counts.
		int plantTileType = -1;
		bool isMushroom = MushroomFrameX != -1 && tile.TileFrameX == MushroomFrameX;
		switch (belowTileType)
		{
			case TileID.CorruptGrass:
			case TileID.CorruptJungleGrass:
				plantTileType = TileID.CorruptPlants;
				if (tile.TileFrameX >= 162)
					tile.TileFrameX = 126;
				break;
			case TileID.Grass:
			case TileID.GolfGrass:
				plantTileType = TileID.Plants;
				if (tile.TileFrameX >= 162)
					tile.TileFrameX = 126;
				break;
			case TileID.HallowedGrass:
			case TileID.GolfGrassHallowed:
				plantTileType = TileID.HallowedPlants;
				break;
			case TileID.CrimsonGrass:
			case TileID.CrimsonJungleGrass:
				plantTileType = TileID.CrimsonPlants;
				break;
			case TileID.JungleGrass:
				plantTileType = TileID.JunglePlants;
				while (tile.TileFrameX > 126)
				{
					tile.TileFrameX -= 126;
				}
				break;
			case TileID.MushroomGrass:
				plantTileType = TileID.MushroomPlants;
				while (tile.TileFrameX > 72)
				{
					tile.TileFrameX -= 72;
				}
				break;
		}

		if (plantTileType != -1)
		{
			tile.TileType = (ushort)plantTileType;
			if (isMushroom)
			{
				tile.TileFrameX = 144;
				if (plantTileType == TileID.CrimsonPlants)
				{
					tile.TileFrameX = 270;
				}
			}
		}
		else
		{
			if (ModContent.GetModTile(belowTileType) is GrassTemplate template)
			{
				tile.TileType = (ushort)template.ShortPlants;
				if (isMushroom)
				{
					if (ModContent.GetModTile(template.ShortPlants) is PlantsTemplate template2)
					{
						tile.TileFrameX = template2.MushroomFrameX;
					}
					else
					{
						tile.TileFrameX = 144;
						if (plantTileType == TileID.CrimsonPlants)
						{
							tile.TileFrameX = 270;
						}
					}
				}
			}
			else
			{
				// todo: this fucking sucks and will just kill the plants if there's another mod's grass below it. idk if there's a good way to fix this without alt lib or tmod updating.
				// The tile is killed if a suitable conversion is not found
				WorldGen.KillTile(i, j);
			}
		}

		return true;
	}

	public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
	{
		// This tile is taller than normal to draw into the grass
		if (IsTallPlant)
		{
			offsetY = -12;
			height = 32;
		}
		else
		{
			height = 20;
		}
	}

	public override void SetSpriteEffects(int i, int j, ref SpriteEffects spriteEffects)
	{
		if (i % 2 == 0)
		{
			spriteEffects = SpriteEffects.FlipHorizontally;
		}
	}
}
public class PlantsTemplateGlobalTile : GlobalTile
{
	public static int[] PlantsList = [
		TileID.Plants,
		TileID.CorruptPlants,
		TileID.CrimsonPlants,
		TileID.HallowedPlants,
		TileID.Plants2,
		TileID.HallowedPlants2,
		TileID.JunglePlants,
		TileID.JunglePlants2,
		TileID.MushroomPlants
	];
	public override bool TileFrame(int i, int j, int type, ref bool resetFrame, ref bool noBreak)
	{
		bool isPlant = false;
		GrassTemplate? template = null;
		if (PlantsList.Contains(type)/* || ModContent.GetModTile(type) is PlantsTemplate pt*/)
		{
			if (ModContent.GetModTile(Main.tile[i, j + 1].TileType) is GrassTemplate t)
			{
				isPlant = true;
				template = t;
			}
		}
		else if (ModContent.GetModTile(type) is GrassTemplate t)
		{
			if (PlantsList.Contains(Main.tile[i, j - 1].TileType))
			{
				template = t;
			}
			//else if (ModContent.GetModTile(Main.tile[i, j - 1].TileType) is PlantsTemplate pt2)
			//{
			//	template = t;
			//}
		}

		if (template != null && template.ShortPlants != -1)
		{
			int plantTileType = -1;
			Tile plantTile = Main.tile[i, isPlant ? j : j - 1];
			if (plantTile.HasTile)
			{
				plantTileType = plantTile.TileType;
			}

			if (template.ShortPlants < TileID.Count)
			{
				return base.TileFrame(i, j, type, ref resetFrame, ref noBreak);
			}

			// Adjust framing accounting for mushrooms
			bool isMushroom = false;
			PlantsTemplate template2 = (PlantsTemplate)ModContent.GetModTile(template.ShortPlants);
			if (template2.MushroomFrameX != -1)
			{
				if ((plantTileType is TileID.Plants or TileID.CorruptPlants or TileID.HallowedPlants && plantTile.TileFrameX == 144) || (plantTileType is TileID.CrimsonPlants && plantTile.TileFrameX == 270))
				{
					isMushroom = true;
				}
			}

			// Adjust the TileFrameX to make sure it isn't outside the bounds of the sheet
			template2.ConversionTileFrameXAdjust(ref plantTile.TileFrameX);

			// Convert plants above grass into ExamplePlants
			// Note that ExamplePlants.TileFrame is necessary to convert ExamplePlants back into the appropriate vanilla plant type when the grass below is converted back to a vanilla grass type
			plantTile.TileType = (ushort)template.ShortPlants;

			// Mushroom conversion requires special logic
			// Do this AFTER correcting the framing
			if (isMushroom)
			{
				plantTile.TileFrameX = template2.MushroomFrameX;
			}
		}
		return base.TileFrame(i, j, type, ref resetFrame, ref noBreak);
	}
}
public class PlantsTemplateHooks : ModHook
{
	public override void Load()
	{
		IL_WorldGen.PlantCheck += IL_WorldGen_PlantCheck; // Fixes plant conversion to vanilla evil biomes for savanna grass
	}

	private void IL_WorldGen_PlantCheck(MonoMod.Cil.ILContext il)
	{
		Utilities.AddAlternativeIdChecks(il, TileID.CorruptJungleGrass, id => TileSets.PlantsAndVines.Corrupt_ValidAnchors.Contains(id));
		Utilities.AddAlternativeIdChecks(il, TileID.CrimsonJungleGrass, id => TileSets.PlantsAndVines.Crimson_ValidAnchors.Contains(id));
	}
}