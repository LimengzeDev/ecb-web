using System;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x02000018 RID: 24
	[ClassInterface(ClassInterfaceType.None)]
	internal sealed class FontEvents_SinkHelper : FontEvents
	{
		// Token: 0x0600009E RID: 158 RVA: 0x000020F0 File Offset: 0x000002F0
		public void FontChanged(string A_1)
		{
			if (this.m_FontChangedDelegate != null)
			{
				this.m_FontChangedDelegate(A_1);
				return;
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00002120 File Offset: 0x00000320
		internal FontEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_FontChangedDelegate = null;
		}

		// Token: 0x0400001B RID: 27
		public FontEvents_FontChangedEventHandler m_FontChangedDelegate;

		// Token: 0x0400001C RID: 28
		public int m_dwCookie;
	}
}
