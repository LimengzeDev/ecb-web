using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000267 RID: 615
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBBINDING
	{
		// Token: 0x06002670 RID: 9840 RVA: 0x00105BCC File Offset: 0x00104FCC
		internal tagDBBINDING()
		{
		}

		// Token: 0x040017BF RID: 6079
		internal IntPtr iOrdinal;

		// Token: 0x040017C0 RID: 6080
		internal IntPtr obValue;

		// Token: 0x040017C1 RID: 6081
		internal IntPtr obLength;

		// Token: 0x040017C2 RID: 6082
		internal IntPtr obStatus;

		// Token: 0x040017C3 RID: 6083
		internal IntPtr pTypeInfo;

		// Token: 0x040017C4 RID: 6084
		internal IntPtr pObject;

		// Token: 0x040017C5 RID: 6085
		internal IntPtr pBindExt;

		// Token: 0x040017C6 RID: 6086
		internal int dwPart;

		// Token: 0x040017C7 RID: 6087
		internal int dwMemOwner;

		// Token: 0x040017C8 RID: 6088
		internal int eParamIO;

		// Token: 0x040017C9 RID: 6089
		internal IntPtr cbMaxLen;

		// Token: 0x040017CA RID: 6090
		internal int dwFlags;

		// Token: 0x040017CB RID: 6091
		internal short wType;

		// Token: 0x040017CC RID: 6092
		internal byte bPrecision;

		// Token: 0x040017CD RID: 6093
		internal byte bScale;
	}
}
