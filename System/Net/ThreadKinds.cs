using System;

namespace System.Net
{
	// Token: 0x020001C2 RID: 450
	[Flags]
	internal enum ThreadKinds
	{
		// Token: 0x04001450 RID: 5200
		Unknown = 0,
		// Token: 0x04001451 RID: 5201
		User = 1,
		// Token: 0x04001452 RID: 5202
		System = 2,
		// Token: 0x04001453 RID: 5203
		Sync = 4,
		// Token: 0x04001454 RID: 5204
		Async = 8,
		// Token: 0x04001455 RID: 5205
		Timer = 16,
		// Token: 0x04001456 RID: 5206
		CompletionPort = 32,
		// Token: 0x04001457 RID: 5207
		Worker = 64,
		// Token: 0x04001458 RID: 5208
		Finalization = 128,
		// Token: 0x04001459 RID: 5209
		Other = 256,
		// Token: 0x0400145A RID: 5210
		OwnerMask = 3,
		// Token: 0x0400145B RID: 5211
		SyncMask = 12,
		// Token: 0x0400145C RID: 5212
		SourceMask = 496,
		// Token: 0x0400145D RID: 5213
		SafeSources = 352,
		// Token: 0x0400145E RID: 5214
		ThreadPool = 96
	}
}
