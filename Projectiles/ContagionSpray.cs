using Avalon.Common.Templates;
using Avalon.ModSupport.AltLib;
using Terraria.ModLoader;

namespace Avalon.Projectiles;

public class ContagionSpray : BiomeSprayTemplate
{
	public override int ConversionType => ContentInstance<ContagionAltBiome>.Instance.ConversionType;
	public override int DustType => ModContent.DustType<Dusts.ContagionSpray>();
}
