- [ ] The way the SoilTypes array works is super weird, needs to be redone

- [x] Add customisation for plant growth framing, ideally define it in the plants tile instead of the grass tile, because plants can grow on multiple different grasses

~~Add a herb field? Or more probably a method to override to determine conditions for the herb~~
	Herbs grow on more than just grasses, so this is likely inappropriate

- [ ] bool SpreadsToSoil
	Mention how alt lib does spreading to soil in the xml docs (does alt lib do this??)
	Do evil biomes spread to plain mud on their own? (the answer is yes, even in prehardmode)
		[[Spreading]]
	It's currently set to false for all grasses, for testing

- [ ] Flower Boots support (currently only savanna grass needs this)

- [ ] Grasses aren't dropping anything when blockswapped