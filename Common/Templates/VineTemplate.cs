using AltLibrary.Common.Hooks;
using Avalon.Data.Sets;
using Avalon.Hooks;
using Avalon.Tiles.Savanna;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Cil;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Common.Templates;

public class VineGrowthChanceSettings(int[] overgroundFromAnchor, int[] undergroundFromAnchor, int overgroundFromSelf, int undergroundFromSelf)
{
	public int[] OvergroundFromAnchor = overgroundFromAnchor;
	public int[] UndergroundFromAnchor = undergroundFromAnchor;
	public int OvergroundFromSelf = overgroundFromSelf;
	public int UndergroundFromSelf = undergroundFromSelf;
}

public class SetVanillaVineAnchors : ModSystem
{
	public override void SetStaticDefaults()
	{
		AltVines.VineTypeForAnchor[ModContent.TileType<CorruptSavannaGrass>()] = TileID.CorruptVines;
		AltVines.VineTypeForAnchor[ModContent.TileType<CrimsonSavannaGrass>()] = TileID.CrimsonVines;
	}
}

public abstract class VineTemplate : ModTile
{
	/// <summary>
	/// In vanilla only normal, flower, and jungle vines drop vine ropes.
	/// </summary>
	/// <remarks>
	/// Defaults to <b>false</b>
	/// </remarks>
	public virtual bool DropsVineRope => false;
	/// <summary>
	/// Valid anchor tiles for this vine.<br></br>
	/// Used for <see cref="AltVines.AddVine(int, int[])"/>
	/// </summary>
	public virtual int[] Anchors => [];
	/// <summary>
	/// Fill this out for each tile inside your <see cref="Anchors"/> array.<br></br>
	/// Set to 0 to disable growth.<br></br><br></br>
	/// 
	/// Vanilla values:<br></br>
	/// Overground from anchor:
	/// <code>
	/// <see cref="TileID.Grass"/> = 1 (Intended value is 60, erroneously set to 1)<br></br>
	/// <see cref="TileID.JungleGrass"/> = 30<br></br>
	/// <see cref="TileID.MushroomGrass"/> = 70<br></br>
	/// <see cref="TileID.HallowedGrass"/> = 60<br></br>
	/// <see cref="TileID.CorruptGrass"/>/<see cref="TileID.CorruptJungleGrass"/> = 60<br></br>
	/// <see cref="TileID.CrimsonGrass"/>/<see cref="TileID.CrimsonJungleGrass"/> = 60<br></br>
	/// <see cref="TileID.AshGrass"/> = 70
	/// </code>
	/// Underground from anchor:
	/// <code>
	/// <see cref="TileID.JungleGrass"/> = 5 AND 30 (It does it twice)<br></br>
	/// <see cref="TileID.MushroomGrass"/> = 70 AND 70 (It does it twice)<br></br>
	/// <see cref="TileID.CorruptJungleGrass"/> = 70 <br></br>
	/// <see cref="TileID.CrimsonJungleGrass"/> = 70 <br></br>
	/// <see cref="TileID.AshGrass"/> = 70 AND 70  (It does it twice)
	/// </code>
	/// Overground from self:
	/// <code>
	/// <see cref="TileID.Vines"/>/<see cref="TileID.VineFlowers"/> = 1 (Intended value is 20, erroneously set to 1)<br></br>
	/// <see cref="TileID.JungleVines"/> = 10<br></br>
	/// <see cref="TileID.MushroomVines"/> = 7<br></br>
	/// <see cref="TileID.HallowedVines"/> = 20<br></br>
	/// <see cref="TileID.CorruptVines"/> = 20<br></br>
	/// <see cref="TileID.CrimsonVines"/> = 20<br></br>
	/// <see cref="TileID.AshVines"/> = 7
	/// </code>
	/// Underground from self:
	/// <code>
	/// <see cref="TileID.JungleVines"/> = 5 AND 10 (It does it twice)<br></br>
	/// <see cref="TileID.MushroomVines"/> = 7 AND 7 (It does it twice)<br></br>
	/// <see cref="TileID.CorruptVines"/> = 7<br></br>
	/// <see cref="TileID.CrimsonVines"/> = 7<br></br>
	/// <see cref="TileID.AshVines"/> = 7 AND 7 (It does it twice)
	/// </code>
	/// </summary>
	public abstract VineGrowthChanceSettings GrowthChanceSettings { get; }
	public override void SetStaticDefaults()
	{
		Main.tileCut[Type] = true;
		Main.tileBlockLight[Type] = true;
		Main.tileLavaDeath[Type] = true;
		Main.tileNoFail[Type] = true;

		TileID.Sets.DrawFlipMode[Type] = 1; // Likely does nothing since this is done in SetSpriteEffects manually, but vanilla sets this to 1 for vines.
		TileID.Sets.TileCutIgnore.Regrowth[Type] = true;
		TileID.Sets.IsVine[Type] = true;
		TileID.Sets.ReplaceTileBreakDown[Type] = true;
		TileID.Sets.VineThreads[Type] = true;

		DustType = -1;
		HitSound = SoundID.Grass;

		AltVines.AddVine(Type, Anchors);
	}

	public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
	{
		// This method is used to make a vine tile draw in the wind. Note that i and j are reversed for this method, this is not a typo.
		Main.instance.TilesRenderer.CrawlToTopOfVineAndAddSpecialPoint(j, i);

		// We must return false here to prevent the normal tile drawing code from drawing the default static tile. Without this a duplicate tile will be drawn.
		return false;
	}

	public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
	{
		offsetY = -2;
	}

	public override void SetSpriteEffects(int i, int j, ref SpriteEffects spriteEffects)
	{
		if (i % 2 == 0)
		{
			spriteEffects = SpriteEffects.FlipHorizontally;
		}
	}

	public override IEnumerable<Item> GetItemDrops(int i, int j)
	{
		// Support for https://terraria.wiki.gg/wiki/Guide_to_Plant_Fiber_Cordage. Optional, only some vines do this.
		if (DropsVineRope && Main.rand.NextBool(2) && WorldGen.GetPlayerForTile(i, j).cordage)
		{
			yield return new Item(ItemID.VineRope);
		}
	}
}

// This class handles spawning and growing ExampleVine (RandomUpdate). Vines can either grow from the tip of an existing vine or spawn from the tile it grows from.
// Because this behavior needs to act on both ExampleVine and ExampleBlock tiles, we put this logic in a GlobalTile rather than in both ModTile classes.
// This class also handle transforming vines to ExampleVine if the anchor tile changes (TileFrame).
public class VineTemplateGlobalTile : GlobalTile
{
	// Random growth behavior:
	public override void RandomUpdate(int i, int j, int type)
	{
		Tile tile = Main.tile[i, j];
		if (!tile.HasUnactuatedTile)
		{
			return; // Don't grow on actuated tiles.
		}

		bool isVine = false;
		bool isAnchor = false;
		int vineTileID = -1;
		int[] anchors = [];
		VineGrowthChanceSettings growChanceClass = null;
		if (ModContent.GetModTile(tile.TileType) is VineTemplate template)
		{
			isVine = true;
			vineTileID = tile.TileType;
			anchors = template.Anchors;
			growChanceClass = template.GrowthChanceSettings;
		}
		else
		{
			int vineTypeForAnchor = AltVines.VineTypeForAnchor[tile.TileType];
			if (ModContent.GetModTile(vineTypeForAnchor) is VineTemplate template2)
			{
				isAnchor = true;
				vineTileID = vineTypeForAnchor;
				anchors = template2.Anchors;
				growChanceClass = template2.GrowthChanceSettings;
			}
			else if (TileSets.Conversion.SavannaGrass[tile.TileType])
			{
				if (vineTypeForAnchor == TileID.CorruptVines)
				{
					isAnchor = true;
					vineTileID = vineTypeForAnchor;
					anchors = TileSets.PlantsAndVines.Corrupt_ValidAnchors;
					growChanceClass = TileSets.PlantsAndVines.Corrupt_VineGrowthChanceSettings;
				}
				else if (vineTypeForAnchor == TileID.CorruptVines)
				{
					isAnchor = true;
					vineTileID = vineTypeForAnchor;
					anchors = TileSets.PlantsAndVines.Crimson_ValidAnchors;
					growChanceClass = TileSets.PlantsAndVines.Crimson_VineGrowthChanceSettings;
				}
			}
		}

		// Vine tiles usually grow on themselves (from the tip) or on any tile they spawn from (grass tiles usually). GrowMoreVines checks that the nearby area isn't already full of vines.
		if ((isVine || isAnchor) && WorldGen.GrowMoreVines(i, j))
		{
			int growChance = 0;
			if (isVine)
			{
				growChance = (j >= Main.worldSurface - 1) ? growChanceClass!.UndergroundFromSelf : growChanceClass!.OvergroundFromSelf;
			}
			else if (isAnchor)
			{
				growChance = (j >= Main.worldSurface - 1) ? growChanceClass!.UndergroundFromAnchor[tile.TileType] : growChanceClass!.OvergroundFromAnchor[tile.TileType];
			}

			if (growChance <= 0) // return if the chance to grow is zero
			{
				return;
			}

			int below = j + 1;
			Tile tileBelow = Main.tile[i, below];
			if (WorldGen.genRand.NextBool(growChance) && !tileBelow.HasTile && tileBelow.LiquidType != LiquidID.Lava) // Considered making ectovines able to grow into lava, but the vanilla hell vines don't despite also being immune so leaving this behaviour as is
			{
				// We check that the vine can grow longer and is not already broken.
				bool vineIsHangingOffValidTile = false;
				for (int above = j; above > j - 10; above--)
				{
					Tile tileAbove = Main.tile[i, above];
					if (tileAbove.BottomSlope)
					{
						return;
					}

					if (tileAbove.HasTile && anchors.Contains(tileAbove.TileType) && !tileAbove.BottomSlope)
					{
						vineIsHangingOffValidTile = true;
						break;
					}
				}

				if (vineIsHangingOffValidTile)
				{
					// If all the checks succeed, place the tile, copy paint from the tile we grew from, and sync the tile change.
					tileBelow.TileType = (ushort)vineTileID;
					tileBelow.HasTile = true;
					tileBelow.CopyPaintAndCoating(tile);
					WorldGen.SquareTileFrame(i, below);
					if (Main.netMode == NetmodeID.Server)
					{
						NetMessage.SendTileSquare(-1, i, below);
					}
				}
			}
		}
	}

	// Transforming vines to ExampleVine if necessary behavior
	//public override bool TileFrame(int i, int j, int type, ref bool resetFrame, ref bool noBreak)
	//{
	//	// This code handles transforming any vine to ExampleVine if the anchored tile happens to change to ExampleBlock. This can happen with spreading grass tiles or Clentaminator solutions. Without this code the vine would just break in those situations.
	//	if (!TileID.Sets.IsVine[type])
	//	{
	//		return true;
	//	}

	//	Tile tile = Main.tile[i, j];
	//	Tile tileAbove = Main.tile[i, j - 1];

	//	// We determine the tile type of the tile above this tile. If the tile doesn't exist, is actuated, or has a slopped bottom, the vine will be destroyed (-1).
	//	int aboveTileType = tileAbove.HasUnactuatedTile && !tileAbove.BottomSlope ? tileAbove.TileType : -1;

	//	// If this tile isn't the same as the one above, we need to verify that the above tile is valid.
	//	if (type != aboveTileType)
	//	{
	//		if (aboveTileType != -1) // since we use aboveTileType to access array indices, do this to avoid errors
	//		{
	//			bool aboveIsDifferentVine = false;
	//			bool aboveIsDifferentAnchor = false;
	//			int differentVineTileID = -1;
	//			if (ModContent.GetModTile(aboveTileType) is VineTemplate)
	//			{
	//				aboveIsDifferentVine = true;
	//				differentVineTileID = aboveTileType;
	//			}
	//			else
	//			{
	//				int vineTypeForAnchor = AltVines.VineTypeForAnchor[aboveTileType];
	//				if (ModContent.GetModTile(vineTypeForAnchor) is VineTemplate)
	//				{
	//					aboveIsDifferentAnchor = true;
	//					differentVineTileID = vineTypeForAnchor;
	//				}
	//			}

	//			// If the above tile is a valid ExampleVine anchor, but this tile isn't ExampleVine, we change this tile into ExampleVine.
	//			if ((aboveIsDifferentAnchor || aboveIsDifferentVine) && type != differentVineTileID)
	//			{
	//				tile.TileType = (ushort)differentVineTileID;
	//				WorldGen.SquareTileFrame(i, j);
	//				return true;
	//			}
	//		}

	//		// Finally, we need to handle the case where there is not longer a valid placement for ExampleVine.
	//		// Due to the ordering of hooks with respect to vanilla code, it is not easy to do this in a mod-compatible manner directly. Vanilla vine code or vine code from other mods might convert the vine to a new tile type, but we can't know that here.
	//		// If the anchor tile is invalid, we kill the tile, otherwise we change the vine tile to TileID.Vines and let the vanilla code that will run after this handle the remaining logic.
	//		if (ModContent.GetModTile(type) is VineTemplate template && !template.Anchors.Contains(aboveTileType))
	//		{
	//			if (aboveTileType == -1)
	//			{
	//				//WorldGen.KillTile(i, j);
	//			}
	//			else
	//			{
	//				if (TileSets.Conversion.SavannaGrass[aboveTileType])
	//				{
	//					if (aboveTileType == ModContent.TileType<CorruptSavannaGrass>())
	//					{
	//						tile.TileType = TileID.CorruptVines;
	//					}
	//					else if (aboveTileType == ModContent.TileType<CrimsonSavannaGrass>())
	//					{
	//						tile.TileType = TileID.CrimsonVines;
	//					}
	//					else if (aboveTileType == ModContent.TileType<SavannaGrass>())
	//					{
	//						tile.TileType = (ushort)ModContent.TileType<SavannaVines>();
	//					}
	//				}
	//				else
	//				{
	//					//tile.TileType = TileID.Vines;
	//				}
	//			}
	//		}
	//	}

	//	return true;
	//}
}

/* With growing or spreading tiles, it can be time consuming to wait for tiles to grow naturally to test their behavior. Debug code like this can help with testing, just be sure to remove it when publishing your mod.
public class TestVinesSystem : ModSystem
{
	public override void PostUpdateWorld() {
		if (Main.keyState.IsKeyDown(Keys.D3) && !Main.oldKeyState.IsKeyDown(Keys.D3)) {
			// Spawn vines at the cursor location.
			new ActionVines(3, 8, ModContent.TileType<ExampleVine>()).Apply(new Point(Player.tileTargetX, Player.tileTargetY), Player.tileTargetX, Player.tileTargetY);

			WorldGen.RangeFrame(Player.tileTargetX - 1, Player.tileTargetY - 1, Player.tileTargetX + 1, Player.tileTargetY + 10);
		}
	}
}
*/

public class VineTemplateHook : ModHook
{
	public override void Load()
	{
		IL_WorldGen.TileFrame += IL_WorldGen_TileFrame;
	}

	private void IL_WorldGen_TileFrame(ILContext il)
	{
		Utilities.AddAlternativeIdChecks(il, TileID.CorruptJungleGrass, id => TileSets.PlantsAndVines.Corrupt_ValidAnchors.Contains(id));
		Utilities.AddAlternativeIdChecks(il, TileID.CrimsonJungleGrass, id => TileSets.PlantsAndVines.Crimson_ValidAnchors.Contains(id));
	}
}