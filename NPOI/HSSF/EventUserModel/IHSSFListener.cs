using System;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x02000168 RID: 360
	public interface IHSSFListener
	{
		// Token: 0x06000A6B RID: 2667
		void ProcessRecord(Record record);
	}
}
