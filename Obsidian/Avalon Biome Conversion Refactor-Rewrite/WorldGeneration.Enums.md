WorldEvil.cs | WorldJungle.cs

- [ ] Can these continue to be used? My assumption is no, and that we should use WorldBiomeManager.WorldEvil == ModContent.GetInstance\<AltBiome\>()

- [ ] They MUST be kept in the mod, in order to port legacy worlds. However, all uses except for in ModSupport.AltLib.AltLibrarySupport.ImportSaveData() should (probably) be removed (possible retain world icon rendering too?)