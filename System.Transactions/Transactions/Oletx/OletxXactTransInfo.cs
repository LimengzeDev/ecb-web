using System;
using System.Runtime.InteropServices;

namespace System.Transactions.Oletx
{
	// Token: 0x020000BF RID: 191
	[ComVisible(false)]
	internal struct OletxXactTransInfo
	{
		// Token: 0x0600052F RID: 1327 RVA: 0x0001924C File Offset: 0x0001864C
		internal OletxXactTransInfo(Guid guid, OletxTransactionIsolationLevel isoLevel)
		{
			this.uow = guid;
			this.isoLevel = isoLevel;
			this.isoFlags = OletxTransactionIsoFlags.ISOFLAG_NONE;
			this.grfTCSupported = 0;
			this.grfRMSupported = 0;
			this.grfTCSupportedRetaining = 0;
			this.grfRMSupportedRetaining = 0;
		}

		// Token: 0x040002AC RID: 684
		internal Guid uow;

		// Token: 0x040002AD RID: 685
		internal OletxTransactionIsolationLevel isoLevel;

		// Token: 0x040002AE RID: 686
		internal OletxTransactionIsoFlags isoFlags;

		// Token: 0x040002AF RID: 687
		internal int grfTCSupported;

		// Token: 0x040002B0 RID: 688
		internal int grfRMSupported;

		// Token: 0x040002B1 RID: 689
		internal int grfTCSupportedRetaining;

		// Token: 0x040002B2 RID: 690
		internal int grfRMSupportedRetaining;
	}
}
