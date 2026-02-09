using System;

namespace NPOI.SS.Formula
{
	// Token: 0x020000C8 RID: 200
	public interface ISheetRange
	{
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000454 RID: 1108
		int FirstSheetIndex { get; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000455 RID: 1109
		int LastSheetIndex { get; }
	}
}
