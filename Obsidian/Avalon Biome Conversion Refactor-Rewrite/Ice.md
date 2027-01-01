- [x] Slipperiness

- [x] Vanilla ices are in Main.tileShine2, but do not draw brighter, find out why
	Terraria.Main.shine() modifies the colour they draw with, red ice doesn't do this and it's really not noticeable at all, so I'm omitting it

- [ ] Added to TileID.Sets.SnowBiome, check if this behaviour is repeated anywhere without explicit addition to the set