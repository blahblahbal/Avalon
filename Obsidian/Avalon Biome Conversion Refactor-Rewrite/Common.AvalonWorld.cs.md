- [ ] PostUpdateWorld()
	Has some contagion/tropics (savanna) foliage growth stuff which would ideally be moved, but its placement is kind of important as it's in a loop which handles other logic alongside a lot of other things
	Can potentially just move these into different methods in a different file and call those from where they currently are

- [ ] ConvertFromThings()
	Evaluate whether any of this is necessary, and if so, move it to the relevant alt library compat files
	Deleted for now, was only referenced once in Common.AvalonGlobalProjectile.PostAI() for purification powder and pure spray

- [ ] CheckContagionCatTail()
	Wow this is a big method for one plant

- [ ] List\<int\> ContagionCountCollection
	This probably just needs to be moved

- [ ] WorldEvil WorldEvil
- [ ] WorldJungle WorldJungle
	They MUST be kept in the mod, in order to port legacy worlds. However, all uses except for in ModSupport.AltLib.AltLibrarySupport.ImportSaveData() should (probably) be removed (possible retain world icon rendering too?)

- [ ] CopperVariant
- [ ] IronVariant
- [ ] SilverVariant
- [ ] GoldVariant
	These were straight up unused

- [ ] RhodiumVariant
	This IS used, and afaik, rhodium alts haven't been added to the alt lib support yet either, so should probably be kept so legacy worlds can be imported (and it's not a vanilla thing so we probably need to keep it anyway, not sure)