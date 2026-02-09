using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001A8 RID: 424
	[ComVisible(false)]
	[ComEventInterface(typeof(ApplicationEvents4\u0000), typeof(ApplicationEvents4_EventProvider\u0000))]
	[TypeLibType(16)]
	public interface ApplicationEvents4_Event
	{
		// Token: 0x14000067 RID: 103
		// (add) Token: 0x0600159C RID: 5532
		// (remove) Token: 0x0600159D RID: 5533
		event ApplicationEvents4_StartupEventHandler Startup;

		// Token: 0x14000068 RID: 104
		// (add) Token: 0x0600159E RID: 5534
		// (remove) Token: 0x0600159F RID: 5535
		event ApplicationEvents4_QuitEventHandler Quit;

		// Token: 0x14000069 RID: 105
		// (add) Token: 0x060015A0 RID: 5536
		// (remove) Token: 0x060015A1 RID: 5537
		event ApplicationEvents4_DocumentChangeEventHandler DocumentChange;

		// Token: 0x1400006A RID: 106
		// (add) Token: 0x060015A2 RID: 5538
		// (remove) Token: 0x060015A3 RID: 5539
		event ApplicationEvents4_DocumentOpenEventHandler DocumentOpen;

		// Token: 0x1400006B RID: 107
		// (add) Token: 0x060015A4 RID: 5540
		// (remove) Token: 0x060015A5 RID: 5541
		event ApplicationEvents4_DocumentBeforeCloseEventHandler DocumentBeforeClose;

		// Token: 0x1400006C RID: 108
		// (add) Token: 0x060015A6 RID: 5542
		// (remove) Token: 0x060015A7 RID: 5543
		event ApplicationEvents4_DocumentBeforePrintEventHandler DocumentBeforePrint;

		// Token: 0x1400006D RID: 109
		// (add) Token: 0x060015A8 RID: 5544
		// (remove) Token: 0x060015A9 RID: 5545
		event ApplicationEvents4_DocumentBeforeSaveEventHandler DocumentBeforeSave;

		// Token: 0x1400006E RID: 110
		// (add) Token: 0x060015AA RID: 5546
		// (remove) Token: 0x060015AB RID: 5547
		event ApplicationEvents4_NewDocumentEventHandler NewDocument;

		// Token: 0x1400006F RID: 111
		// (add) Token: 0x060015AC RID: 5548
		// (remove) Token: 0x060015AD RID: 5549
		event ApplicationEvents4_WindowActivateEventHandler WindowActivate;

		// Token: 0x14000070 RID: 112
		// (add) Token: 0x060015AE RID: 5550
		// (remove) Token: 0x060015AF RID: 5551
		event ApplicationEvents4_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x14000071 RID: 113
		// (add) Token: 0x060015B0 RID: 5552
		// (remove) Token: 0x060015B1 RID: 5553
		event ApplicationEvents4_WindowSelectionChangeEventHandler WindowSelectionChange;

		// Token: 0x14000072 RID: 114
		// (add) Token: 0x060015B2 RID: 5554
		// (remove) Token: 0x060015B3 RID: 5555
		event ApplicationEvents4_WindowBeforeRightClickEventHandler WindowBeforeRightClick;

		// Token: 0x14000073 RID: 115
		// (add) Token: 0x060015B4 RID: 5556
		// (remove) Token: 0x060015B5 RID: 5557
		event ApplicationEvents4_WindowBeforeDoubleClickEventHandler WindowBeforeDoubleClick;

		// Token: 0x14000074 RID: 116
		// (add) Token: 0x060015B6 RID: 5558
		// (remove) Token: 0x060015B7 RID: 5559
		event ApplicationEvents4_EPostagePropertyDialogEventHandler EPostagePropertyDialog;

		// Token: 0x14000075 RID: 117
		// (add) Token: 0x060015B8 RID: 5560
		// (remove) Token: 0x060015B9 RID: 5561
		event ApplicationEvents4_EPostageInsertEventHandler EPostageInsert;

		// Token: 0x14000076 RID: 118
		// (add) Token: 0x060015BA RID: 5562
		// (remove) Token: 0x060015BB RID: 5563
		event ApplicationEvents4_MailMergeAfterMergeEventHandler MailMergeAfterMerge;

		// Token: 0x14000077 RID: 119
		// (add) Token: 0x060015BC RID: 5564
		// (remove) Token: 0x060015BD RID: 5565
		event ApplicationEvents4_MailMergeAfterRecordMergeEventHandler MailMergeAfterRecordMerge;

		// Token: 0x14000078 RID: 120
		// (add) Token: 0x060015BE RID: 5566
		// (remove) Token: 0x060015BF RID: 5567
		event ApplicationEvents4_MailMergeBeforeMergeEventHandler MailMergeBeforeMerge;

		// Token: 0x14000079 RID: 121
		// (add) Token: 0x060015C0 RID: 5568
		// (remove) Token: 0x060015C1 RID: 5569
		event ApplicationEvents4_MailMergeBeforeRecordMergeEventHandler MailMergeBeforeRecordMerge;

		// Token: 0x1400007A RID: 122
		// (add) Token: 0x060015C2 RID: 5570
		// (remove) Token: 0x060015C3 RID: 5571
		event ApplicationEvents4_MailMergeDataSourceLoadEventHandler MailMergeDataSourceLoad;

		// Token: 0x1400007B RID: 123
		// (add) Token: 0x060015C4 RID: 5572
		// (remove) Token: 0x060015C5 RID: 5573
		event ApplicationEvents4_MailMergeDataSourceValidateEventHandler MailMergeDataSourceValidate;

		// Token: 0x1400007C RID: 124
		// (add) Token: 0x060015C6 RID: 5574
		// (remove) Token: 0x060015C7 RID: 5575
		event ApplicationEvents4_MailMergeWizardSendToCustomEventHandler MailMergeWizardSendToCustom;

		// Token: 0x1400007D RID: 125
		// (add) Token: 0x060015C8 RID: 5576
		// (remove) Token: 0x060015C9 RID: 5577
		event ApplicationEvents4_MailMergeWizardStateChangeEventHandler MailMergeWizardStateChange;

		// Token: 0x1400007E RID: 126
		// (add) Token: 0x060015CA RID: 5578
		// (remove) Token: 0x060015CB RID: 5579
		event ApplicationEvents4_WindowSizeEventHandler WindowSize;

		// Token: 0x1400007F RID: 127
		// (add) Token: 0x060015CC RID: 5580
		// (remove) Token: 0x060015CD RID: 5581
		event ApplicationEvents4_XMLSelectionChangeEventHandler XMLSelectionChange;

		// Token: 0x14000080 RID: 128
		// (add) Token: 0x060015CE RID: 5582
		// (remove) Token: 0x060015CF RID: 5583
		event ApplicationEvents4_XMLValidationErrorEventHandler XMLValidationError;

		// Token: 0x14000081 RID: 129
		// (add) Token: 0x060015D0 RID: 5584
		// (remove) Token: 0x060015D1 RID: 5585
		event ApplicationEvents4_DocumentSyncEventHandler DocumentSync;

		// Token: 0x14000082 RID: 130
		// (add) Token: 0x060015D2 RID: 5586
		// (remove) Token: 0x060015D3 RID: 5587
		event ApplicationEvents4_EPostageInsertExEventHandler EPostageInsertEx;
	}
}
