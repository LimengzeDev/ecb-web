using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000313 RID: 787
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class RefreshEvents_SinkHelper : RefreshEvents
	{
		// Token: 0x06003EE0 RID: 16096 RVA: 0x000032AC File Offset: 0x000022AC
		public void AfterRefresh(bool A_1)
		{
			if (this.m_AfterRefreshDelegate != null)
			{
				this.m_AfterRefreshDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003EE1 RID: 16097 RVA: 0x000032DC File Offset: 0x000022DC
		public void BeforeRefresh(ref bool A_1)
		{
			if (this.m_BeforeRefreshDelegate != null)
			{
				this.m_BeforeRefreshDelegate(ref A_1);
				return;
			}
		}

		// Token: 0x06003EE2 RID: 16098 RVA: 0x0000330C File Offset: 0x0000230C
		internal RefreshEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_AfterRefreshDelegate = null;
			this.m_BeforeRefreshDelegate = null;
		}

		// Token: 0x040006D9 RID: 1753
		public RefreshEvents_AfterRefreshEventHandler m_AfterRefreshDelegate;

		// Token: 0x040006DA RID: 1754
		public RefreshEvents_BeforeRefreshEventHandler m_BeforeRefreshDelegate;

		// Token: 0x040006DB RID: 1755
		public int m_dwCookie;
	}
}
