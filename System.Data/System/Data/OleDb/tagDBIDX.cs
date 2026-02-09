using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000269 RID: 617
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct tagDBIDX
	{
		// Token: 0x040017D7 RID: 6103
		internal Guid uGuid;

		// Token: 0x040017D8 RID: 6104
		internal int eKind;

		// Token: 0x040017D9 RID: 6105
		internal IntPtr ulPropid;
	}
}
