using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200026A RID: 618
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBID
	{
		// Token: 0x040017DA RID: 6106
		internal Guid uGuid;

		// Token: 0x040017DB RID: 6107
		internal int eKind;

		// Token: 0x040017DC RID: 6108
		internal IntPtr ulPropid;
	}
}
