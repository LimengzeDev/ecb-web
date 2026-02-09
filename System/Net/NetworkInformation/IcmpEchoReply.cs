using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002D5 RID: 725
	internal struct IcmpEchoReply
	{
		// Token: 0x04001A1D RID: 6685
		internal uint address;

		// Token: 0x04001A1E RID: 6686
		internal uint status;

		// Token: 0x04001A1F RID: 6687
		internal uint roundTripTime;

		// Token: 0x04001A20 RID: 6688
		internal ushort dataSize;

		// Token: 0x04001A21 RID: 6689
		internal ushort reserved;

		// Token: 0x04001A22 RID: 6690
		internal IntPtr data;

		// Token: 0x04001A23 RID: 6691
		internal IPOptions options;
	}
}
