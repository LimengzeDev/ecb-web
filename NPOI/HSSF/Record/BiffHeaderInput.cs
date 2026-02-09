using System;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001B6 RID: 438
	public interface BiffHeaderInput
	{
		// Token: 0x06000E95 RID: 3733
		int ReadRecordSID();

		// Token: 0x06000E96 RID: 3734
		int ReadDataSize();

		// Token: 0x06000E97 RID: 3735
		int Available();
	}
}
