using System;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000075 RID: 117
	public interface CellValueRecordInterface
	{
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060003A6 RID: 934
		// (set) Token: 0x060003A7 RID: 935
		int Row { get; set; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060003A8 RID: 936
		// (set) Token: 0x060003A9 RID: 937
		int Column { get; set; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060003AA RID: 938
		// (set) Token: 0x060003AB RID: 939
		short XFIndex { get; set; }
	}
}
