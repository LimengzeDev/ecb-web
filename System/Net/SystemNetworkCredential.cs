using System;

namespace System.Net
{
	// Token: 0x020000DC RID: 220
	internal class SystemNetworkCredential : NetworkCredential
	{
		// Token: 0x06000780 RID: 1920 RVA: 0x00029BAE File Offset: 0x00027DAE
		private SystemNetworkCredential() : base(string.Empty, string.Empty, string.Empty)
		{
		}

		// Token: 0x04000D18 RID: 3352
		internal static readonly SystemNetworkCredential defaultCredential = new SystemNetworkCredential();
	}
}
