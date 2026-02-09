using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200026B RID: 619
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBLITERALINFO
	{
		// Token: 0x06002672 RID: 9842 RVA: 0x00105BF4 File Offset: 0x00104FF4
		internal tagDBLITERALINFO()
		{
		}

		// Token: 0x040017DD RID: 6109
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string pwszLiteralValue;

		// Token: 0x040017DE RID: 6110
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string pwszInvalidChars;

		// Token: 0x040017DF RID: 6111
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string pwszInvalidStartingChars;

		// Token: 0x040017E0 RID: 6112
		internal int it;

		// Token: 0x040017E1 RID: 6113
		internal int fSupported;

		// Token: 0x040017E2 RID: 6114
		internal int cchMaxLen;
	}
}
