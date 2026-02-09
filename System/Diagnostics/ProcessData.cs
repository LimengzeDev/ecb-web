using System;

namespace System.Diagnostics
{
	// Token: 0x02000503 RID: 1283
	internal class ProcessData
	{
		// Token: 0x060030D8 RID: 12504 RVA: 0x000DD883 File Offset: 0x000DBA83
		public ProcessData(int pid, long startTime)
		{
			this.ProcessId = pid;
			this.StartupTime = startTime;
		}

		// Token: 0x040028B4 RID: 10420
		public int ProcessId;

		// Token: 0x040028B5 RID: 10421
		public long StartupTime;
	}
}
