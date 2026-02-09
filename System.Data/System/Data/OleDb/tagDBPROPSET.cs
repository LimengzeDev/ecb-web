using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200026C RID: 620
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBPROPSET
	{
		// Token: 0x06002673 RID: 9843 RVA: 0x00105C08 File Offset: 0x00105008
		internal tagDBPROPSET()
		{
		}

		// Token: 0x06002674 RID: 9844 RVA: 0x00105C1C File Offset: 0x0010501C
		internal tagDBPROPSET(int propertyCount, Guid propertySet)
		{
			this.cProperties = propertyCount;
			this.guidPropertySet = propertySet;
		}

		// Token: 0x040017E3 RID: 6115
		internal IntPtr rgProperties;

		// Token: 0x040017E4 RID: 6116
		internal int cProperties;

		// Token: 0x040017E5 RID: 6117
		internal Guid guidPropertySet;
	}
}
