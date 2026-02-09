using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200018F RID: 399
	[ComEventInterface(typeof(ApplicationEvents3\u0000), typeof(ApplicationEvents3_EventProvider\u0000))]
	[TypeLibType(16)]
	[ComVisible(false)]
	public interface ApplicationEvents3_Event
	{
		// Token: 0x1400004F RID: 79
		// (add) Token: 0x0600153C RID: 5436
		// (remove) Token: 0x0600153D RID: 5437
		event ApplicationEvents3_StartupEventHandler Startup;

		// Token: 0x14000050 RID: 80
		// (add) Token: 0x0600153E RID: 5438
		// (remove) Token: 0x0600153F RID: 5439
		event ApplicationEvents3_QuitEventHandler Quit;

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x06001540 RID: 5440
		// (remove) Token: 0x06001541 RID: 5441
		event ApplicationEvents3_DocumentChangeEventHandler DocumentChange;

		// Token: 0x14000052 RID: 82
		// (add) Token: 0x06001542 RID: 5442
		// (remove) Token: 0x06001543 RID: 5443
		event ApplicationEvents3_DocumentOpenEventHandler DocumentOpen;

		// Token: 0x14000053 RID: 83
		// (add) Token: 0x06001544 RID: 5444
		// (remove) Token: 0x06001545 RID: 5445
		event ApplicationEvents3_DocumentBeforeCloseEventHandler DocumentBeforeClose;

		// Token: 0x14000054 RID: 84
		// (add) Token: 0x06001546 RID: 5446
		// (remove) Token: 0x06001547 RID: 5447
		event ApplicationEvents3_DocumentBeforePrintEventHandler DocumentBeforePrint;

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x06001548 RID: 5448
		// (remove) Token: 0x06001549 RID: 5449
		event ApplicationEvents3_DocumentBeforeSaveEventHandler DocumentBeforeSave;

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x0600154A RID: 5450
		// (remove) Token: 0x0600154B RID: 5451
		event ApplicationEvents3_NewDocumentEventHandler NewDocument;

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x0600154C RID: 5452
		// (remove) Token: 0x0600154D RID: 5453
		event ApplicationEvents3_WindowActivateEventHandler WindowActivate;

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x0600154E RID: 5454
		// (remove) Token: 0x0600154F RID: 5455
		event ApplicationEvents3_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x06001550 RID: 5456
		// (remove) Token: 0x06001551 RID: 5457
		event ApplicationEvents3_WindowSelectionChangeEventHandler WindowSelectionChange;

		// Token: 0x1400005A RID: 90
		// (add) Token: 0x06001552 RID: 5458
		// (remove) Token: 0x06001553 RID: 5459
		event ApplicationEvents3_WindowBeforeRightClickEventHandler WindowBeforeRightClick;

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x06001554 RID: 5460
		// (remove) Token: 0x06001555 RID: 5461
		event ApplicationEvents3_WindowBeforeDoubleClickEventHandler WindowBeforeDoubleClick;

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x06001556 RID: 5462
		// (remove) Token: 0x06001557 RID: 5463
		event ApplicationEvents3_EPostagePropertyDialogEventHandler EPostagePropertyDialog;

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x06001558 RID: 5464
		// (remove) Token: 0x06001559 RID: 5465
		event ApplicationEvents3_EPostageInsertEventHandler EPostageInsert;

		// Token: 0x1400005E RID: 94
		// (add) Token: 0x0600155A RID: 5466
		// (remove) Token: 0x0600155B RID: 5467
		event ApplicationEvents3_MailMergeAfterMergeEventHandler MailMergeAfterMerge;

		// Token: 0x1400005F RID: 95
		// (add) Token: 0x0600155C RID: 5468
		// (remove) Token: 0x0600155D RID: 5469
		event ApplicationEvents3_MailMergeAfterRecordMergeEventHandler MailMergeAfterRecordMerge;

		// Token: 0x14000060 RID: 96
		// (add) Token: 0x0600155E RID: 5470
		// (remove) Token: 0x0600155F RID: 5471
		event ApplicationEvents3_MailMergeBeforeMergeEventHandler MailMergeBeforeMerge;

		// Token: 0x14000061 RID: 97
		// (add) Token: 0x06001560 RID: 5472
		// (remove) Token: 0x06001561 RID: 5473
		event ApplicationEvents3_MailMergeBeforeRecordMergeEventHandler MailMergeBeforeRecordMerge;

		// Token: 0x14000062 RID: 98
		// (add) Token: 0x06001562 RID: 5474
		// (remove) Token: 0x06001563 RID: 5475
		event ApplicationEvents3_MailMergeDataSourceLoadEventHandler MailMergeDataSourceLoad;

		// Token: 0x14000063 RID: 99
		// (add) Token: 0x06001564 RID: 5476
		// (remove) Token: 0x06001565 RID: 5477
		event ApplicationEvents3_MailMergeDataSourceValidateEventHandler MailMergeDataSourceValidate;

		// Token: 0x14000064 RID: 100
		// (add) Token: 0x06001566 RID: 5478
		// (remove) Token: 0x06001567 RID: 5479
		event ApplicationEvents3_MailMergeWizardSendToCustomEventHandler MailMergeWizardSendToCustom;

		// Token: 0x14000065 RID: 101
		// (add) Token: 0x06001568 RID: 5480
		// (remove) Token: 0x06001569 RID: 5481
		event ApplicationEvents3_MailMergeWizardStateChangeEventHandler MailMergeWizardStateChange;

		// Token: 0x14000066 RID: 102
		// (add) Token: 0x0600156A RID: 5482
		// (remove) Token: 0x0600156B RID: 5483
		event ApplicationEvents3_WindowSizeEventHandler WindowSize;
	}
}
