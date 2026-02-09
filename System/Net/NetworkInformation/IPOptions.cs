using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002D4 RID: 724
	internal struct IPOptions
	{
		// Token: 0x060019AE RID: 6574 RVA: 0x0007DE38 File Offset: 0x0007C038
		internal IPOptions(PingOptions options)
		{
			this.ttl = 128;
			this.tos = 0;
			this.flags = 0;
			this.optionsSize = 0;
			this.optionsData = IntPtr.Zero;
			if (options != null)
			{
				this.ttl = (byte)options.Ttl;
				if (options.DontFragment)
				{
					this.flags = 2;
				}
			}
		}

		// Token: 0x04001A18 RID: 6680
		internal byte ttl;

		// Token: 0x04001A19 RID: 6681
		internal byte tos;

		// Token: 0x04001A1A RID: 6682
		internal byte flags;

		// Token: 0x04001A1B RID: 6683
		internal byte optionsSize;

		// Token: 0x04001A1C RID: 6684
		internal IntPtr optionsData;
	}
}
