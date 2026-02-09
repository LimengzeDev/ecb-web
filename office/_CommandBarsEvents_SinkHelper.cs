using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200020F RID: 527
	[ClassInterface(ClassInterfaceType.None)]
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	public sealed class _CommandBarsEvents_SinkHelper : _CommandBarsEvents
	{
		// Token: 0x060011BA RID: 4538 RVA: 0x00002C48 File Offset: 0x00001C48
		public void OnUpdate()
		{
			if (this.m_OnUpdateDelegate != null)
			{
				this.m_OnUpdateDelegate();
				return;
			}
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x00002C74 File Offset: 0x00001C74
		internal _CommandBarsEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_OnUpdateDelegate = null;
		}

		// Token: 0x04000B6B RID: 2923
		public _CommandBarsEvents_OnUpdateEventHandler m_OnUpdateDelegate;

		// Token: 0x04000B6C RID: 2924
		public int m_dwCookie;
	}
}
