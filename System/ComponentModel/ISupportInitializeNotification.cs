using System;

namespace System.ComponentModel
{
	// Token: 0x02000576 RID: 1398
	public interface ISupportInitializeNotification : ISupportInitialize
	{
		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x060033D8 RID: 13272
		bool IsInitialized { get; }

		// Token: 0x14000050 RID: 80
		// (add) Token: 0x060033D9 RID: 13273
		// (remove) Token: 0x060033DA RID: 13274
		event EventHandler Initialized;
	}
}
