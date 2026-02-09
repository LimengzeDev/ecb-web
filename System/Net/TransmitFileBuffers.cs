using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020001D5 RID: 469
	[StructLayout(LayoutKind.Sequential)]
	internal class TransmitFileBuffers
	{
		// Token: 0x040014C2 RID: 5314
		internal IntPtr preBuffer;

		// Token: 0x040014C3 RID: 5315
		internal int preBufferLength;

		// Token: 0x040014C4 RID: 5316
		internal IntPtr postBuffer;

		// Token: 0x040014C5 RID: 5317
		internal int postBufferLength;
	}
}
