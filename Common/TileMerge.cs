using Terraria;

namespace Avalon.Common
{
	internal class TileMerge
	{
		public static void MainTileMerge_BothWays(int type1, int type2, bool merge = true)
		{
			if (type1 != type2)
			{
				Main.tileMerge[type1][type2] = merge;
				Main.tileMerge[type2][type1] = merge;
			}
		}
	}
}
