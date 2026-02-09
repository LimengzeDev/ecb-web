using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000268 RID: 616
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct tagDBCOLUMNACCESS
	{
		// Token: 0x040017CE RID: 6094
		internal IntPtr pData;

		// Token: 0x040017CF RID: 6095
		internal tagDBIDX columnid;

		// Token: 0x040017D0 RID: 6096
		internal IntPtr cbDataLen;

		// Token: 0x040017D1 RID: 6097
		internal int dwStatus;

		// Token: 0x040017D2 RID: 6098
		internal IntPtr cbMaxLen;

		// Token: 0x040017D3 RID: 6099
		internal IntPtr dwReserved;

		// Token: 0x040017D4 RID: 6100
		internal short wType;

		// Token: 0x040017D5 RID: 6101
		internal byte bPrecision;

		// Token: 0x040017D6 RID: 6102
		internal byte bScale;
	}
}
