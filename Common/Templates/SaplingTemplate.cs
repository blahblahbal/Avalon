using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Metadata;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Avalon.Common.Templates;

public abstract class SaplingTemplate : ModTile
{
	public virtual int[] Anchors => [];
	public virtual bool PalmTree => false;
	public virtual bool LavaDeath => true;
	public override void SetStaticDefaults()
	{
		Main.tileFrameImportant[Type] = true;
		Main.tileNoAttach[Type] = true;
		Main.tileLavaDeath[Type] = LavaDeath;

		SetTileObjectData();
		TileObjectData.addTile(Type);

		TileID.Sets.CommonSapling[Type] = true;
		TileID.Sets.TreeSapling[Type] = true;
		TileID.Sets.SwaysInWindBasic[Type] = true;
		TileMaterials.SetForTileId(Type, TileMaterials._materialsByName["Plant"]); // Make this tile interact with golf balls in the same way other plants do

		DustType = -1;
		AdjTiles = [TileID.Saplings];
	}

	public virtual void SetTileObjectData()
	{
		TileObjectData.newTile.Width = 1;
		TileObjectData.newTile.Height = 2;
		TileObjectData.newTile.Origin = new Point16(0, 1);
		TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
		TileObjectData.newTile.UsesCustomCanPlace = true;
		TileObjectData.newTile.CoordinateHeights = [16, 18];
		TileObjectData.newTile.CoordinateWidth = 16;
		TileObjectData.newTile.CoordinatePadding = 2;
		TileObjectData.newTile.AnchorValidTiles = Anchors;
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.DrawFlipHorizontal = true;
		TileObjectData.newTile.WaterPlacement = LiquidPlacement.NotAllowed;
		TileObjectData.newTile.LavaDeath = LavaDeath;
		TileObjectData.newTile.RandomStyleRange = 3;
		TileObjectData.newTile.StyleMultiplier = 3;
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = fail ? 1 : 3;
	}

	public override void RandomUpdate(int i, int j)
	{
		if (WorldGen.genRand.NextBool(20))
		{
			bool growSuccess = PalmTree ? WorldGen.GrowPalmTree(i, j) : WorldGen.GrowTree(i, j);

			if (growSuccess && WorldGen.PlayerLOS(i, j))
			{
				WorldGen.TreeGrowFXCheck(i, j);
			}
		}
	}

	/// <summary>
	/// this is used for fertiliser, see if it can be made an il edit instead
	/// </summary>
	/// <param name="x"></param>
	/// <param name="y"></param>
	/// <returns></returns>
	public static bool AttemptToGrowContagionTreeFromSapling(int x, int y)
	{
		if (Main.netMode == NetmodeID.MultiplayerClient)
		{
			return false;
		}
		if (!WorldGen.InWorld(x, y, 2))
		{
			return false;
		}
		Tile tile = Main.tile[x, y];
		if (tile == null || !tile.HasTile)
		{
			return false;
		}
		bool flag = WorldGen.PlayerLOS(x, y);
		if (WorldGen.GrowTree(x, y) && flag)
		{
			WorldGen.TreeGrowFXCheck(x, y);
		}
		return flag;
	}

	public override void SetSpriteEffects(int i, int j, ref SpriteEffects effects)
	{
		if (i % 2 == 1)
		{
			effects = SpriteEffects.FlipHorizontally;
		}
	}
}

public abstract class GemSaplingTemplate : SaplingTemplate
{
	public sealed override int[] Anchors => base.Anchors;
	public sealed override bool PalmTree => base.PalmTree;
	public sealed override bool LavaDeath => base.LavaDeath;
	public virtual WorldGen.GrowTreeSettings GemTreeSettings => new();
	public virtual int LeavesGoreID => -1;

	public sealed override void SetTileObjectData()
	{
		TileObjectData.newTile.CopyFrom(TileObjectData.GetTileData(TileID.GemSaplings, 0)); // So that we don't need to recreate the anchors array from the vanilla gem sapling tile
	}

	public override bool CanDrop(int i, int j)
	{
		return false;
	}

	public override void RandomUpdate(int i, int j)
	{
		if (j > Main.rockLayer)
		{
			Tile tile = Main.tile[i, j];
			if (tile.HasUnactuatedTile)
			{
				if (WorldGen.genRand.NextBool(5))
				{
					AttemptToGrowGemTreeFromSapling(i, j, underground: true);
				}
			}
		}
	}

	public bool AttemptToGrowGemTreeFromSapling(int x, int y, bool underground)
	{
		if (Main.netMode == NetmodeID.MultiplayerClient)
		{
			return false;
		}
		if (!WorldGen.InWorld(x, y, 2))
		{
			return false;
		}
		Tile tile = Main.tile[x, y];
		if (tile == null || !tile.HasTile)
		{
			return false;
		}
		if (!underground)
		{
			return false;
		}
		bool flag = AvalonModTree.GrowModdedTreeWithSettings(x, y, GemTreeSettings);
		if (flag && WorldGen.PlayerLOS(x, y))
		{
			GrowGemTreeFXCheck(x, y);
		}
		return flag;
	}

	public void GrowGemTreeFXCheck(int x, int y)
	{
		int treeHeight = 1;
		for (int num = -1; num > -100; num--)
		{
			Tile tile = Main.tile[x, y + num];
			if (!tile.HasTile || !TileID.Sets.GetsCheckedForLeaves[tile.TileType])
			{
				break;
			}
			treeHeight++;
		}
		for (int i = 1; i < 5; i++)
		{
			Tile tile2 = Main.tile[x, y + i];
			if (tile2.HasTile && TileID.Sets.GetsCheckedForLeaves[tile2.TileType])
			{
				treeHeight++;
				continue;
			}
			break;
		}
		if (treeHeight > 0)
		{
			if (Main.netMode == NetmodeID.Server)
			{
				NetMessage.SendData(MessageID.SpecialFX, -1, -1, null, 1, x, y, treeHeight, LeavesGoreID);
			}
			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				WorldGen.TreeGrowFX(x, y, treeHeight, LeavesGoreID);
			}
		}
	}
}