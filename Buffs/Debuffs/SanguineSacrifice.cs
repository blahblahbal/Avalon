using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Avalon.Buffs.Debuffs;

public class SanguineSacrifice : ModBuff
{
    public override void SetStaticDefaults()
    {
        Main.debuff[Type] = true;
    }
	public override void Update(Player player, ref int buffIndex)
	{
		if (player.buffTime[buffIndex] <= 2)
		{
			player.eyeHelper.BlinkBecausePlayerGotHurt();
		}
	}
}
public class SanguineSacrificeEyes : PlayerDrawLayer
{
	public override Position GetDefaultPosition() => new BeforeParent(Terraria.DataStructures.PlayerDrawLayers.FirstVanillaLayer);

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		if (drawInfo.drawPlayer.HasBuff<SanguineSacrifice>())
		{
			drawInfo.colorEyes = Color.Red;
			drawInfo.colorEyeWhites = drawInfo.colorEyeWhites.MultiplyRGB(new Color(0.1f, 0.12f, 0.15f));
		}
	}
}
