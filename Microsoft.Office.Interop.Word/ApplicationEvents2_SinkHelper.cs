using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000279 RID: 633
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class ApplicationEvents2_SinkHelper : ApplicationEvents2
	{
		// Token: 0x06001C6D RID: 7277 RVA: 0x000055D4 File Offset: 0x000045D4
		public void WindowBeforeDoubleClick(Selection A_1, ref bool A_2)
		{
			if (this.m_WindowBeforeDoubleClickDelegate != null)
			{
				this.m_WindowBeforeDoubleClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x00005608 File Offset: 0x00004608
		public void WindowBeforeRightClick(Selection A_1, ref bool A_2)
		{
			if (this.m_WindowBeforeRightClickDelegate != null)
			{
				this.m_WindowBeforeRightClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x0000563C File Offset: 0x0000463C
		public void WindowSelectionChange(Selection A_1)
		{
			if (this.m_WindowSelectionChangeDelegate != null)
			{
				this.m_WindowSelectionChangeDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x0000566C File Offset: 0x0000466C
		public void WindowDeactivate(Document A_1, Window A_2)
		{
			if (this.m_WindowDeactivateDelegate != null)
			{
				this.m_WindowDeactivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x000056A0 File Offset: 0x000046A0
		public void WindowActivate(Document A_1, Window A_2)
		{
			if (this.m_WindowActivateDelegate != null)
			{
				this.m_WindowActivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x000056D4 File Offset: 0x000046D4
		public void NewDocument(Document A_1)
		{
			if (this.m_NewDocumentDelegate != null)
			{
				this.m_NewDocumentDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x00005704 File Offset: 0x00004704
		public void DocumentBeforeSave(Document A_1, ref bool A_2, ref bool A_3)
		{
			if (this.m_DocumentBeforeSaveDelegate != null)
			{
				this.m_DocumentBeforeSaveDelegate(A_1, ref A_2, ref A_3);
				return;
			}
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x0000573C File Offset: 0x0000473C
		public void DocumentBeforePrint(Document A_1, ref bool A_2)
		{
			if (this.m_DocumentBeforePrintDelegate != null)
			{
				this.m_DocumentBeforePrintDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x00005770 File Offset: 0x00004770
		public void DocumentBeforeClose(Document A_1, ref bool A_2)
		{
			if (this.m_DocumentBeforeCloseDelegate != null)
			{
				this.m_DocumentBeforeCloseDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x000057A4 File Offset: 0x000047A4
		public void DocumentOpen(Document A_1)
		{
			if (this.m_DocumentOpenDelegate != null)
			{
				this.m_DocumentOpenDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x000057D4 File Offset: 0x000047D4
		public void DocumentChange()
		{
			if (this.m_DocumentChangeDelegate != null)
			{
				this.m_DocumentChangeDelegate();
				return;
			}
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x00005800 File Offset: 0x00004800
		public void Quit()
		{
			if (this.m_QuitDelegate != null)
			{
				this.m_QuitDelegate();
				return;
			}
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x0000582C File Offset: 0x0000482C
		public void Startup()
		{
			if (this.m_StartupDelegate != null)
			{
				this.m_StartupDelegate();
				return;
			}
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x00005858 File Offset: 0x00004858
		internal ApplicationEvents2_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_WindowBeforeDoubleClickDelegate = null;
			this.m_WindowBeforeRightClickDelegate = null;
			this.m_WindowSelectionChangeDelegate = null;
			this.m_WindowDeactivateDelegate = null;
			this.m_WindowActivateDelegate = null;
			this.m_NewDocumentDelegate = null;
			this.m_DocumentBeforeSaveDelegate = null;
			this.m_DocumentBeforePrintDelegate = null;
			this.m_DocumentBeforeCloseDelegate = null;
			this.m_DocumentOpenDelegate = null;
			this.m_DocumentChangeDelegate = null;
			this.m_QuitDelegate = null;
			this.m_StartupDelegate = null;
		}

		// Token: 0x04000C08 RID: 3080
		public ApplicationEvents2_WindowBeforeDoubleClickEventHandler m_WindowBeforeDoubleClickDelegate;

		// Token: 0x04000C09 RID: 3081
		public ApplicationEvents2_WindowBeforeRightClickEventHandler m_WindowBeforeRightClickDelegate;

		// Token: 0x04000C0A RID: 3082
		public ApplicationEvents2_WindowSelectionChangeEventHandler m_WindowSelectionChangeDelegate;

		// Token: 0x04000C0B RID: 3083
		public ApplicationEvents2_WindowDeactivateEventHandler m_WindowDeactivateDelegate;

		// Token: 0x04000C0C RID: 3084
		public ApplicationEvents2_WindowActivateEventHandler m_WindowActivateDelegate;

		// Token: 0x04000C0D RID: 3085
		public ApplicationEvents2_NewDocumentEventHandler m_NewDocumentDelegate;

		// Token: 0x04000C0E RID: 3086
		public ApplicationEvents2_DocumentBeforeSaveEventHandler m_DocumentBeforeSaveDelegate;

		// Token: 0x04000C0F RID: 3087
		public ApplicationEvents2_DocumentBeforePrintEventHandler m_DocumentBeforePrintDelegate;

		// Token: 0x04000C10 RID: 3088
		public ApplicationEvents2_DocumentBeforeCloseEventHandler m_DocumentBeforeCloseDelegate;

		// Token: 0x04000C11 RID: 3089
		public ApplicationEvents2_DocumentOpenEventHandler m_DocumentOpenDelegate;

		// Token: 0x04000C12 RID: 3090
		public ApplicationEvents2_DocumentChangeEventHandler m_DocumentChangeDelegate;

		// Token: 0x04000C13 RID: 3091
		public ApplicationEvents2_QuitEventHandler m_QuitDelegate;

		// Token: 0x04000C14 RID: 3092
		public ApplicationEvents2_StartupEventHandler m_StartupDelegate;

		// Token: 0x04000C15 RID: 3093
		public int m_dwCookie;
	}
}
