using Avalon.Common.EnemyGauntletSystem;
using Avalon.Common.EnemyGauntletSystem.Gauntlets;
using Avalon.Common.Templates;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Avalon.Tiles.Furniture.Functional;

public class EnemyGauntletChest : ChestTemplate
{
	public override int DropItem => ItemID.Skull;
	public override void AddMapEntries()
	{
		for(int i = 0; i < 6; i++)
		{
			AddMapEntry(new Color(174, 129, 92), this.GetLocalization("MapEntry" + i), MapChestName);
		}
	}
	public override bool IsLockedChest(int i, int j)
	{
		return IsADangerousChest(i,j);
	}
	public static bool IsADangerousChest(int i, int j)
	{
		return (TileObjectData.GetTileStyle(Main.tile[i, j]) + 1) % 2 == 0;
	}
	public static Rectangle GetArenaArea(int i, int j)
	{
		int style = TileObjectData.GetTileStyle(Main.tile[i, j]);
		Point topLeft = TileObjectData.TopLeft(i, j).ToPoint();
		switch (style)
		{
			case 1:
				return new Rectangle(topLeft.X - 40, topLeft.Y - 25, 81, 41);
			case 5:
				return new Rectangle(topLeft.X - 23, topLeft.Y - 15, 48, 21);
		}
		return new();
	}
	//public override void NearbyEffects(int i, int j, bool closer)
	//{
	//	if (closer || !TileObjectData.IsTopLeft(i, j))
	//		return;
	//	int style = TileObjectData.GetTileStyle(Main.tile[i, j]);
	//	if ((style + 1) % 2 == 0)
	//	{
	//		Rectangle rect = GetArenaArea(i, j);
	//		GauntletTileImmunity.ArenaRectangles.Add(rect);
	//		//rect.X *= 16;
	//		//rect.Y *= 16;
	//		//rect.Width *= 16;
	//		//rect.Height *= 16;
	//		//if (Main.LocalPlayer.Hitbox.Intersects(rect))
	//		//	Main.LocalPlayer.AddBuff(BuffID.NoBuilding, 4);
	//	}
	//}
	public override bool RightClick(int i, int j)
	{
		int style = TileObjectData.GetTileStyle(Main.tile[i, j]);
		if ((style + 1) % 2 == 0)
		{
			Point topLeft = TileObjectData.TopLeft(i, j).ToPoint();
			for(int x = 0; x < EnemyGauntletSystem.Gauntlets.Length; x++)
			{
				if (EnemyGauntletSystem.Gauntlets[x] != null && EnemyGauntletSystem.Gauntlets[x].PointOfInterest == topLeft)
				{
					return base.RightClick(i, j);
				}
			}
			switch (style)
			{
				case 1:
					var EG = new IceShrineGauntlet();
					EG.Begin(GetArenaArea(i, j), topLeft);
					break;
				case 5:
					var EG2 = new CavernShrineGauntlet();
					EG2.Begin(GetArenaArea(i, j), topLeft);
					break;
			}
		}
		return base.RightClick(i,j);
	}
}
