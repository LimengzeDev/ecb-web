using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200026F RID: 623
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBCOLUMNINFO
	{
		// Token: 0x06002678 RID: 9848 RVA: 0x00105C98 File Offset: 0x00105098
		internal tagDBCOLUMNINFO()
		{
		}

		// Token: 0x040017EE RID: 6126
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string pwszName;

		// Token: 0x040017EF RID: 6127
		internal IntPtr pTypeInfo = (IntPtr)0;

		// Token: 0x040017F0 RID: 6128
		internal IntPtr iOrdinal = (IntPtr)0;

		// Token: 0x040017F1 RID: 6129
		internal int dwFlags;

		// Token: 0x040017F2 RID: 6130
		internal IntPtr ulColumnSize = (IntPtr)0;

		// Token: 0x040017F3 RID: 6131
		internal short wType;

		// Token: 0x040017F4 RID: 6132
		internal byte bPrecision;

		// Token: 0x040017F5 RID: 6133
		internal byte bScale;

		// Token: 0x040017F6 RID: 6134
		internal tagDBIDX columnid;
	}
}
