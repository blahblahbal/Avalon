using Avalon.Rarities;
using Daybreak.Common.Features.Rarities;
using Daybreak.Common.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Avalon.Items;

public class RarityPreviewer : ModItem
{
	public override void SetStaticDefaults()
	{
		ItemID.Sets.OpenableBag[Type] = true;
	}
	public override void SetDefaults()
	{
		Item.maxStack = 1;
		Item.rare = ItemRarityID.Purple;
	}
	private static bool _shouldSave = false;
	public override void RightClick(Player player)
	{
		_shouldSave = true;
		Item.stack++;
	}

	private Color HexToColor(string hex)
	{
		uint.TryParse(hex, NumberStyles.HexNumber, CultureInfo.CurrentCulture, out var result);
		uint b = result & 0xFFu;
		uint g = (result >> 8) & 0xFFu;
		uint r = (result >> 16) & 0xFFu;
		return new Color((int)r, (int)g, (int)b);
	}

	private void DrawTheThing(Color multiColor, ref int x, ref int y)
	{
		Vector2 scale = Vector2.One;
		int height = (int)ChatManager.GetStringSize(FontAssets.MouseText.Value, "White", scale).Y;
		for (int i = 0; i < 12; i++)
		{
			ChatManager.DrawColorCodedString(Main.spriteBatch, FontAssets.MouseText.Value, DisplayName.Value, new Vector2(x, y) + new Vector2(1.5f).RotatedBy(i * MathHelper.TwoPi / 12), Main.DiscoColor, 0, Vector2.Zero, scale);
		}
		ChatManager.DrawColorCodedString(Main.spriteBatch, FontAssets.MouseText.Value, DisplayName.Value, new Vector2(x, y), new Color(255 - Main.DiscoR, 255 - Main.DiscoG, 255 - Main.DiscoB), 0, Vector2.Zero, scale);
		y += height;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, "White", new Vector2(x, y), multiColor, 0, Vector2.Zero, scale);
		y += height;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, "Blue", new Vector2(x, y), HexToColor("9696FF").MultiplyRGB(multiColor), 0, Vector2.Zero, scale);
		y += height;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, "Green", new Vector2(x, y), HexToColor("96FF96").MultiplyRGB(multiColor), 0, Vector2.Zero, scale);
		y += height;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, "Orange", new Vector2(x, y), HexToColor("FFC896").MultiplyRGB(multiColor), 0, Vector2.Zero, scale);
		y += height;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, "Light Red", new Vector2(x, y), HexToColor("FF9696").MultiplyRGB(multiColor), 0, Vector2.Zero, scale);
		y += height;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, "Pink", new Vector2(x, y), HexToColor("FF96FF").MultiplyRGB(multiColor), 0, Vector2.Zero, scale);
		y += height;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, "Light Purple", new Vector2(x, y), HexToColor("D2A0FF").MultiplyRGB(multiColor), 0, Vector2.Zero, scale);
		y += height;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, "Lime", new Vector2(x, y), HexToColor("96FF0A").MultiplyRGB(multiColor), 0, Vector2.Zero, scale);
		y += height;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, "Yellow", new Vector2(x, y), HexToColor("FFFF0A").MultiplyRGB(multiColor), 0, Vector2.Zero, scale);
		y += height;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, "Cyan", new Vector2(x, y), HexToColor("05C8FF").MultiplyRGB(multiColor), 0, Vector2.Zero, scale);
		y += height;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, "Red", new Vector2(x, y), HexToColor("FF2864").MultiplyRGB(multiColor), 0, Vector2.Zero, scale);
		y += height;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, "Purple", new Vector2(x, y), HexToColor("B428FF").MultiplyRGB(multiColor), 0, Vector2.Zero, scale);
		y += height;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, "Azure", new Vector2(x, y), ModContent.GetInstance<PostMoonlordRarities.Azure_12>().RarityColor.MultiplyRGB(multiColor), 0, Vector2.Zero, scale);
		y += height;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, "Magenta", new Vector2(x, y), ModContent.GetInstance<PostMoonlordRarities.Magenta_13>().RarityColor.MultiplyRGB(multiColor), 0, Vector2.Zero, scale);
		y += height;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, "Teal", new Vector2(x, y), ModContent.GetInstance<PostMoonlordRarities.Teal_14>().RarityColor.MultiplyRGB(multiColor), 0, Vector2.Zero, scale);
		y += height;
		ModContent.GetInstance<PostMoonlordRarities.Flame_15>().RenderText(Main.spriteBatch, FontAssets.MouseText.Value, "Flame", new Vector2(x, y), multiColor, 0, Vector2.Zero, scale, SpriteEffects.None, new RarityDrawContext(true, RarityDrawContext.Kind.ItemTooltip));
		y += height;
		ModContent.GetInstance<PostMoonlordRarities.Curse_16>().RenderText(Main.spriteBatch, FontAssets.MouseText.Value, "Curse", new Vector2(x, y), multiColor, 0, Vector2.Zero, scale, SpriteEffects.None, new RarityDrawContext(true, RarityDrawContext.Kind.ItemTooltip));
		y += height;
		ModContent.GetInstance<PostMoonlordRarities.Ocean_17>().RenderText(Main.spriteBatch, FontAssets.MouseText.Value, "Ocean", new Vector2(x, y), multiColor, 0, Vector2.Zero, scale, SpriteEffects.None, new RarityDrawContext(true, RarityDrawContext.Kind.ItemTooltip));
		y += height;
		ModContent.GetInstance<PostMoonlordRarities.Oblivion_18>().RenderText(Main.spriteBatch, FontAssets.MouseText.Value, "Oblivion", new Vector2(x, y), multiColor, 0, Vector2.Zero, scale, SpriteEffects.None, new RarityDrawContext(true, RarityDrawContext.Kind.ItemTooltip));
		y += height;
		ModContent.GetInstance<PostMoonlordRarities.Silver_19>().RenderText(Main.spriteBatch, FontAssets.MouseText.Value, "Silver", new Vector2(x, y), multiColor, 0, Vector2.Zero, scale, SpriteEffects.None, new RarityDrawContext(true, RarityDrawContext.Kind.ItemTooltip));
		y += height;
		ModContent.GetInstance<PostMoonlordRarities.Gold_20>().RenderText(Main.spriteBatch, FontAssets.MouseText.Value, "Gold", new Vector2(x, y), multiColor, 0, Vector2.Zero, scale, SpriteEffects.None, new RarityDrawContext(true, RarityDrawContext.Kind.ItemTooltip));
		y += height;
		ModContent.GetInstance<PostMoonlordRarities.Ultrablivion_Final>().RenderText(Main.spriteBatch, FontAssets.MouseText.Value, "Ultrablivion", new Vector2(x, y), multiColor, 0, Vector2.Zero, scale, SpriteEffects.None, new RarityDrawContext(true, RarityDrawContext.Kind.ItemTooltip));
	}
	public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
	{
		DrawTheThing(Main.MouseTextColorReal, ref x, ref y);
		if (_shouldSave)
		{
			var target = RenderTargetPool.Shared.Rent(Main.instance.GraphicsDevice, 300, y);
			y = 0;
			x = 10;
			Main.spriteBatch.End(out var ss);
			using (target.Scope(true, Color.Transparent))
			{
				Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, ss.SamplerState, ss.DepthStencilState, ss.RasterizerState, null, Matrix.Identity);
				DrawTheThing(Color.White, ref x, ref y);
				Main.spriteBatch.End();
			}
			Main.spriteBatch.Begin(ss);
			string path = Path.Combine(Main.SavePath, "AvalonSavedImages");
			Directory.CreateDirectory(path);
			FileStream stream = new(Path.Combine(path,"Rarities.png"),FileMode.Create);
			target.Target.SaveAsPng(stream,target.Target.Width,target.Target.Height);
			RenderTargetPool.Shared.Return(target);

			Main.NewText("Picture saved to: " + $"[c/2eec78:" + path + ".png" + $"]");
			_shouldSave = false;
		}
		return false;
	}
}
