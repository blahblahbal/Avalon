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
	public virtual int[] SoilTypes => [];
	/// <summary>
	/// Controls whether it spreads to the tiles assigned in <see cref="SoilTypes"/>.<br></br>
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
	public virtual int[] ShortGrassFlowerFrames => [];
	public override void SetStaticDefaults()
	{
		Main.tileBrick[Type] = true;
		Main.tileSolid[Type] = true;
		Main.tileBlockLight[Type] = true;

		TileID.Sets.Conversion.Grass[Type] = true; // Indicates that this tile converts with other grass tiles. Also affects tile frameing and merging.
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
			if (SoilTypes[tile.TileType] != -1)
			{
				tileToCreate = SoilTypes[tile.TileType];
			}
		}
		return;
	}

	// We use RandomUpdate to spread this grass and also grow plants on top.
	public override void RandomUpdate(int i, int j)
	{
		Tile tile = Main.tile[i, j];
		int grassType = tile.TileType;
		if (ShortPlants != -1)
		{
			Tile above = Main.tile[i, j - 1];
			if (!above.HasTile && WorldGen.genRand.NextBool(10))
			{
				WorldGen.PlaceTile(i, j - 1, ShortPlants, mute: true);
				if (above.HasTile)
				{
					above.CopyPaintAndCoating(tile); // Plants that grow on grass inherit the paint of the grass.

					// Manually assign a random placement style. Since this tile doesn't use a TileObjectData, we need to do this here.
					above.TileFrameX = (short)(WorldGen.genRand.Next(11) * 18);
				}

				if (Main.netMode == NetmodeID.Server && above.HasTile)
				{
					NetMessage.SendTileSquare(-1, i, j - 1);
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
					if (SoilTypes[neighbor.TileType] != -1)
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
		if (ShortPlants == -1 || ShortGrassFlowerFrames.Length == 0) return; // return if there is no short grass tile or no flower frames

		Tile above = Main.tile[i, j - 1];
		above.HasTile = true;
		above.TileType = (ushort)ShortPlants;
		above.TileFrameX = (short)(Main.rand.Next(ShortGrassFlowerFrames) * 18);
		above.CopyPaintAndCoating(Main.tile[i, j]);
		if (Main.netMode == NetmodeID.MultiplayerClient)
		{
			NetMessage.SendTileSquare(-1, i, j - 1);
		}
	}
}