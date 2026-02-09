using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200031B RID: 795
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class OLEObjectEvents_SinkHelper : OLEObjectEvents
	{
		// Token: 0x06003FCC RID: 16332 RVA: 0x0000BD68 File Offset: 0x0000AD68
		public void LostFocus()
		{
			if (this.m_LostFocusDelegate != null)
			{
				this.m_LostFocusDelegate();
				return;
			}
		}

		// Token: 0x06003FCD RID: 16333 RVA: 0x0000BD94 File Offset: 0x0000AD94
		public void GotFocus()
		{
			if (this.m_GotFocusDelegate != null)
			{
				this.m_GotFocusDelegate();
				return;
			}
		}

		// Token: 0x06003FCE RID: 16334 RVA: 0x0000BDC0 File Offset: 0x0000ADC0
		internal OLEObjectEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_LostFocusDelegate = null;
			this.m_GotFocusDelegate = null;
		}

		// Token: 0x04000731 RID: 1841
		public OLEObjectEvents_LostFocusEventHandler m_LostFocusDelegate;

		// Token: 0x04000732 RID: 1842
		public OLEObjectEvents_GotFocusEventHandler m_GotFocusDelegate;

		// Token: 0x04000733 RID: 1843
		public int m_dwCookie;
	}
}
