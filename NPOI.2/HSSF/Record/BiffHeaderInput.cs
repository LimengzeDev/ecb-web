using System;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000249 RID: 585
	public interface BiffHeaderInput
	{
		// Token: 0x06001580 RID: 5504
		int ReadRecordSID();

		// Token: 0x06001581 RID: 5505
		int ReadDataSize();

		// Token: 0x06001582 RID: 5506
		int Available();
	}
}
