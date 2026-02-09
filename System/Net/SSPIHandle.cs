using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020001F9 RID: 505
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct SSPIHandle
	{
		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06001318 RID: 4888 RVA: 0x000644F1 File Offset: 0x000626F1
		public bool IsZero
		{
			get
			{
				return this.HandleHi == IntPtr.Zero && this.HandleLo == IntPtr.Zero;
			}
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x00064517 File Offset: 0x00062717
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		internal void SetToInvalid()
		{
			this.HandleHi = IntPtr.Zero;
			this.HandleLo = IntPtr.Zero;
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x0006452F File Offset: 0x0006272F
		public override string ToString()
		{
			return this.HandleHi.ToString("x") + ":" + this.HandleLo.ToString("x");
		}

		// Token: 0x04001534 RID: 5428
		private IntPtr HandleHi;

		// Token: 0x04001535 RID: 5429
		private IntPtr HandleLo;
	}
}
