using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200027D RID: 637
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class DocumentEvents2_SinkHelper : DocumentEvents2
	{
		// Token: 0x06001CF2 RID: 7410 RVA: 0x0000A440 File Offset: 0x00009440
		public void XMLBeforeDelete(Range A_1, XMLNode A_2, bool A_3)
		{
			if (this.m_XMLBeforeDeleteDelegate != null)
			{
				this.m_XMLBeforeDeleteDelegate(A_1, A_2, A_3);
				return;
			}
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x0000A478 File Offset: 0x00009478
		public void XMLAfterInsert(XMLNode A_1, bool A_2)
		{
			if (this.m_XMLAfterInsertDelegate != null)
			{
				this.m_XMLAfterInsertDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x0000A4AC File Offset: 0x000094AC
		public void Sync(MsoSyncEventType A_1)
		{
			if (this.m_SyncDelegate != null)
			{
				this.m_SyncDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x0000A4DC File Offset: 0x000094DC
		public void Close()
		{
			if (this.m_CloseDelegate != null)
			{
				this.m_CloseDelegate();
				return;
			}
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x0000A508 File Offset: 0x00009508
		public void Open()
		{
			if (this.m_OpenDelegate != null)
			{
				this.m_OpenDelegate();
				return;
			}
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x0000A534 File Offset: 0x00009534
		public void New()
		{
			if (this.m_NewDelegate != null)
			{
				this.m_NewDelegate();
				return;
			}
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x0000A560 File Offset: 0x00009560
		internal DocumentEvents2_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_XMLBeforeDeleteDelegate = null;
			this.m_XMLAfterInsertDelegate = null;
			this.m_SyncDelegate = null;
			this.m_CloseDelegate = null;
			this.m_OpenDelegate = null;
			this.m_NewDelegate = null;
		}

		// Token: 0x04000C39 RID: 3129
		public DocumentEvents2_XMLBeforeDeleteEventHandler m_XMLBeforeDeleteDelegate;

		// Token: 0x04000C3A RID: 3130
		public DocumentEvents2_XMLAfterInsertEventHandler m_XMLAfterInsertDelegate;

		// Token: 0x04000C3B RID: 3131
		public DocumentEvents2_SyncEventHandler m_SyncDelegate;

		// Token: 0x04000C3C RID: 3132
		public DocumentEvents2_CloseEventHandler m_CloseDelegate;

		// Token: 0x04000C3D RID: 3133
		public DocumentEvents2_OpenEventHandler m_OpenDelegate;

		// Token: 0x04000C3E RID: 3134
		public DocumentEvents2_NewEventHandler m_NewDelegate;

		// Token: 0x04000C3F RID: 3135
		public int m_dwCookie;
	}
}
