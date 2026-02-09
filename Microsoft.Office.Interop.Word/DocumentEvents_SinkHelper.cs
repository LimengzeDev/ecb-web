using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200027F RID: 639
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class DocumentEvents_SinkHelper : DocumentEvents
	{
		// Token: 0x06001D09 RID: 7433 RVA: 0x0000B140 File Offset: 0x0000A140
		public void Close()
		{
			if (this.m_CloseDelegate != null)
			{
				this.m_CloseDelegate();
				return;
			}
		}

		// Token: 0x06001D0A RID: 7434 RVA: 0x0000B16C File Offset: 0x0000A16C
		public void Open()
		{
			if (this.m_OpenDelegate != null)
			{
				this.m_OpenDelegate();
				return;
			}
		}

		// Token: 0x06001D0B RID: 7435 RVA: 0x0000B198 File Offset: 0x0000A198
		public void New()
		{
			if (this.m_NewDelegate != null)
			{
				this.m_NewDelegate();
				return;
			}
		}

		// Token: 0x06001D0C RID: 7436 RVA: 0x0000B1C4 File Offset: 0x0000A1C4
		internal DocumentEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_CloseDelegate = null;
			this.m_OpenDelegate = null;
			this.m_NewDelegate = null;
		}

		// Token: 0x04000C43 RID: 3139
		public DocumentEvents_CloseEventHandler m_CloseDelegate;

		// Token: 0x04000C44 RID: 3140
		public DocumentEvents_OpenEventHandler m_OpenDelegate;

		// Token: 0x04000C45 RID: 3141
		public DocumentEvents_NewEventHandler m_NewDelegate;

		// Token: 0x04000C46 RID: 3142
		public int m_dwCookie;
	}
}
