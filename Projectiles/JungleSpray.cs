using Avalon.Common.Templates;
using Terraria.ModLoader;

namespace Avalon.Projectiles;

public class JungleSpray : BiomeSprayTemplate
{
	public override int ConversionType => 0;
	public override int DustType => ModContent.DustType<Dusts.JungleSpray>();
}
