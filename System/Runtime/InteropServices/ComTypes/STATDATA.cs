using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020003E4 RID: 996
	[__DynamicallyInvokable]
	public struct STATDATA
	{
		// Token: 0x0400207C RID: 8316
		[__DynamicallyInvokable]
		public FORMATETC formatetc;

		// Token: 0x0400207D RID: 8317
		[__DynamicallyInvokable]
		public ADVF advf;

		// Token: 0x0400207E RID: 8318
		[__DynamicallyInvokable]
		public IAdviseSink advSink;

		// Token: 0x0400207F RID: 8319
		[__DynamicallyInvokable]
		public int connection;
	}
}
