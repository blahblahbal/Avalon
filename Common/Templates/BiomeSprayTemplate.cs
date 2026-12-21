using AltLibrary.Common.AltBiomes;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Avalon.Common.Templates;

public abstract class BiomeSprayTemplate : ModProjectile
{
	/// <summary>
	/// Set this to your <see cref="AltBiome"/>'s ConversionType.<br></br>
	/// You can retrieve the ConversionType with <see cref="ContentInstance{TBiome}.Instance"/>.ConversionType; (Where <typeparamref name="T"/> is <see cref="AltBiome"/>)
	/// </summary>
	/// <remarks>
	/// Defaults to <b>0</b>
	/// </remarks>
	public virtual int ConversionType => 0;
	/// <remarks>
	/// Defaults to <b>-1</b>
	/// </remarks>
	public virtual int DustType => -1;
	public override void SetDefaults()
	{
		Projectile.DefaultToSpray();
		Projectile.aiStyle = 0;
	}
	public override void AI()
	{
		if (Projectile.owner == Main.myPlayer)
		{
			int x = (int)(Projectile.position.X + (float)(Projectile.width / 2)) / 16;
			int y = (int)(Projectile.position.Y + (float)(Projectile.height / 2)) / 16;
			WorldGen.Convert(x, y, ConversionType, 2, tiles: true, walls: true);
		}
		if (Projectile.timeLeft > 133)
		{
			Projectile.timeLeft = 133;
		}
		if (Projectile.ai[0] > 7f)
		{
			float scale = 1f;
			switch (Projectile.ai[0])
			{
				case 8f:
					scale = 0.2f;
					break;
				case 9f:
					scale = 0.4f;
					break;
				case 10f:
					scale = 0.6f;
					break;
				case 11f:
					scale = 0.8f;
					break;
			}
			Projectile.ai[0]++;
			for (int i = 0; i < 1; i++)
			{
				Dust d = Dust.NewDustDirect(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, DustType, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 100);
				d.noGravity = true;
				d.scale *= 1.75f;
				d.velocity.X *= 2f;
				d.velocity.Y *= 2f;
				d.scale *= scale;
			}
		}
		else
		{
			Projectile.ai[0]++;
		}
		Projectile.rotation += 0.3f * Projectile.direction;
	}
	public override bool? CanCutTiles()
	{
		return false;
	}
}

