using System;
using System.Collections;

namespace System.Diagnostics
{
	// Token: 0x020004EE RID: 1262
	internal class ProcessInfo
	{
		// Token: 0x04002844 RID: 10308
		public ArrayList threadInfoList = new ArrayList();

		// Token: 0x04002845 RID: 10309
		public int basePriority;

		// Token: 0x04002846 RID: 10310
		public string processName;

		// Token: 0x04002847 RID: 10311
		public int processId;

		// Token: 0x04002848 RID: 10312
		public int handleCount;

		// Token: 0x04002849 RID: 10313
		public long poolPagedBytes;

		// Token: 0x0400284A RID: 10314
		public long poolNonpagedBytes;

		// Token: 0x0400284B RID: 10315
		public long virtualBytes;

		// Token: 0x0400284C RID: 10316
		public long virtualBytesPeak;

		// Token: 0x0400284D RID: 10317
		public long workingSetPeak;

		// Token: 0x0400284E RID: 10318
		public long workingSet;

		// Token: 0x0400284F RID: 10319
		public long pageFileBytesPeak;

		// Token: 0x04002850 RID: 10320
		public long pageFileBytes;

		// Token: 0x04002851 RID: 10321
		public long privateBytes;

		// Token: 0x04002852 RID: 10322
		public int mainModuleId;

		// Token: 0x04002853 RID: 10323
		public int sessionId;
	}
}
