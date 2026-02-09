using System;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventModel
{
	// Token: 0x02000166 RID: 358
	public interface IERFListener
	{
		// Token: 0x06000A66 RID: 2662
		bool ProcessRecord(Record rec);
	}
}
