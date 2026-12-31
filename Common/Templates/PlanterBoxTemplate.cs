using Avalon.Data.Sets;
using Avalon.Hooks;
using Microsoft.Xna.Framework;
using MonoMod.Cil;
using Terraria;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Common.Templates;

public abstract class PlanterBoxTemplate : ModTile
{
	public virtual int DropItem => 0;
	public override void SetStaticDefaults()
	{
		Main.tileFrameImportant[Type] = true;
		Main.tileTable[Type] = true;
		Main.tileSolid[Type] = true;
		Main.tileSolidTop[Type] = true;

		TileID.Sets.IgnoresNearbyHalfbricksWhenDrawn[Type] = true;
		TileID.Sets.DisableSmartCursor[Type] = true;
		TileSets.SuitableForPlantingHerbs[Type] = true;

		AdjTiles = [TileID.PlanterBox];
		DustType = DustID.Dirt;

		AddMapEntry(new Color(191, 142, 111));
	}
	public override void PostSetDefaults()
	{
		Main.tileNoSunLight[Type] = false; // Set tileNoSunLight to false because it is set to true for all tiles in tileSolid during SetupContent, not sure if correct though
	}
	public override bool Slope(int i, int j)
	{
		return false;
	}
	public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
	{
		Tile tile = Main.tile[i, j];
		int tileLeftType = Main.tile[i - 1, j].TileType;
		int tileRightType = Main.tile[i + 1, j].TileType;

		if (tileLeftType == tile.TileType && tileRightType == tile.TileType)
		{
			tile.TileFrameX = 18;
		}
		else if (tileLeftType == tile.TileType && tileRightType != tile.TileType)
		{
			tile.TileFrameX = 36;
		}
		else if (tileLeftType != tile.TileType && tileRightType == tile.TileType)
		{
			tile.TileFrameX = 0;
		}
		else
		{
			tile.TileFrameX = 54;
		}
		return false;
	}
}

public class PlanterBoxHooks : ModHook
{
	public override void Load()
	{
		On_Collision.IsWorldPointSolid += On_Collision_IsWorldPointSolid;
		On_WorldGen.CanCutTile += On_WorldGen_CanCutTile;

		IL_SmartCursorHelper.Step_PlanterBox += IL_PlanterBoxIDCheck;
		IL_SmartCursorHelper.Step_AlchemySeeds += IL_PlanterBoxIDCheck;
		IL_Player.PlaceThing_Tiles_BlockPlacementForAssortedThings_bool_int += IL_PlanterBoxIDCheck;
		IL_WorldGen.PlaceAlch += IL_PlanterBoxIDCheck;
		IL_WorldGen.CheckAlch += IL_PlanterBoxIDCheck;
		IL_WorldGen.PlaceTile += IL_PlanterBoxIDCheck; // verify this works (should just allow plants to grow on top of planter boxes, not do anything else)
		IL_WorldGen.IsFitToPlaceFlowerIn += IL_PlanterBoxIDCheck; // Allows Flower Seeds to be placed on top of our planter boxes
	}

	private bool On_Collision_IsWorldPointSolid(On_Collision.orig_IsWorldPointSolid orig, Vector2 pos, bool treatPlatformsAsNonSolid)
	{
		if (treatPlatformsAsNonSolid && TileSets.PlanterBoxes[Framing.GetTileSafely(pos.ToTileCoordinates()).TileType])
		{
			return false;
		}
		return orig.Invoke(pos, treatPlatformsAsNonSolid);
	}

	private bool On_WorldGen_CanCutTile(On_WorldGen.orig_CanCutTile orig, int x, int y, TileCuttingContext context)
	{
		if (TileSets.PlanterBoxes[Framing.GetTileSafely(x, y + 1).TileType])
		{
			return false;
		}
		return orig.Invoke(x, y, context);
	}

	private void IL_PlanterBoxIDCheck(ILContext il)
	{
		Utilities.AddAlternativeIdChecks(il, TileID.PlanterBox, id => TileSets.PlanterBoxes[id]);
	}
}