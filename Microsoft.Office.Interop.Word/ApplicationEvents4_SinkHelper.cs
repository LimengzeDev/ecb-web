using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200027B RID: 635
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class ApplicationEvents4_SinkHelper : ApplicationEvents4
	{
		// Token: 0x06001C99 RID: 7321 RVA: 0x00006F70 File Offset: 0x00005F70
		public void EPostageInsertEx(Document A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, string A_8, string A_9, bool A_10, ref bool A_11)
		{
			if (this.m_EPostageInsertExDelegate != null)
			{
				this.m_EPostageInsertExDelegate(A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_9, A_10, ref A_11);
				return;
			}
		}

		// Token: 0x06001C9A RID: 7322 RVA: 0x00006FC8 File Offset: 0x00005FC8
		public void DocumentSync(Document A_1, MsoSyncEventType A_2)
		{
			if (this.m_DocumentSyncDelegate != null)
			{
				this.m_DocumentSyncDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x00006FFC File Offset: 0x00005FFC
		public void XMLValidationError(XMLNode A_1)
		{
			if (this.m_XMLValidationErrorDelegate != null)
			{
				this.m_XMLValidationErrorDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001C9C RID: 7324 RVA: 0x0000702C File Offset: 0x0000602C
		public void XMLSelectionChange(Selection A_1, XMLNode A_2, XMLNode A_3, ref int A_4)
		{
			if (this.m_XMLSelectionChangeDelegate != null)
			{
				this.m_XMLSelectionChangeDelegate(A_1, A_2, A_3, ref A_4);
				return;
			}
		}

		// Token: 0x06001C9D RID: 7325 RVA: 0x00007068 File Offset: 0x00006068
		public void WindowSize(Document A_1, Window A_2)
		{
			if (this.m_WindowSizeDelegate != null)
			{
				this.m_WindowSizeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x0000709C File Offset: 0x0000609C
		public void MailMergeWizardStateChange(Document A_1, ref int A_2, ref int A_3, ref bool A_4)
		{
			if (this.m_MailMergeWizardStateChangeDelegate != null)
			{
				this.m_MailMergeWizardStateChangeDelegate(A_1, ref A_2, ref A_3, ref A_4);
				return;
			}
		}

		// Token: 0x06001C9F RID: 7327 RVA: 0x000070D8 File Offset: 0x000060D8
		public void MailMergeWizardSendToCustom(Document A_1)
		{
			if (this.m_MailMergeWizardSendToCustomDelegate != null)
			{
				this.m_MailMergeWizardSendToCustomDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001CA0 RID: 7328 RVA: 0x00007108 File Offset: 0x00006108
		public void MailMergeDataSourceValidate(Document A_1, ref bool A_2)
		{
			if (this.m_MailMergeDataSourceValidateDelegate != null)
			{
				this.m_MailMergeDataSourceValidateDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06001CA1 RID: 7329 RVA: 0x0000713C File Offset: 0x0000613C
		public void MailMergeDataSourceLoad(Document A_1)
		{
			if (this.m_MailMergeDataSourceLoadDelegate != null)
			{
				this.m_MailMergeDataSourceLoadDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001CA2 RID: 7330 RVA: 0x0000716C File Offset: 0x0000616C
		public void MailMergeBeforeRecordMerge(Document A_1, ref bool A_2)
		{
			if (this.m_MailMergeBeforeRecordMergeDelegate != null)
			{
				this.m_MailMergeBeforeRecordMergeDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06001CA3 RID: 7331 RVA: 0x000071A0 File Offset: 0x000061A0
		public void MailMergeBeforeMerge(Document A_1, int A_2, int A_3, ref bool A_4)
		{
			if (this.m_MailMergeBeforeMergeDelegate != null)
			{
				this.m_MailMergeBeforeMergeDelegate(A_1, A_2, A_3, ref A_4);
				return;
			}
		}

		// Token: 0x06001CA4 RID: 7332 RVA: 0x000071DC File Offset: 0x000061DC
		public void MailMergeAfterRecordMerge(Document A_1)
		{
			if (this.m_MailMergeAfterRecordMergeDelegate != null)
			{
				this.m_MailMergeAfterRecordMergeDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001CA5 RID: 7333 RVA: 0x0000720C File Offset: 0x0000620C
		public void MailMergeAfterMerge(Document A_1, Document A_2)
		{
			if (this.m_MailMergeAfterMergeDelegate != null)
			{
				this.m_MailMergeAfterMergeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06001CA6 RID: 7334 RVA: 0x00007240 File Offset: 0x00006240
		public void EPostageInsert(Document A_1)
		{
			if (this.m_EPostageInsertDelegate != null)
			{
				this.m_EPostageInsertDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001CA7 RID: 7335 RVA: 0x00007270 File Offset: 0x00006270
		public void EPostagePropertyDialog(Document A_1)
		{
			if (this.m_EPostagePropertyDialogDelegate != null)
			{
				this.m_EPostagePropertyDialogDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001CA8 RID: 7336 RVA: 0x000072A0 File Offset: 0x000062A0
		public void WindowBeforeDoubleClick(Selection A_1, ref bool A_2)
		{
			if (this.m_WindowBeforeDoubleClickDelegate != null)
			{
				this.m_WindowBeforeDoubleClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06001CA9 RID: 7337 RVA: 0x000072D4 File Offset: 0x000062D4
		public void WindowBeforeRightClick(Selection A_1, ref bool A_2)
		{
			if (this.m_WindowBeforeRightClickDelegate != null)
			{
				this.m_WindowBeforeRightClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x00007308 File Offset: 0x00006308
		public void WindowSelectionChange(Selection A_1)
		{
			if (this.m_WindowSelectionChangeDelegate != null)
			{
				this.m_WindowSelectionChangeDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x00007338 File Offset: 0x00006338
		public void WindowDeactivate(Document A_1, Window A_2)
		{
			if (this.m_WindowDeactivateDelegate != null)
			{
				this.m_WindowDeactivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06001CAC RID: 7340 RVA: 0x0000736C File Offset: 0x0000636C
		public void WindowActivate(Document A_1, Window A_2)
		{
			if (this.m_WindowActivateDelegate != null)
			{
				this.m_WindowActivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06001CAD RID: 7341 RVA: 0x000073A0 File Offset: 0x000063A0
		public void NewDocument(Document A_1)
		{
			if (this.m_NewDocumentDelegate != null)
			{
				this.m_NewDocumentDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001CAE RID: 7342 RVA: 0x000073D0 File Offset: 0x000063D0
		public void DocumentBeforeSave(Document A_1, ref bool A_2, ref bool A_3)
		{
			if (this.m_DocumentBeforeSaveDelegate != null)
			{
				this.m_DocumentBeforeSaveDelegate(A_1, ref A_2, ref A_3);
				return;
			}
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x00007408 File Offset: 0x00006408
		public void DocumentBeforePrint(Document A_1, ref bool A_2)
		{
			if (this.m_DocumentBeforePrintDelegate != null)
			{
				this.m_DocumentBeforePrintDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06001CB0 RID: 7344 RVA: 0x0000743C File Offset: 0x0000643C
		public void DocumentBeforeClose(Document A_1, ref bool A_2)
		{
			if (this.m_DocumentBeforeCloseDelegate != null)
			{
				this.m_DocumentBeforeCloseDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x00007470 File Offset: 0x00006470
		public void DocumentOpen(Document A_1)
		{
			if (this.m_DocumentOpenDelegate != null)
			{
				this.m_DocumentOpenDelegate(A_1);
				return;
			}
		}

		// Token: 0x06001CB2 RID: 7346 RVA: 0x000074A0 File Offset: 0x000064A0
		public void DocumentChange()
		{
			if (this.m_DocumentChangeDelegate != null)
			{
				this.m_DocumentChangeDelegate();
				return;
			}
		}

		// Token: 0x06001CB3 RID: 7347 RVA: 0x000074CC File Offset: 0x000064CC
		public void Quit()
		{
			if (this.m_QuitDelegate != null)
			{
				this.m_QuitDelegate();
				return;
			}
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x000074F8 File Offset: 0x000064F8
		public void Startup()
		{
			if (this.m_StartupDelegate != null)
			{
				this.m_StartupDelegate();
				return;
			}
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x00007524 File Offset: 0x00006524
		internal ApplicationEvents4_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_EPostageInsertExDelegate = null;
			this.m_DocumentSyncDelegate = null;
			this.m_XMLValidationErrorDelegate = null;
			this.m_XMLSelectionChangeDelegate = null;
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

		// Token: 0x04000C19 RID: 3097
		public ApplicationEvents4_EPostageInsertExEventHandler m_EPostageInsertExDelegate;

		// Token: 0x04000C1A RID: 3098
		public ApplicationEvents4_DocumentSyncEventHandler m_DocumentSyncDelegate;

		// Token: 0x04000C1B RID: 3099
		public ApplicationEvents4_XMLValidationErrorEventHandler m_XMLValidationErrorDelegate;

		// Token: 0x04000C1C RID: 3100
		public ApplicationEvents4_XMLSelectionChangeEventHandler m_XMLSelectionChangeDelegate;

		// Token: 0x04000C1D RID: 3101
		public ApplicationEvents4_WindowSizeEventHandler m_WindowSizeDelegate;

		// Token: 0x04000C1E RID: 3102
		public ApplicationEvents4_MailMergeWizardStateChangeEventHandler m_MailMergeWizardStateChangeDelegate;

		// Token: 0x04000C1F RID: 3103
		public ApplicationEvents4_MailMergeWizardSendToCustomEventHandler m_MailMergeWizardSendToCustomDelegate;

		// Token: 0x04000C20 RID: 3104
		public ApplicationEvents4_MailMergeDataSourceValidateEventHandler m_MailMergeDataSourceValidateDelegate;

		// Token: 0x04000C21 RID: 3105
		public ApplicationEvents4_MailMergeDataSourceLoadEventHandler m_MailMergeDataSourceLoadDelegate;

		// Token: 0x04000C22 RID: 3106
		public ApplicationEvents4_MailMergeBeforeRecordMergeEventHandler m_MailMergeBeforeRecordMergeDelegate;

		// Token: 0x04000C23 RID: 3107
		public ApplicationEvents4_MailMergeBeforeMergeEventHandler m_MailMergeBeforeMergeDelegate;

		// Token: 0x04000C24 RID: 3108
		public ApplicationEvents4_MailMergeAfterRecordMergeEventHandler m_MailMergeAfterRecordMergeDelegate;

		// Token: 0x04000C25 RID: 3109
		public ApplicationEvents4_MailMergeAfterMergeEventHandler m_MailMergeAfterMergeDelegate;

		// Token: 0x04000C26 RID: 3110
		public ApplicationEvents4_EPostageInsertEventHandler m_EPostageInsertDelegate;

		// Token: 0x04000C27 RID: 3111
		public ApplicationEvents4_EPostagePropertyDialogEventHandler m_EPostagePropertyDialogDelegate;

		// Token: 0x04000C28 RID: 3112
		public ApplicationEvents4_WindowBeforeDoubleClickEventHandler m_WindowBeforeDoubleClickDelegate;

		// Token: 0x04000C29 RID: 3113
		public ApplicationEvents4_WindowBeforeRightClickEventHandler m_WindowBeforeRightClickDelegate;

		// Token: 0x04000C2A RID: 3114
		public ApplicationEvents4_WindowSelectionChangeEventHandler m_WindowSelectionChangeDelegate;

		// Token: 0x04000C2B RID: 3115
		public ApplicationEvents4_WindowDeactivateEventHandler m_WindowDeactivateDelegate;

		// Token: 0x04000C2C RID: 3116
		public ApplicationEvents4_WindowActivateEventHandler m_WindowActivateDelegate;

		// Token: 0x04000C2D RID: 3117
		public ApplicationEvents4_NewDocumentEventHandler m_NewDocumentDelegate;

		// Token: 0x04000C2E RID: 3118
		public ApplicationEvents4_DocumentBeforeSaveEventHandler m_DocumentBeforeSaveDelegate;

		// Token: 0x04000C2F RID: 3119
		public ApplicationEvents4_DocumentBeforePrintEventHandler m_DocumentBeforePrintDelegate;

		// Token: 0x04000C30 RID: 3120
		public ApplicationEvents4_DocumentBeforeCloseEventHandler m_DocumentBeforeCloseDelegate;

		// Token: 0x04000C31 RID: 3121
		public ApplicationEvents4_DocumentOpenEventHandler m_DocumentOpenDelegate;

		// Token: 0x04000C32 RID: 3122
		public ApplicationEvents4_DocumentChangeEventHandler m_DocumentChangeDelegate;

		// Token: 0x04000C33 RID: 3123
		public ApplicationEvents4_QuitEventHandler m_QuitDelegate;

		// Token: 0x04000C34 RID: 3124
		public ApplicationEvents4_StartupEventHandler m_StartupDelegate;

		// Token: 0x04000C35 RID: 3125
		public int m_dwCookie;
	}
}
