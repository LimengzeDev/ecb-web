using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x02000210 RID: 528
	[StructLayout(LayoutKind.Sequential)]
	internal class SecSizes
	{
		// Token: 0x060013B1 RID: 5041 RVA: 0x00068164 File Offset: 0x00066364
		internal unsafe SecSizes(byte[] memory)
		{
			fixed (IntPtr* ptr = memory)
			{
				IntPtr ptr2 = new IntPtr((void*)ptr);
				checked
				{
					try
					{
						this.MaxToken = (int)((uint)Marshal.ReadInt32(ptr2));
						this.MaxSignature = (int)((uint)Marshal.ReadInt32(ptr2, 4));
						this.BlockSize = (int)((uint)Marshal.ReadInt32(ptr2, 8));
						this.SecurityTrailer = (int)((uint)Marshal.ReadInt32(ptr2, 12));
					}
					catch (OverflowException)
					{
						throw;
					}
				}
			}
		}

		// Token: 0x0400155B RID: 5467
		public readonly int MaxToken;

		// Token: 0x0400155C RID: 5468
		public readonly int MaxSignature;

		// Token: 0x0400155D RID: 5469
		public readonly int BlockSize;

		// Token: 0x0400155E RID: 5470
		public readonly int SecurityTrailer;

		// Token: 0x0400155F RID: 5471
		public static readonly int SizeOf = Marshal.SizeOf(typeof(SecSizes));
	}
}
