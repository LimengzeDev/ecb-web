using System;
using System.Runtime.InteropServices;
using System.Web.Configuration;

namespace System.Web
{
	// Token: 0x020000DD RID: 221
	[ComVisible(false)]
	internal sealed class NativeMethods
	{
		// Token: 0x06000E2E RID: 3630 RVA: 0x000031C1 File Offset: 0x000013C1
		private NativeMethods()
		{
		}

		// Token: 0x06000E2F RID: 3631
		[DllImport("Fusion.dll", CharSet = CharSet.Auto)]
		internal static extern int CreateAssemblyCache(out IAssemblyCache ppAsmCache, uint dwReserved);
	}
}
