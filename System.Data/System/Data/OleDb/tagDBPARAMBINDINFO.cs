using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000266 RID: 614
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct tagDBPARAMBINDINFO
	{
		// Token: 0x040017B9 RID: 6073
		internal IntPtr pwszDataSourceType;

		// Token: 0x040017BA RID: 6074
		internal IntPtr pwszName;

		// Token: 0x040017BB RID: 6075
		internal IntPtr ulParamSize;

		// Token: 0x040017BC RID: 6076
		internal int dwFlags;

		// Token: 0x040017BD RID: 6077
		internal byte bPrecision;

		// Token: 0x040017BE RID: 6078
		internal byte bScale;
	}
}
