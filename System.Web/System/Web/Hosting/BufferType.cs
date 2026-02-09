using System;

namespace System.Web.Hosting
{
	// Token: 0x020007C4 RID: 1988
	internal enum BufferType : byte
	{
		// Token: 0x040031A9 RID: 12713
		Managed,
		// Token: 0x040031AA RID: 12714
		UnmanagedPool,
		// Token: 0x040031AB RID: 12715
		IISAllocatedRequestMemory,
		// Token: 0x040031AC RID: 12716
		TransmitFile
	}
}
