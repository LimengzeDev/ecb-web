using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x02000213 RID: 531
	[StructLayout(LayoutKind.Sequential)]
	internal class SslConnectionInfo
	{
		// Token: 0x060013B3 RID: 5043 RVA: 0x00068200 File Offset: 0x00066400
		internal unsafe SslConnectionInfo(byte[] nativeBuffer)
		{
			fixed (IntPtr* ptr = nativeBuffer)
			{
				IntPtr ptr2 = new IntPtr((void*)ptr);
				this.Protocol = Marshal.ReadInt32(ptr2);
				this.DataCipherAlg = Marshal.ReadInt32(ptr2, 4);
				this.DataKeySize = Marshal.ReadInt32(ptr2, 8);
				this.DataHashAlg = Marshal.ReadInt32(ptr2, 12);
				this.DataHashKeySize = Marshal.ReadInt32(ptr2, 16);
				this.KeyExchangeAlg = Marshal.ReadInt32(ptr2, 20);
				this.KeyExchKeySize = Marshal.ReadInt32(ptr2, 24);
			}
		}

		// Token: 0x04001595 RID: 5525
		public readonly int Protocol;

		// Token: 0x04001596 RID: 5526
		public readonly int DataCipherAlg;

		// Token: 0x04001597 RID: 5527
		public readonly int DataKeySize;

		// Token: 0x04001598 RID: 5528
		public readonly int DataHashAlg;

		// Token: 0x04001599 RID: 5529
		public readonly int DataHashKeySize;

		// Token: 0x0400159A RID: 5530
		public readonly int KeyExchangeAlg;

		// Token: 0x0400159B RID: 5531
		public readonly int KeyExchKeySize;
	}
}
