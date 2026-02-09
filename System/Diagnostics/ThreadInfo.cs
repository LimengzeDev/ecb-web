using System;

namespace System.Diagnostics
{
	// Token: 0x020004EF RID: 1263
	internal class ThreadInfo
	{
		// Token: 0x04002854 RID: 10324
		public int threadId;

		// Token: 0x04002855 RID: 10325
		public int processId;

		// Token: 0x04002856 RID: 10326
		public int basePriority;

		// Token: 0x04002857 RID: 10327
		public int currentPriority;

		// Token: 0x04002858 RID: 10328
		public IntPtr startAddress;

		// Token: 0x04002859 RID: 10329
		public ThreadState threadState;

		// Token: 0x0400285A RID: 10330
		public ThreadWaitReason threadWaitReason;
	}
}
