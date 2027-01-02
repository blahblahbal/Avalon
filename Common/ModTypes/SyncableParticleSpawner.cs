using Avalon.Network;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Common.ModTypes;
public abstract class SyncableParticleSpawner : ModType
{
	public static List<SyncableParticleSpawner> CustomParticleTypes = [];
	public int Type { get; private set; }
	protected sealed override void Register()
	{
		ModTypeLookup<SyncableParticleSpawner>.Register(this);
		Type = CustomParticleTypes.Count;
		CustomParticleTypes.Add(this);
	}

	public static void SendParticle(int type, ParticleOrchestraSettings settings)
	{
		if (Main.netMode == NetmodeID.SinglePlayer)
			return;
		ModPacket packet = MessageHandler.GetPacket(NetMessageID.ParticleSpawn);
		packet.Write(type);
		settings.Serialize(packet);
		packet.Send(ignoreClient: settings.IndexOfPlayerWhoInvokedThis);
	}
	public static void RecieveSendParticle(BinaryReader reader, int fromWho)
	{
		int type = reader.ReadInt32();
		ParticleOrchestraSettings settings = new();
		settings.DeserializeFrom(reader);

		if (Main.netMode == NetmodeID.Server)
			SendParticle(type, settings);

		CustomParticleTypes[type].Spawn(settings);
	}
	public static void Spawn<T>(Vector2 position, Vector2 velocity = default, int uniqueInfoPiece = 0, int invokerOverride = -1, bool Synced = true) where T : SyncableParticleSpawner
	{
		var settings = new ParticleOrchestraSettings()
		{
			IndexOfPlayerWhoInvokedThis = invokerOverride == -1 ? (byte)Main.myPlayer : (byte)invokerOverride,
			PositionInWorld = position,
			MovementVector = velocity,
			UniqueInfoPiece = uniqueInfoPiece,
		};
		Spawn<T>(settings, Synced);
	}
	public static void Spawn<T>(ParticleOrchestraSettings settings, bool Synced = true) where T : SyncableParticleSpawner
	{
		var t = ModContent.GetInstance<T>();
		t.Spawn(settings);
		if (Synced)
			SendParticle(t.Type, settings);
	}
	public virtual void Spawn(ParticleOrchestraSettings settings)
	{
	}
}
