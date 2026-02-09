using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x02000214 RID: 532
	internal struct NegotiationInfo
	{
		// Token: 0x0400159C RID: 5532
		internal IntPtr PackageInfo;

		// Token: 0x0400159D RID: 5533
		internal uint NegotiationState;

		// Token: 0x0400159E RID: 5534
		internal static readonly int Size = Marshal.SizeOf(typeof(NegotiationInfo));

		// Token: 0x0400159F RID: 5535
		internal static readonly int NegotiationStateOffest = (int)Marshal.OffsetOf(typeof(NegotiationInfo), "NegotiationState");
	}
}
