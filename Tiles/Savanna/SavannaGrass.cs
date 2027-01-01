using Avalon.Common;
using Avalon.Common.Templates;
using Avalon.Data.Sets;
using Microsoft.Xna.Framework;
using MonoMod.Cil;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Avalon.Tiles.Savanna;

public class SavannaGrass : GrassTemplate
{
	public override int[] SoilToGrassTypes => TileSets.Grass.Savanna_SoilToGrass;
	public override bool SpreadsToSoil => false; // this is just for testing purposes
	public override int ShortPlants => ModContent.TileType<SavannaPlants>();
	public override int[] ShortPlantsFlowerFrames => SavannaPlants.Flowers;
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		// Indicates that this tile is a grass tile that uses Loam as its "dirt" tile.
		TileID.Sets.NeedsGrassFraming[Type] = true;
		TileID.Sets.NeedsGrassFramingDirt[Type] = ModContent.TileType<Pindan>();
		TileID.Sets.Infectable[Type] = true;

		AddMapEntry(new Color(159, 121, 57));
	}
}
public class SavannaGrassHooks : ModHook
{
	public override void Load()
	{
		IL_WorldGen.NotTheBees += IL_WorldGen_NotTheBees;
		IL_WorldGen.TryKillingTreesAboveIfTheyWouldBecomeInvalid += IL_WorldGen_TryKillingTreesAboveIfTheyWouldBecomeInvalid; // Would require too much copy pasting for comfort to work as a detour
	}

	private void IL_WorldGen_NotTheBees(ILContext il)
	{
		ILCursor c = new(il);
		ILLabel IL_0774 = c.DefineLabel();

		c.GotoNext(MoveType.AfterLabel,
		x => x.MatchLdsfld(typeof(TileID.Sets.Conversion), nameof(TileID.Sets.Conversion.Grass))
		);
		c.EmitLdloc(1); // i
		c.EmitLdloc(2); // j
		c.EmitDelegate((int i, int j) =>
		{
			if (Main.tile[i, j].TileType == ModContent.TileType<SavannaGrass>()) // Add loam mushroom grass if that is ever added
			{
				return true;
			}
			return false;
		});
		c.EmitBrtrue(IL_0774);
		c.GotoNext(MoveType.Before,
			x => x.MatchLdloc(2),
			x => x.MatchLdsfld(typeof(GenVars), nameof(GenVars.lavaLine))
		);
		c.MarkLabel(IL_0774); // mark the label so that the branch instruction inserted above can actually locate the instruction to branch to
	}

	private void IL_WorldGen_TryKillingTreesAboveIfTheyWouldBecomeInvalid(ILContext il)
	{
		ILCursor c = new(il);
		ILLabel IL_0088 = c.DefineLabel();

		c.GotoNext(MoveType.AfterLabel,
		x => x.MatchLdsfld(typeof(TileID.Sets.Conversion), nameof(TileID.Sets.Conversion.Grass))
		);
		c.EmitLdarg(2); // newFloorType
		c.EmitDelegate((int newFloorType) =>
		{
			if (TileSets.Conversion.SavannaGrass[newFloorType])
			{
				return true;
			}
			return false;
		});
		c.EmitBrtrue(IL_0088);
		c.GotoNext(MoveType.After,
			x => x.MatchLdsfld(typeof(TileID.Sets.Conversion), nameof(TileID.Sets.Conversion.Snow)),
			x => x.MatchLdarg(2),
			x => x.MatchLdelemU1(),
			x => x.MatchBr(out _)
		);
		c.MarkLabel(IL_0088); // mark the label so that the branch instruction inserted above can actually locate the instruction to branch to
	}
}