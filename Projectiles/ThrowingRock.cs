using Avalon.Achievements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Projectiles;

public class ThrowingRock : ModProjectile
{
	public override void SetStaticDefaults()
	{
		ProjectileID.Sets.TrailCacheLength[Type] = 5;
		ProjectileID.Sets.TrailingMode[Type] = 2;
	}
    public override void SetDefaults()
    {
        Projectile.width = 20;
		Projectile.height = 20;
        Projectile.aiStyle = -1;
        Projectile.friendly = true;
        Projectile.penetrate = -1;
        Projectile.alpha = 0;
        Projectile.scale = 1f;
        Projectile.timeLeft = 600;
        Projectile.tileCollide = true;
    }

	public override bool PreDraw(ref Color lightColor)
	{
		var tex = TextureAssets.Projectile[Type].Value;
		for(int i = Projectile.oldPos.Length - 1; i > 0; i--)
		{
			float percent = i / (float)Projectile.oldPos.Length;
			Main.EntitySpriteDraw(tex, Projectile.oldPos[i] - Main.screenPosition + Projectile.Size / 2, null, Color.Lerp(lightColor,Color.Black,0.5f) * Projectile.Opacity * 0.3f * (1f - percent), Projectile.oldRot[i], tex.Size() / 2, Projectile.scale, SpriteEffects.None);
		}
		Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor * Projectile.Opacity, Projectile.rotation, tex.Size() / 2, Projectile.scale, SpriteEffects.None);
		return false;
	}
    public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
    {
		height -= 6;
		width -= 6;
        fallThrough = false;
        return true;
    }
	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		bool sound = false;
        if (Projectile.velocity.X != oldVelocity.X)
        {
			sound = true;
            Projectile.velocity.X = oldVelocity.X * -0.75f;
        }
        if (Projectile.velocity.Y != oldVelocity.Y && oldVelocity.Y > 2)
        {
			sound = true;
			Projectile.velocity.Y = oldVelocity.Y * -0.5f;
        }
		if (sound)
		{
			Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
			SoundEngine.PlaySound(SoundID.Item10 with { volume = Utils.Remap(Projectile.velocity.Length(), 6, 3, 0.5f, 1f) }, Projectile.position);
		}
        Point tile = Projectile.Center.ToTileCoordinates();
        if (tile.X < 10)
            tile.X = 10;
        if (tile.X > Main.maxTilesX - 10)
            tile.X = Main.maxTilesX - 10;
        if (tile.Y < 10)
            tile.Y = 10;
        if (tile.Y > Main.maxTilesY - 10)
            tile.Y = Main.maxTilesY - 10;
        for (int i = tile.X - 2; i < tile.X + 2; i++)
        {
            for (int j = tile.Y - 2; j < tile.Y + 2; j++)
            {
                if (Main.tile[i, j].HasTile && Main.tile[i, j].TileType == TileID.Glass)
                {
                    WorldGen.KillTile(i, j);
					ModContent.GetInstance<Ach_Rock>().ConditionFlag.Complete();
					Projectile.ai[1] = 1;
                }
            }
        }
        return false;
    }
    public override void AI()
    {
        if (Projectile.velocity.Y == 0f)
        {
            Projectile.velocity.X *= 0.94f;
        }
        Projectile.rotation += Projectile.velocity.X * 0.1f;
        Projectile.velocity.Y += 0.2f;
		if(Projectile.timeLeft < 60)
		{
			Projectile.Opacity = Projectile.timeLeft / 60f;
		}
        if (Projectile.ai[1] == 1)
        {
			for(int i = 0; i < 15; i++)
			{
				Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Stone);
				d.color = new Color(0.6f, 0.7f, 0.8f);
				d.velocity.Y--;
			}
            Projectile.Kill();
        }
    }
}
