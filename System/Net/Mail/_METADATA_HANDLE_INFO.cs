using System;
using System.Runtime.InteropServices;

namespace System.Net.Mail
{
	// Token: 0x02000261 RID: 609
	[StructLayout(LayoutKind.Sequential)]
	internal class _METADATA_HANDLE_INFO
	{
		// Token: 0x060016EF RID: 5871 RVA: 0x00075F96 File Offset: 0x00074196
		private _METADATA_HANDLE_INFO()
		{
			this.dwMDPermissions = 0;
			this.dwMDSystemChangeNumber = 0;
		}

		// Token: 0x0400177B RID: 6011
		internal int dwMDPermissions;

		// Token: 0x0400177C RID: 6012
		internal int dwMDSystemChangeNumber;
	}
}
