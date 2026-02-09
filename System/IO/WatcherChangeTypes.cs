using System;

namespace System.IO
{
	// Token: 0x02000406 RID: 1030
	[Flags]
	public enum WatcherChangeTypes
	{
		// Token: 0x040020D0 RID: 8400
		Created = 1,
		// Token: 0x040020D1 RID: 8401
		Deleted = 2,
		// Token: 0x040020D2 RID: 8402
		Changed = 4,
		// Token: 0x040020D3 RID: 8403
		Renamed = 8,
		// Token: 0x040020D4 RID: 8404
		All = 15
	}
}
