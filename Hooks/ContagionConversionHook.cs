using Avalon.Common;
using Avalon.Tiles.Contagion;
using Terraria;
using Terraria.ModLoader;

namespace Avalon.Hooks;

internal class ContagionConversionHook : ModHook
{
	public override void Load()
	{
		//IL_WorldGen.PlantCheck += IL_WorldGen_PlantCheck;

		On_WorldGen.IsFitToPlaceFlowerIn += On_WorldGen_IsFitToPlaceFlowerIn;
	}

	//private static void IL_WorldGen_PlantCheck(ILContext il)
	//{
	//	var cursor = new ILCursor(il);
	//	const int belowTileTypeLocation = 0;
	//	const int tileTypeLocation = 1;
	//	const int xArg = 0;
	//	const int yArg = 1;

	//	// Extend check for whether or not a plant check is required
	//	ILLabel exitBranchLabel = null!;
	//	cursor.GotoNext(MoveType.Before, i => i.MatchLdcI4(662), i => i.MatchBneUn(out exitBranchLabel!));

	//	cursor.GotoNext(MoveType.Before, i => i.MatchLdcI4(637), i => i.MatchBneUn(out _));
	//	cursor.Emit(OpCodes.Ldloc, belowTileTypeLocation);
	//	cursor.EmitDelegate((int tileType, int belowTileType) => tileType != ModContent.TileType<ContagionPlants>() ||
	//															 belowTileType == ModContent.TileType<ContagionJungleGrass>() ||
	//															 belowTileType == ModContent.TileType<ContagionGrass>());
	//	// If false then break out of && chain
	//	cursor.Emit(OpCodes.Brfalse, exitBranchLabel);
	//	// If true then continue, push tile type back on stack
	//	cursor.Emit(OpCodes.Ldloc, tileTypeLocation);

	//	// Check isMushroom
	//	cursor.GotoNext(MoveType.Before, i => i.MatchStloc(2));
	//	cursor.Emit(OpCodes.Ldloc, tileTypeLocation);
	//	cursor.Emit(OpCodes.Ldarg, xArg);
	//	cursor.Emit(OpCodes.Ldarg, yArg);
	//	cursor.EmitDelegate((bool origValue, int tileType, int x, int y) =>
	//	{
	//		if (tileType == ModContent.TileType<ContagionPlants>() && Main.tile[x, y].TileFrameX == ContagionPlants.MushroomFrameX)
	//			return true;

	//		return origValue;
	//	});

	//	// Assign tile type if is contagion
	//	var continueDefaultCheckLabel = cursor.DefineLabel();
	//	cursor.GotoNext(MoveType.Before, i => i.MatchLdcI4(109), i => i.MatchBgt(out _));
	//	cursor.EmitDelegate((int belowTileType) => belowTileType == ModContent.TileType<ContagionGrass>() || belowTileType == ModContent.TileType<ContagionJungleGrass>());
	//	cursor.Emit(OpCodes.Brfalse, continueDefaultCheckLabel);
	//	cursor.EmitDelegate(ModContent.TileType<ContagionPlants>);
	//	cursor.Emit(OpCodes.Stloc, tileTypeLocation);
	//	cursor.MarkLabel(continueDefaultCheckLabel);
	//	cursor.Emit(OpCodes.Ldloc, 0);

	//	// Assign mushroom if is mushroom
	//	cursor.GotoNext(MoveType.After, i => i.MatchLdcI4(144), i => i.MatchStindI2());
	//	cursor.Emit(OpCodes.Ldloc, tileTypeLocation);
	//	cursor.Emit(OpCodes.Ldarg, xArg);
	//	cursor.Emit(OpCodes.Ldarg, yArg);
	//	cursor.EmitDelegate((int tileType, int x, int y) =>
	//	{
	//		if (tileType == ModContent.TileType<ContagionPlants>())
	//		{
	//			Main.tile[x, y].TileFrameX = ContagionPlants.MushroomFrameX;
	//		}
	//	});
	//}

	private static bool On_WorldGen_IsFitToPlaceFlowerIn(On_WorldGen.orig_IsFitToPlaceFlowerIn orig, int x, int y, int typeAttemptedToPlace)
	{
		var origResult = orig(x, y, typeAttemptedToPlace);
		var tile = Main.tile[x, y + 1];
		var canPlaceContagionShortGrass = y >= 1 && y <= Main.maxTilesY - 1 &&
										  tile is { HasTile: true, Slope: 0, IsHalfBlock: false } &&
										  typeAttemptedToPlace == ModContent.TileType<ContagionPlants>() &&
										  (tile.TileType == ModContent.TileType<ContagionGrass>() || tile.TileType == ModContent.TileType<ContagionJungleGrass>());
		return canPlaceContagionShortGrass || origResult;
	}
}
