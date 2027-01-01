using Avalon.Data.Sets;
using Avalon.Hooks;
using Avalon.Tiles;
using Avalon.Tiles.Contagion;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent.Metadata;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Avalon.Common.Templates;

public abstract class HerbTemplate : ModTile
{
	private const int FrameWidth = 18; // A constant for readability and to kick out those magic numbers
	public enum PlantStage : byte
	{
		Planted,
		Mature,
		Blooming
	}
	public virtual int[] ValidAnchorTiles => [];
	public virtual int[] AlternateAnchorTiles => [];
	public virtual int HerbDrop => 0;
	public virtual int SeedDrop => 0;
	public virtual FlipSprite FlipSpriteStyle => FlipSprite.Flipped;
	public enum FlipSprite : byte
	{
		/// <summary>
		/// Gets flipped with <see cref="SpriteEffects.FlipHorizontally"/> every second tile.
		/// </summary>
		Flipped,
		/// <summary>
		/// Sets TileFrameY to 22 for every second tile.
		/// </summary>
		Custom,
		None
	}

	public override void SetStaticDefaults()
	{
		Main.tileFrameImportant[Type] = true;
		Main.tileObsidianKill[Type] = true;
		Main.tileCut[Type] = true;
		Main.tileNoFail[Type] = true;
		//Main.tileAlch[Type] = true; // should still have issues, so do not assign

		TileID.Sets.TileCutIgnore.Regrowth[Type] = true; // not in example mod
		TileID.Sets.ReplaceTileBreakUp[Type] = true;
		TileID.Sets.IgnoredInHouseScore[Type] = true;
		TileID.Sets.IgnoredByGrowingSaplings[Type] = true;
		TileMaterials.SetForTileId(Type, TileMaterials._materialsByName["Plant"]); // Make this tile interact with golf balls in the same way other plants do

		TileObjectData.newTile.CopyFrom(TileObjectData.StyleAlch);
		TileObjectData.newTile.AnchorValidTiles = ValidAnchorTiles;
		TileObjectData.addTile(Type);

		DustType = -1;
		HitSound = SoundID.Grass;
	}

	public override void PostSetupTileMerge()
	{
		// We populate AnchorAlternateTiles here because PostSetupTileMerge is run after all mod's tiles SetStaticDefaults overrides have been called.
		TileObjectData._data[Type].AnchorAlternateTiles = [.. TileSets.PlanterBoxes.GetTrueIndexes(), TileID.ClayPot, TileID.PlanterBox];
	}

	public override bool CanPlace(int i, int j)
	{
		Tile tile = Framing.GetTileSafely(i, j); // Safe way of getting a tile instance

		if (tile.HasTile)
		{
			int tileType = tile.TileType;
			if (tileType == Type)
			{
				PlantStage stage = GetStage(i, j); // The current stage of the herb

				// Can only place on the same herb again if it's blooming
				return stage == PlantStage.Blooming;
			}
			else
			{
				// Support for vanilla herbs/grasses:
				if (Main.tileCut[tileType] || TileID.Sets.BreakableWhenPlacing[tileType] || tileType == TileID.WaterDrip || tileType == TileID.LavaDrip || tileType == TileID.HoneyDrip || tileType == TileID.SandDrip) // avalon droplets are already part of the breakable when placing set
				{
					bool foliageGrass = tileType == TileID.Plants || tileType == TileID.Plants2;
					bool moddedFoliage = tileType >= TileID.Count && (Main.tileCut[tileType] || TileID.Sets.BreakableWhenPlacing[tileType]);
					bool harvestableVanillaHerb = Main.tileAlch[tileType] && WorldGen.IsHarvestableHerbWithSeed(tileType, tile.TileFrameX / 18);

					if (foliageGrass || moddedFoliage || harvestableVanillaHerb)
					{
						WorldGen.KillTile(i, j);
						if (!tile.HasTile && Main.netMode == NetmodeID.MultiplayerClient)
						{
							NetMessage.SendData(MessageID.TileManipulation, number: 0, number2: i, number3: j);
						}

						return true;
					}
				}

				return false;
			}
		}

		return true;
	}

	public override void SetSpriteEffects(int i, int j, ref SpriteEffects spriteEffects)
	{
		Tile tile = Framing.GetTileSafely(i, j); //Safe way of getting a tile instance
		if (i % 2 == 1) // it bothers me that this is 1 instead of 0 like example mod, but realistically it doesn't matter and changing it now would screw up existing holybird tiles
		{
			if (FlipSpriteStyle == FlipSprite.Flipped)
			{
				spriteEffects = SpriteEffects.FlipHorizontally;
			}
			else if (FlipSpriteStyle == FlipSprite.Custom)
			{
				tile.TileFrameY = 22;
			}
			else if (FlipSpriteStyle == FlipSprite.None) // redundant, but whatever
			{
				spriteEffects = SpriteEffects.None;
			}
		}
	}

	public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
	{
		height = 20; // example mod is missing this
		offsetY = -2; // This is -1 for tiles using StyleAlch, but vanilla sets to -2 for herbs, which causes a slight visual offset between the placement preview and the placed tile. 
	}

	public override bool CanDrop(int i, int j)
	{
		PlantStage stage = GetStage(i, j);

		if (stage == PlantStage.Planted)
		{
			// Do not drop anything when just planted
			return false;
		}
		return true;
	}

	public override IEnumerable<Item> GetItemDrops(int i, int j)
	{
		PlantStage stage = GetStage(i, j);

		Player playerForTile = WorldGen.GetPlayerForTile(i, j); // It really shouldn't be guessing which player broke the tile, but it matches vanilla behaviour so whatever

		int herbItemStack = 1;
		int seedItemStack = 0;

		if (playerForTile.active && (playerForTile.HeldItem.type == ItemID.StaffofRegrowth || playerForTile.HeldItem.type == ItemID.AcornAxe))
		{
			// Increased yields with Staff of Regrowth, even when not fully grown
			herbItemStack = Main.rand.Next(1, 3);
			seedItemStack = Main.rand.Next(1, 6);
		}
		else if (stage == PlantStage.Blooming)
		{
			// Default yields, only when fully grown
			seedItemStack = Main.rand.Next(1, 4);
		}

		yield return new Item(HerbDrop, herbItemStack);

		if (seedItemStack > 0)
		{
			yield return new Item(SeedDrop, seedItemStack);
		}
	}

	public override bool IsTileSpelunkable(int i, int j)
	{
		PlantStage stage = GetStage(i, j);

		// Only glow if the herb is grown
		return stage == PlantStage.Blooming;
	}

	// Example mod code, but we implement custom logic for each herb in their own files
	//public override void RandomUpdate(int i, int j)
	//{
	//	Tile tile = Framing.GetTileSafely(i, j);
	//	PlantStage stage = GetStage(i, j);

	//	// Only grow to the next stage if there is a next stage. We don't want our tile turning pink!
	//	if (stage != PlantStage.Blooming)
	//	{
	//		// Increase the x frame to change the stage
	//		tile.TileFrameX += FrameWidth;

	//		// If in multiplayer, sync the frame change
	//		if (Main.netMode != NetmodeID.SinglePlayer)
	//		{
	//			NetMessage.SendTileSquare(-1, i, j, 1);
	//		}
	//	}
	//}

	public static PlantStage GetStage(int i, int j)
	{
		Tile tile = Framing.GetTileSafely(i, j); //Always use Framing.GetTileSafely instead of Main.tile as it prevents any errors caused from other mods
		return (PlantStage)(tile.TileFrameX / FrameWidth);
	}

	//public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
	//{
	//	bool intoRenderTargets = true;
	//	bool flag = intoRenderTargets || Main.LightingEveryFrame;

	//	if (Main.tile[i, j].TileFrameX > 16 && flag)
	//	{
	//		Main.instance.TilesRenderer.AddSpecialPoint(i, j, TileCounterType.WindyGrass);
	//		return false;
	//	}

	//	return true;
	//}
}

//public class HerbTemplateGlobal : GlobalTile
//{
//	public override void PostSetupTileMerge()
//	{
//		static void SwitchHerbStyles(TileObjectData x)
//		{
//			if (x != null)
//			{
//				switch (x.Style)
//				{
//					case 2: // Blinkroot
//						x.AnchorValidTiles = [.. x.AnchorValidTiles, .. TileSets.Pindan.GetTrueIndexes()];
//						break;
//					case 6: // Shiverthorn
//						x.AnchorValidTiles = [.. x.AnchorValidTiles, ModContent.TileType<YellowIce>(), ModContent.TileType<GreenIce>()/*, ModContent.TileType<SavannaIce>()*/];
//						break;
//				}
//			}
//		}

//		TileObjectData._data[TileID.ImmatureHerbs].SubTiles.ForEach(x => SwitchHerbStyles(x));
//		TileObjectData._data[TileID.MatureHerbs].SubTiles.ForEach(x => SwitchHerbStyles(x));
//		TileObjectData._data[TileID.BloomingHerbs].SubTiles.ForEach(x => SwitchHerbStyles(x));
//	}
//}

public class HerbTemplateHook : ModHook
{
	public override void Load()
	{
		IL_WorldGen.PlantAlch += IL_AlchIDCheck;
		IL_WorldGen.PlaceAlch += IL_AlchIDCheck;
		IL_WorldGen.CheckAlch += IL_AlchIDCheck;
	}

	private void IL_AlchIDCheck(MonoMod.Cil.ILContext il)
	{
		Utilities.AddAlternativeIdChecks(il, TileID.Mud, id => TileSets.Pindan[id]); // Blinkroot
		Utilities.AddAlternativeIdChecks(il, TileID.AshGrass, id => TileSets.PlantsAndVines.Ectograss_ValidAnchors.Contains(id)); // Fireblossom
		Utilities.AddAlternativeIdChecks(il, TileID.IceBlock, id => id == ModContent.TileType<YellowIce>() || id == ModContent.TileType<GreenIce>() /* || id == ModContent.TileType<SavannaIce>()*/); // Shiverthorn, hardcoded for now idk
	}
}