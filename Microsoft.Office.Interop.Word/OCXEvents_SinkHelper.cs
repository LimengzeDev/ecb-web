using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000273 RID: 627
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class OCXEvents_SinkHelper : OCXEvents
	{
		// Token: 0x06001C10 RID: 7184 RVA: 0x00002050 File Offset: 0x00001050
		public void LostFocus()
		{
			if (this.m_LostFocusDelegate != null)
			{
				this.m_LostFocusDelegate();
				return;
			}
		}

		// Token: 0x06001C11 RID: 7185 RVA: 0x0000207C File Offset: 0x0000107C
		public void GotFocus()
		{
			if (this.m_GotFocusDelegate != null)
			{
				this.m_GotFocusDelegate();
				return;
			}
		}

		// Token: 0x06001C12 RID: 7186 RVA: 0x000020A8 File Offset: 0x000010A8
		internal OCXEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_LostFocusDelegate = null;
			this.m_GotFocusDelegate = null;
		}

		// Token: 0x04000BE2 RID: 3042
		public OCXEvents_LostFocusEventHandler m_LostFocusDelegate;

		// Token: 0x04000BE3 RID: 3043
		public OCXEvents_GotFocusEventHandler m_GotFocusDelegate;

		// Token: 0x04000BE4 RID: 3044
		public int m_dwCookie;
	}
}
