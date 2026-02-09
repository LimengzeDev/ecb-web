using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000277 RID: 631
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class ApplicationEvents3_SinkHelper : ApplicationEvents3
	{
		// Token: 0x06001C20 RID: 7200 RVA: 0x00002864 File Offset: 0x00001864
		public void WindowSize(Document A_1, Window A_2)
		{
			if (this.m_WindowSizeDelegate != null)
			{
				this.m_WindowSizeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06001C21 RID: 7201 RVA: 0x00002898 File Offset: 0x00001898
		public void MailMergeWizardStateChange(Document A_1, ref int A_2, ref int A_3, ref bool A_4)
		{
			if (this.m_MailMergeWizardStateChangeDelegate != null)
			{
				this.m_MailMergeWizardStateChangeDelegate(A_1, ref A_2, ref A_3, ref A_4);
				return;
			}
		}

		// Token: 0x06001C22 RID: 7202 RVA: 0x000028D4 File Offset: 0x000018D4
		public void MailMergeWizardSendToCustom(Document A_1)
		{
			if (this.m_MailMergeWizardSendToCustomDelegate != null)
			{
				this.m_MailMergeWizardSendToCustomDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001C23 RID: 7203 RVA: 0x00002904 File Offset: 0x00001904
		public void MailMergeDataSourceValidate(Document A_1, ref bool A_2)
		{
			if (this.m_MailMergeDataSourceValidateDelegate != null)
			{
				this.m_MailMergeDataSourceValidateDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x00002938 File Offset: 0x00001938
		public void MailMergeDataSourceLoad(Document A_1)
		{
			if (this.m_MailMergeDataSourceLoadDelegate != null)
			{
				this.m_MailMergeDataSourceLoadDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x00002968 File Offset: 0x00001968
		public void MailMergeBeforeRecordMerge(Document A_1, ref bool A_2)
		{
			if (this.m_MailMergeBeforeRecordMergeDelegate != null)
			{
				this.m_MailMergeBeforeRecordMergeDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x0000299C File Offset: 0x0000199C
		public void MailMergeBeforeMerge(Document A_1, int A_2, int A_3, ref bool A_4)
		{
			if (this.m_MailMergeBeforeMergeDelegate != null)
			{
				this.m_MailMergeBeforeMergeDelegate(A_1, A_2, A_3, ref A_4);
				return;
			}
		}

		// Token: 0x06001C27 RID: 7207 RVA: 0x000029D8 File Offset: 0x000019D8
		public void MailMergeAfterRecordMerge(Document A_1)
		{
			if (this.m_MailMergeAfterRecordMergeDelegate != null)
			{
				this.m_MailMergeAfterRecordMergeDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001C28 RID: 7208 RVA: 0x00002A08 File Offset: 0x00001A08
		public void MailMergeAfterMerge(Document A_1, Document A_2)
		{
			if (this.m_MailMergeAfterMergeDelegate != null)
			{
				this.m_MailMergeAfterMergeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x00002A3C File Offset: 0x00001A3C
		public void EPostageInsert(Document A_1)
		{
			if (this.m_EPostageInsertDelegate != null)
			{
				this.m_EPostageInsertDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x00002A6C File Offset: 0x00001A6C
		public void EPostagePropertyDialog(Document A_1)
		{
			if (this.m_EPostagePropertyDialogDelegate != null)
			{
				this.m_EPostagePropertyDialogDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001C2B RID: 7211 RVA: 0x00002A9C File Offset: 0x00001A9C
		public void WindowBeforeDoubleClick(Selection A_1, ref bool A_2)
		{
			if (this.m_WindowBeforeDoubleClickDelegate != null)
			{
				this.m_WindowBeforeDoubleClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x00002AD0 File Offset: 0x00001AD0
		public void WindowBeforeRightClick(Selection A_1, ref bool A_2)
		{
			if (this.m_WindowBeforeRightClickDelegate != null)
			{
				this.m_WindowBeforeRightClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x00002B04 File Offset: 0x00001B04
		public void WindowSelectionChange(Selection A_1)
		{
			if (this.m_WindowSelectionChangeDelegate != null)
			{
				this.m_WindowSelectionChangeDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001C2E RID: 7214 RVA: 0x00002B34 File Offset: 0x00001B34
		public void WindowDeactivate(Document A_1, Window A_2)
		{
			if (this.m_WindowDeactivateDelegate != null)
			{
				this.m_WindowDeactivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x00002B68 File Offset: 0x00001B68
		public void WindowActivate(Document A_1, Window A_2)
		{
			if (this.m_WindowActivateDelegate != null)
			{
				this.m_WindowActivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x00002B9C File Offset: 0x00001B9C
		public void NewDocument(Document A_1)
		{
			if (this.m_NewDocumentDelegate != null)
			{
				this.m_NewDocumentDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001C31 RID: 7217 RVA: 0x00002BCC File Offset: 0x00001BCC
		public void DocumentBeforeSave(Document A_1, ref bool A_2, ref bool A_3)
		{
			if (this.m_DocumentBeforeSaveDelegate != null)
			{
				this.m_DocumentBeforeSaveDelegate(A_1, ref A_2, ref A_3);
				return;
			}
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x00002C04 File Offset: 0x00001C04
		public void DocumentBeforePrint(Document A_1, ref bool A_2)
		{
			if (this.m_DocumentBeforePrintDelegate != null)
			{
				this.m_DocumentBeforePrintDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x00002C38 File Offset: 0x00001C38
		public void DocumentBeforeClose(Document A_1, ref bool A_2)
		{
			if (this.m_DocumentBeforeCloseDelegate != null)
			{
				this.m_DocumentBeforeCloseDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x00002C6C File Offset: 0x00001C6C
		public void DocumentOpen(Document A_1)
		{
			if (this.m_DocumentOpenDelegate != null)
			{
				this.m_DocumentOpenDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x00002C9C File Offset: 0x00001C9C
		public void DocumentChange()
		{
			if (this.m_DocumentChangeDelegate != null)
			{
				this.m_DocumentChangeDelegate();
				return;
			}
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x00002CC8 File Offset: 0x00001CC8
		public void Quit()
		{
			if (this.m_QuitDelegate != null)
			{
				this.m_QuitDelegate();
				return;
			}
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x00002CF4 File Offset: 0x00001CF4
		public void Startup()
		{
			if (this.m_StartupDelegate != null)
			{
				this.m_StartupDelegate();
				return;
			}
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x00002D20 File Offset: 0x00001D20
		internal ApplicationEvents3_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_WindowSizeDelegate = null;
			this.m_MailMergeWizardStateChangeDelegate = null;
			this.m_MailMergeWizardSendToCustomDelegate = null;
			this.m_MailMergeDataSourceValidateDelegate = null;
			this.m_MailMergeDataSourceLoadDelegate = null;
			this.m_MailMergeBeforeRecordMergeDelegate = null;
			this.m_MailMergeBeforeMergeDelegate = null;
			this.m_MailMergeAfterRecordMergeDelegate = null;
			this.m_MailMergeAfterMergeDelegate = null;
			this.m_EPostageInsertDelegate = null;
			this.m_EPostagePropertyDialogDelegate = null;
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

		// Token: 0x04000BEC RID: 3052
		public ApplicationEvents3_WindowSizeEventHandler m_WindowSizeDelegate;

		// Token: 0x04000BED RID: 3053
		public ApplicationEvents3_MailMergeWizardStateChangeEventHandler m_MailMergeWizardStateChangeDelegate;

		// Token: 0x04000BEE RID: 3054
		public ApplicationEvents3_MailMergeWizardSendToCustomEventHandler m_MailMergeWizardSendToCustomDelegate;

		// Token: 0x04000BEF RID: 3055
		public ApplicationEvents3_MailMergeDataSourceValidateEventHandler m_MailMergeDataSourceValidateDelegate;

		// Token: 0x04000BF0 RID: 3056
		public ApplicationEvents3_MailMergeDataSourceLoadEventHandler m_MailMergeDataSourceLoadDelegate;

		// Token: 0x04000BF1 RID: 3057
		public ApplicationEvents3_MailMergeBeforeRecordMergeEventHandler m_MailMergeBeforeRecordMergeDelegate;

		// Token: 0x04000BF2 RID: 3058
		public ApplicationEvents3_MailMergeBeforeMergeEventHandler m_MailMergeBeforeMergeDelegate;

		// Token: 0x04000BF3 RID: 3059
		public ApplicationEvents3_MailMergeAfterRecordMergeEventHandler m_MailMergeAfterRecordMergeDelegate;

		// Token: 0x04000BF4 RID: 3060
		public ApplicationEvents3_MailMergeAfterMergeEventHandler m_MailMergeAfterMergeDelegate;

		// Token: 0x04000BF5 RID: 3061
		public ApplicationEvents3_EPostageInsertEventHandler m_EPostageInsertDelegate;

		// Token: 0x04000BF6 RID: 3062
		public ApplicationEvents3_EPostagePropertyDialogEventHandler m_EPostagePropertyDialogDelegate;

		// Token: 0x04000BF7 RID: 3063
		public ApplicationEvents3_WindowBeforeDoubleClickEventHandler m_WindowBeforeDoubleClickDelegate;

		// Token: 0x04000BF8 RID: 3064
		public ApplicationEvents3_WindowBeforeRightClickEventHandler m_WindowBeforeRightClickDelegate;

		// Token: 0x04000BF9 RID: 3065
		public ApplicationEvents3_WindowSelectionChangeEventHandler m_WindowSelectionChangeDelegate;

		// Token: 0x04000BFA RID: 3066
		public ApplicationEvents3_WindowDeactivateEventHandler m_WindowDeactivateDelegate;

		// Token: 0x04000BFB RID: 3067
		public ApplicationEvents3_WindowActivateEventHandler m_WindowActivateDelegate;

		// Token: 0x04000BFC RID: 3068
		public ApplicationEvents3_NewDocumentEventHandler m_NewDocumentDelegate;

		// Token: 0x04000BFD RID: 3069
		public ApplicationEvents3_DocumentBeforeSaveEventHandler m_DocumentBeforeSaveDelegate;

		// Token: 0x04000BFE RID: 3070
		public ApplicationEvents3_DocumentBeforePrintEventHandler m_DocumentBeforePrintDelegate;

		// Token: 0x04000BFF RID: 3071
		public ApplicationEvents3_DocumentBeforeCloseEventHandler m_DocumentBeforeCloseDelegate;

		// Token: 0x04000C00 RID: 3072
		public ApplicationEvents3_DocumentOpenEventHandler m_DocumentOpenDelegate;

		// Token: 0x04000C01 RID: 3073
		public ApplicationEvents3_DocumentChangeEventHandler m_DocumentChangeDelegate;

		// Token: 0x04000C02 RID: 3074
		public ApplicationEvents3_QuitEventHandler m_QuitDelegate;

		// Token: 0x04000C03 RID: 3075
		public ApplicationEvents3_StartupEventHandler m_StartupDelegate;

		// Token: 0x04000C04 RID: 3076
		public int m_dwCookie;
	}
}
