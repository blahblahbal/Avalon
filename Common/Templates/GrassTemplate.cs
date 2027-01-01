using MonoMod.Cil;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Common.Templates;

public abstract class GrassTemplate : ModTile
{
	/// <summary>
	/// Override this and make it a reference to your array.<br></br>
	/// Make sure your array contains the soil and grass pairs for the biome this grass is part of, not the one it's infecting. Eg. Crimson Savanna Grass uses TileSets.CrimsonGrassSoilTypes instead of TileSets.SavannaGrassSoilTypes.
	/// </summary>
	public virtual int[] SoilToGrassTypes => [];
	/// <summary>
	/// Controls whether it spreads to the tiles assigned in <see cref="SoilToGrassTypes"/>.<br></br>
	/// Handled automatically by alternatives library for registered grasses, so set to false for those. (todo: say here how alt library actually does it)
	/// </summary>
	/// <remarks>
	/// Defaults to <b>true</b>
	/// </remarks>
	public virtual bool SpreadsToSoil => true;
	/// <summary>
	/// The tile id of the short plants that grow on top of this grass tile.
	/// </summary>
	/// <remarks>
	/// Defaults to <b>-1</b>
	/// </remarks>
	public virtual int ShortPlants => -1;
	/// <summary>
	/// Used solely for spreading flowers with the flower boots. Do not assign anything unless the biome <i>should</i> allow flower growth (evil biomes do not).<br></br>
	/// Is automatically multiplied by 18 for calculations.
	/// </summary>
	public virtual int[] ShortPlantsFlowerFrames => [];
	public override void SetStaticDefaults()
	{
		Main.tileBrick[Type] = true;
		Main.tileSolid[Type] = true;
		Main.tileBlockLight[Type] = true;

		//TileID.Sets.Conversion.Grass[Type] = true; // Indicates that this tile converts with other grass tiles. Also affects tile frameing and merging.
		TileID.Sets.CanBeDugByShovel[Type] = true; // Allows the shovel item to mine this tile.
		TileID.Sets.ResetsHalfBrickPlacementAttempt[Type] = false; // Prevents the existing tile from losing its half-brick status when this grass is placed over it.
		TileID.Sets.DoesntPlaceWithTileReplacement[Type] = true;
		TileID.Sets.ChecksForMerge[Type] = true;
		//TileID.Sets.GrassNotKilledWhenSurrounded[Type] = true; // Would allow the tile to stay even when surrounded by solid tiles. Only used for evil biome's jungle grass in vanilla, jungle grass might have its logic separate, requires testing.
	}

	public override void OverridePlacementTile(int i, int j, Item item, ref int tileToCreate, ref int previewPlaceStyle, ref int? forcedRandom, ref bool? overrideCanPlace)
	{
		// When this tile is about to be placed, this method allows us to change which tile is actually placed depending on the existing "dirt" tile at the target location. This is how grass tiles can support multiple "dirt" tiles. This method can be removed for grass tiles that do not have alternate "dirt" tiles.
		Tile tile = Main.tile[i, j];
		if (tile.HasTile)
		{
			if (SoilToGrassTypes[tile.TileType] != -1)
			{
				tileToCreate = SoilToGrassTypes[tile.TileType];
			}
		}
		return;
	}

	// We use RandomUpdate to spread this grass and also grow plants on top.
	public override void RandomUpdate(int i, int j)
	{
		Tile tile = Main.tile[i, j];
		int grassType = tile.TileType;
		if (ShortPlants != -1 && tile.BlockType == BlockType.Solid)
		{
			Tile above = Main.tile[i, j - 1];
			if (!above.HasTile)
			{
				// todo: custom logic for other liquids
				bool liquid = above.LiquidAmount > 0 && above.CheckingLiquid;
				bool waterGrowth = !TileID.Sets.SlowlyDiesInWater[Type] && above.LiquidType == LiquidID.Water;
				bool lavaGrowth = !Main.tileLavaDeath[Type] && above.LiquidType == LiquidID.Lava;
				if (!liquid || waterGrowth || lavaGrowth)
				{
					if (ModContent.GetModTile(ShortPlants) is PlantsTemplate template)
					{
						int type = ShortPlants;
						if (template.ModifyGrow(i, j, ref type, above, tile, out short tileFrameX))
						{
							WorldGen.PlaceTile(i, j - 1, type, mute: true);
							if (above.HasTile)
							{
								above.CopyPaintAndCoating(tile); // Plants that grow on grass inherit the paint of the grass.

								// Manually assign a random placement style. Since this tile doesn't use a TileObjectData, we need to do this here.
								if (tileFrameX >= 0)
								{
									above.TileFrameX = tileFrameX;
								}
							}

							if (Main.netMode == NetmodeID.Server && above.HasTile)
							{
								NetMessage.SendTileSquare(-1, i, j - 1);
							}
						}
					}
				}
			}
		}

		// Attempt to spread grass to neighboring soil tiles.
		if (SpreadsToSoil)
		{
			TileColorCache tileColor = tile.BlockColorAndCoating();
			bool grassHasSpread = false;
			for (int i2 = i - 1; i2 <= i + 1; i2++)
			{
				for (int j2 = j - 1; j2 <= j + 1; j2++)
				{
					Tile neighbor = Main.tile[i2, j2];
					if (i == i2 && j == j2 || !neighbor.HasTile)
					{
						continue;
					}
					if (SoilToGrassTypes[neighbor.TileType] != -1)
					{
						WorldGen.SpreadGrass(i2, j2, neighbor.TileType, grassType, repeat: false, tileColor);
						if (neighbor.TileType == grassType)
						{
							WorldGen.SquareTileFrame(i2, j2);
							grassHasSpread = true;
						}
					}
				}
			}

			if (Main.netMode == NetmodeID.Server && grassHasSpread)
			{
				NetMessage.SendTileSquare(-1, i, j, 3);
			}
		}
	}

	// Support Flower Boots. Unlike in RandomUpdate, only the "flower" styles of ExamplePlants will be placed.
	public override void FlowerBootsPlaceFlowers(int i, int j)
	{
		if (ShortPlants == -1 || ShortPlantsFlowerFrames.Length == 0) return; // return if there is no short grass tile or no flower frames

		Tile above = Main.tile[i, j - 1];
		above.HasTile = true;
		above.TileType = (ushort)ShortPlants;
		above.TileFrameX = (short)(Main.rand.Next(ShortPlantsFlowerFrames) * 18);
		above.CopyPaintAndCoating(Main.tile[i, j]);
		if (Main.netMode == NetmodeID.MultiplayerClient)
		{
			NetMessage.SendTileSquare(-1, i, j - 1);
		}
	}
}

public class GrassTemplateHooks : ModHook
{
	public override void Load()
	{

		IL_Player.DamageTileWithShovel += IL_Player_DamageTileWithShovel; // Would need to not call orig at all if it were a detour to behave properly

		// Works as a simple detour
		On_WorldGen.WouldTileReplacementWork += On_WorldGen_WouldTileReplacementWork;

		// Not needed currently, may add later, not necessarily tied to grass tiles
		//IL_WorldGen.HasValidGroundForAbigailsFlowerBelowSpot += IL_WorldGen_HasValidGroundForAbigailsFlowerBelowSpot;
		//IL_WorldGen.HasValidGroundForGlowTulipBelowSpot += IL_WorldGen_HasValidGroundForGlowTulipBelowSpot;
	}

	private void IL_Player_DamageTileWithShovel(ILContext il)
	{
		ILCursor c = new(il);
		ILLabel IL_0060 = c.DefineLabel();

		c.GotoNext(MoveType.AfterLabel,
			x => x.MatchLdsfld(typeof(TileID.Sets.Conversion), nameof(TileID.Sets.Conversion.Grass))
		);
		c.EmitLdloc(0); // Tile tileSafely = Framing.GetTileSafely(x, y);
		c.EmitDelegate((Tile tileSafely) =>
		{
			if (ModContent.GetModTile(tileSafely.TileType) is GrassTemplate)
			{
				return true;
			}
			return false;
		});
		c.EmitBrtrue(IL_0060);
		c.GotoNext(MoveType.Before,
			x => x.MatchLdarg(0),
			x => x.MatchLdarg(3),
			x => x.MatchLdarg(4),
			x => x.MatchLdcI4(100),
			x => x.MatchCall<Player>("PickTile")
		);
		c.MarkLabel(IL_0060); // mark the label so that the branch instruction inserted above can actually locate the instruction to branch to
	}

	private bool On_WorldGen_WouldTileReplacementWork(On_WorldGen.orig_WouldTileReplacementWork orig, ushort attemptingToReplaceWith, int x, int y)
	{
		if (ModContent.GetModTile(attemptingToReplaceWith) is GrassTemplate)
		{
			return false; // Prevents seeds being able to replace any tile
		}
		return orig.Invoke(attemptingToReplaceWith, x, y);
	}

	//private void IL_WorldGen_HasValidGroundForAbigailsFlowerBelowSpot(MonoMod.Cil.ILContext il)
	//{
	//	throw new System.NotImplementedException();
	//}

	//private void IL_WorldGen_HasValidGroundForGlowTulipBelowSpot(MonoMod.Cil.ILContext il)
	//{
	//	throw new System.NotImplementedException();
	//}
}