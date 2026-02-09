using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000181 RID: 385
	[ComEventInterface(typeof(ApplicationEvents2\u0000), typeof(ApplicationEvents2_EventProvider\u0000))]
	[ComVisible(false)]
	[TypeLibType(16)]
	public interface ApplicationEvents2_Event
	{
		// Token: 0x14000042 RID: 66
		// (add) Token: 0x06001508 RID: 5384
		// (remove) Token: 0x06001509 RID: 5385
		event ApplicationEvents2_StartupEventHandler Startup;

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x0600150A RID: 5386
		// (remove) Token: 0x0600150B RID: 5387
		event ApplicationEvents2_QuitEventHandler Quit;

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x0600150C RID: 5388
		// (remove) Token: 0x0600150D RID: 5389
		event ApplicationEvents2_DocumentChangeEventHandler DocumentChange;

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x0600150E RID: 5390
		// (remove) Token: 0x0600150F RID: 5391
		event ApplicationEvents2_DocumentOpenEventHandler DocumentOpen;

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x06001510 RID: 5392
		// (remove) Token: 0x06001511 RID: 5393
		event ApplicationEvents2_DocumentBeforeCloseEventHandler DocumentBeforeClose;

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x06001512 RID: 5394
		// (remove) Token: 0x06001513 RID: 5395
		event ApplicationEvents2_DocumentBeforePrintEventHandler DocumentBeforePrint;

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x06001514 RID: 5396
		// (remove) Token: 0x06001515 RID: 5397
		event ApplicationEvents2_DocumentBeforeSaveEventHandler DocumentBeforeSave;

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x06001516 RID: 5398
		// (remove) Token: 0x06001517 RID: 5399
		event ApplicationEvents2_NewDocumentEventHandler NewDocument;

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x06001518 RID: 5400
		// (remove) Token: 0x06001519 RID: 5401
		event ApplicationEvents2_WindowActivateEventHandler WindowActivate;

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x0600151A RID: 5402
		// (remove) Token: 0x0600151B RID: 5403
		event ApplicationEvents2_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x1400004C RID: 76
		// (add) Token: 0x0600151C RID: 5404
		// (remove) Token: 0x0600151D RID: 5405
		event ApplicationEvents2_WindowSelectionChangeEventHandler WindowSelectionChange;

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x0600151E RID: 5406
		// (remove) Token: 0x0600151F RID: 5407
		event ApplicationEvents2_WindowBeforeRightClickEventHandler WindowBeforeRightClick;

		// Token: 0x1400004E RID: 78
		// (add) Token: 0x06001520 RID: 5408
		// (remove) Token: 0x06001521 RID: 5409
		event ApplicationEvents2_WindowBeforeDoubleClickEventHandler WindowBeforeDoubleClick;
	}
}
