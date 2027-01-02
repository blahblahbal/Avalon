using Avalon.Common.ModTypes;
using System.IO;
using Terraria.ModLoader;

namespace Avalon.Network;

public class MessageHandler
{
	public static ModPacket GetPacket(NetMessageID messageID, int capacity = 256)
	{
		ModPacket message = ExxoAvalonOrigins.Mod.GetPacket(capacity);
		message.Write((byte)messageID);
		return message;
	}

	public static void HandlePacket(BinaryReader reader, int fromWho)
	{
		NetMessageID id = (NetMessageID)reader.ReadByte();
		switch (id)
		{
			case NetMessageID.SyncWiring:
				SyncWiring.HandlePacket(reader, fromWho);
				break;
			case NetMessageID.SyncLockUnlock:
				SyncLockUnlock.HandlePacket(reader, fromWho);
				break;
			case NetMessageID.SyncSkyBlessing:
				SyncSkyBlessing.HandlePacket(reader, fromWho);
				break;
			case NetMessageID.SyncLongbowArrowEffect:
				SyncLongbowArrowEffect.HandlePacket(reader, fromWho);
				break;
			case NetMessageID.SyncPhantasmSpawn:
				SyncPhantasmSpawn.HandlePacket(reader, fromWho);
				break;
			case NetMessageID.ParticleSpawn:
				SyncableParticleSpawner.RecieveSendParticle(reader, fromWho);
				break;
		}
	}
}
