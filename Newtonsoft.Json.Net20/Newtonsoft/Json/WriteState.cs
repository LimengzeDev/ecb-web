using System;

namespace Newtonsoft.Json
{
	// Token: 0x02000080 RID: 128
	public enum WriteState
	{
		// Token: 0x040001EE RID: 494
		Error,
		// Token: 0x040001EF RID: 495
		Closed,
		// Token: 0x040001F0 RID: 496
		Object,
		// Token: 0x040001F1 RID: 497
		Array,
		// Token: 0x040001F2 RID: 498
		Constructor,
		// Token: 0x040001F3 RID: 499
		Property,
		// Token: 0x040001F4 RID: 500
		Start
	}
}
