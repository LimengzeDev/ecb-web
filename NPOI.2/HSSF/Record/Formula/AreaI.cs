using System;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000039 RID: 57
	public interface AreaI
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000198 RID: 408
		int FirstRow { get; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000199 RID: 409
		int LastRow { get; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600019A RID: 410
		int FirstColumn { get; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600019B RID: 411
		int LastColumn { get; }
	}
}
