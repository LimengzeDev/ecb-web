using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000270 RID: 624
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBPROPINFOSET
	{
		// Token: 0x06002679 RID: 9849 RVA: 0x00105CD0 File Offset: 0x001050D0
		internal tagDBPROPINFOSET()
		{
		}

		// Token: 0x040017F7 RID: 6135
		internal IntPtr rgPropertyInfos;

		// Token: 0x040017F8 RID: 6136
		internal int cPropertyInfos;

		// Token: 0x040017F9 RID: 6137
		internal Guid guidPropertySet;
	}
}
