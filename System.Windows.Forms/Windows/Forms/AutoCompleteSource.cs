using System;

namespace System.Windows.Forms
{
	// Token: 0x02000118 RID: 280
	public enum AutoCompleteSource
	{
		// Token: 0x0400055A RID: 1370
		FileSystem = 1,
		// Token: 0x0400055B RID: 1371
		HistoryList,
		// Token: 0x0400055C RID: 1372
		RecentlyUsedList = 4,
		// Token: 0x0400055D RID: 1373
		AllUrl = 6,
		// Token: 0x0400055E RID: 1374
		AllSystemSources,
		// Token: 0x0400055F RID: 1375
		FileSystemDirectories = 32,
		// Token: 0x04000560 RID: 1376
		CustomSource = 64,
		// Token: 0x04000561 RID: 1377
		None = 128,
		// Token: 0x04000562 RID: 1378
		ListItems = 256
	}
}
