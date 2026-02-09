using System;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001A1 RID: 417
	public interface CellValueRecordInterface
	{
		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000D9F RID: 3487
		// (set) Token: 0x06000DA0 RID: 3488
		int Row { get; set; }

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000DA1 RID: 3489
		// (set) Token: 0x06000DA2 RID: 3490
		int Column { get; set; }

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000DA3 RID: 3491
		// (set) Token: 0x06000DA4 RID: 3492
		short XFIndex { get; set; }
	}
}
