using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000213 RID: 531
	[ClassInterface(ClassInterfaceType.None)]
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	public sealed class _CustomTaskPaneEvents_SinkHelper : _CustomTaskPaneEvents
	{
		// Token: 0x060011CD RID: 4557 RVA: 0x00003654 File Offset: 0x00002654
		public void VisibleStateChange(CustomTaskPane A_1)
		{
			if (this.m_VisibleStateChangeDelegate != null)
			{
				this.m_VisibleStateChangeDelegate(A_1);
				return;
			}
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x00003684 File Offset: 0x00002684
		public void DockPositionStateChange(CustomTaskPane A_1)
		{
			if (this.m_DockPositionStateChangeDelegate != null)
			{
				this.m_DockPositionStateChangeDelegate(A_1);
				return;
			}
		}

		// Token: 0x060011CF RID: 4559 RVA: 0x000036B4 File Offset: 0x000026B4
		internal _CustomTaskPaneEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_VisibleStateChangeDelegate = null;
			this.m_DockPositionStateChangeDelegate = null;
		}

		// Token: 0x04000B76 RID: 2934
		public _CustomTaskPaneEvents_VisibleStateChangeEventHandler m_VisibleStateChangeDelegate;

		// Token: 0x04000B77 RID: 2935
		public _CustomTaskPaneEvents_DockPositionStateChangeEventHandler m_DockPositionStateChangeDelegate;

		// Token: 0x04000B78 RID: 2936
		public int m_dwCookie;
	}
}
