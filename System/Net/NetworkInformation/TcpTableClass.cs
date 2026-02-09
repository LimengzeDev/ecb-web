using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002CE RID: 718
	internal enum TcpTableClass
	{
		// Token: 0x040019FD RID: 6653
		TcpTableBasicListener,
		// Token: 0x040019FE RID: 6654
		TcpTableBasicConnections,
		// Token: 0x040019FF RID: 6655
		TcpTableBasicAll,
		// Token: 0x04001A00 RID: 6656
		TcpTableOwnerPidListener,
		// Token: 0x04001A01 RID: 6657
		TcpTableOwnerPidConnections,
		// Token: 0x04001A02 RID: 6658
		TcpTableOwnerPidAll,
		// Token: 0x04001A03 RID: 6659
		TcpTableOwnerModuleListener,
		// Token: 0x04001A04 RID: 6660
		TcpTableOwnerModuleConnections,
		// Token: 0x04001A05 RID: 6661
		TcpTableOwnerModuleAll
	}
}
