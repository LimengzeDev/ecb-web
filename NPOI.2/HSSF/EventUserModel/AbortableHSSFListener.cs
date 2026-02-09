using System;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x020002DD RID: 733
	public abstract class AbortableHSSFListener : HSSFListener
	{
		// Token: 0x06001AB1 RID: 6833 RVA: 0x0004B1B9 File Offset: 0x000493B9
		public void ProcessRecord(Record record)
		{
		}

		// Token: 0x06001AB2 RID: 6834
		public abstract short abortableProcessRecord(Record record);
	}
}
