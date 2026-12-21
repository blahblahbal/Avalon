PostUpdateWorld()
	Has some contagion/tropics (savanna) foliage growth stuff which would ideally be moved, but its placement is kind of important as it's in a loop which handles other logic alongside a lot of other things
	Can potentially just move these into different methods in a different file and call those from where they currently are

ConvertFromThings()
	Evaluate whether any of this is necessary, and if so, move it to the relevant alt library compat files

CheckContagionCatTail()
	Wow this is a big method for one plant

List<int> ContagionCountCollection
	This probably just needs to be moved