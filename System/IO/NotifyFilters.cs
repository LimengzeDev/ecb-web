using System;

namespace System.IO
{
	// Token: 0x020003F9 RID: 1017
	[Flags]
	public enum NotifyFilters
	{
		// Token: 0x04002091 RID: 8337
		FileName = 1,
		// Token: 0x04002092 RID: 8338
		DirectoryName = 2,
		// Token: 0x04002093 RID: 8339
		Attributes = 4,
		// Token: 0x04002094 RID: 8340
		Size = 8,
		// Token: 0x04002095 RID: 8341
		LastWrite = 16,
		// Token: 0x04002096 RID: 8342
		LastAccess = 32,
		// Token: 0x04002097 RID: 8343
		CreationTime = 64,
		// Token: 0x04002098 RID: 8344
		Security = 256
	}
}
