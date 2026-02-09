using System;

namespace System.Web.UI
{
	// Token: 0x02000278 RID: 632
	[Flags]
	public enum DataSourceCapabilities
	{
		// Token: 0x04001974 RID: 6516
		None = 0,
		// Token: 0x04001975 RID: 6517
		Sort = 1,
		// Token: 0x04001976 RID: 6518
		Page = 2,
		// Token: 0x04001977 RID: 6519
		RetrieveTotalRowCount = 4
	}
}
