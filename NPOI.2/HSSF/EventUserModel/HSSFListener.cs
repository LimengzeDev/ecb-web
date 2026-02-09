using System;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x02000046 RID: 70
	public interface HSSFListener
	{
		// Token: 0x0600024C RID: 588
		void ProcessRecord(Record record);
	}
}
