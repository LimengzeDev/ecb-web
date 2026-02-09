using System;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x02000169 RID: 361
	public abstract class AbortableHSSFListener : IHSSFListener
	{
		// Token: 0x06000A6C RID: 2668 RVA: 0x00028DD8 File Offset: 0x00026FD8
		public virtual void ProcessRecord(Record record)
		{
		}

		// Token: 0x06000A6D RID: 2669
		public abstract short AbortableProcessRecord(Record record);
	}
}
