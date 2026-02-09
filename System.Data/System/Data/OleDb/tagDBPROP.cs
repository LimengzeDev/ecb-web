using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200026D RID: 621
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBPROP
	{
		// Token: 0x06002675 RID: 9845 RVA: 0x00105C40 File Offset: 0x00105040
		internal tagDBPROP()
		{
		}

		// Token: 0x06002676 RID: 9846 RVA: 0x00105C54 File Offset: 0x00105054
		internal tagDBPROP(int propertyID, bool required, object value)
		{
			this.dwPropertyID = propertyID;
			this.dwOptions = (required ? 0 : 1);
			this.vValue = value;
		}

		// Token: 0x040017E6 RID: 6118
		internal int dwPropertyID;

		// Token: 0x040017E7 RID: 6119
		internal int dwOptions;

		// Token: 0x040017E8 RID: 6120
		internal OleDbPropertyStatus dwStatus;

		// Token: 0x040017E9 RID: 6121
		internal tagDBIDX columnid;

		// Token: 0x040017EA RID: 6122
		[MarshalAs(UnmanagedType.Struct)]
		internal object vValue;
	}
}
