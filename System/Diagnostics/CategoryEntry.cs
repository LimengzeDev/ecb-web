using System;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x020004E3 RID: 1251
	internal class CategoryEntry
	{
		// Token: 0x06002F60 RID: 12128 RVA: 0x000D59A4 File Offset: 0x000D3BA4
		internal CategoryEntry(NativeMethods.PERF_OBJECT_TYPE perfObject)
		{
			this.NameIndex = perfObject.ObjectNameTitleIndex;
			this.HelpIndex = perfObject.ObjectHelpTitleIndex;
			this.CounterIndexes = new int[perfObject.NumCounters];
			this.HelpIndexes = new int[perfObject.NumCounters];
		}

		// Token: 0x040027CE RID: 10190
		internal int NameIndex;

		// Token: 0x040027CF RID: 10191
		internal int HelpIndex;

		// Token: 0x040027D0 RID: 10192
		internal int[] CounterIndexes;

		// Token: 0x040027D1 RID: 10193
		internal int[] HelpIndexes;
	}
}
