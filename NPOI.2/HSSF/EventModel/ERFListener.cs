using System;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventModel
{
	// Token: 0x020000DF RID: 223
	public interface ERFListener
	{
		// Token: 0x0600073B RID: 1851
		bool ProcessRecord(Record rec);
	}
}
