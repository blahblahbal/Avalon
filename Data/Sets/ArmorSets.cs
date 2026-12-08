using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Data.Sets;

[ReinitializeDuringResizeArrays]
public static class ArmorSets
{
	[ReinitializeDuringResizeArrays]
	public static class Head
	{
		/// <summary>
		/// ModifyEquipTextureDraw is needed for this. Check if methodName == OverShoulderHeads.METHOD_NAME to check if it's the over-shoulder drawing.
		/// </summary>
		public static bool[] LayerdAboveShoulder = ArmorIDs.Head.Sets.Factory.CreateNamedSet("LayeredAboveShoulder").Description("Heads in this set layer above the shoulders. ModifyEquipTextureDraw and return false if methodName != \"HeadOverShoulder\" to prevent drawing twice").RegisterBoolSet();
	}
}
