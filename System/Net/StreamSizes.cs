using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x0200020F RID: 527
	[StructLayout(LayoutKind.Sequential)]
	internal class StreamSizes
	{
		// Token: 0x060013AF RID: 5039 RVA: 0x000680B8 File Offset: 0x000662B8
		internal unsafe StreamSizes(byte[] memory)
		{
			fixed (IntPtr* ptr = memory)
			{
				IntPtr ptr2 = new IntPtr((void*)ptr);
				checked
				{
					try
					{
						this.header = (int)((uint)Marshal.ReadInt32(ptr2));
						this.trailer = (int)((uint)Marshal.ReadInt32(ptr2, 4));
						this.maximumMessage = (int)((uint)Marshal.ReadInt32(ptr2, 8));
						this.buffersCount = (int)((uint)Marshal.ReadInt32(ptr2, 12));
						this.blockSize = (int)((uint)Marshal.ReadInt32(ptr2, 16));
					}
					catch (OverflowException)
					{
						throw;
					}
				}
			}
		}

		// Token: 0x04001555 RID: 5461
		public int header;

		// Token: 0x04001556 RID: 5462
		public int trailer;

		// Token: 0x04001557 RID: 5463
		public int maximumMessage;

		// Token: 0x04001558 RID: 5464
		public int buffersCount;

		// Token: 0x04001559 RID: 5465
		public int blockSize;

		// Token: 0x0400155A RID: 5466
		public static readonly int SizeOf = Marshal.SizeOf(typeof(StreamSizes));
	}
}
