using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000272 RID: 626
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct tagDBPROPIDSET
	{
		// Token: 0x040017FF RID: 6143
		internal IntPtr rgPropertyIDs;

		// Token: 0x04001800 RID: 6144
		internal int cPropertyIDs;

		// Token: 0x04001801 RID: 6145
		internal Guid guidPropertySet;
	}
}
