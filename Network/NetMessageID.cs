namespace Avalon.Network;

public enum NetMessageID
{
	ShadowTeleport,
	//SyncMouse = 1, // deprecated, this shit flooded the network way too much, sync mouse pos manually where needed
	SyncTime,
	SyncWiring,
	StaminaHeal,
	SyncLockUnlock,
	SyncSkyBlessing,
	//SyncOnHit,
	SyncLongbowArrowEffect,
	SyncPhantasmSpawn,
	ParticleSpawn,
}
