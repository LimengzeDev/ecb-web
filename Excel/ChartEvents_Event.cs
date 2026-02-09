using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002D0 RID: 720
	[ComEventInterface(typeof(ChartEvents\u0000), typeof(ChartEvents_EventProvider\u0000))]
	[TypeLibType(16)]
	[ComVisible(false)]
	public interface ChartEvents_Event
	{
		// Token: 0x1400004C RID: 76
		// (add) Token: 0x06003BD7 RID: 15319
		// (remove) Token: 0x06003BD8 RID: 15320
		event ChartEvents_ActivateEventHandler Activate;

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x06003BD9 RID: 15321
		// (remove) Token: 0x06003BDA RID: 15322
		event ChartEvents_DeactivateEventHandler Deactivate;

		// Token: 0x1400004E RID: 78
		// (add) Token: 0x06003BDB RID: 15323
		// (remove) Token: 0x06003BDC RID: 15324
		event ChartEvents_ResizeEventHandler Resize;

		// Token: 0x1400004F RID: 79
		// (add) Token: 0x06003BDD RID: 15325
		// (remove) Token: 0x06003BDE RID: 15326
		event ChartEvents_MouseDownEventHandler MouseDown;

		// Token: 0x14000050 RID: 80
		// (add) Token: 0x06003BDF RID: 15327
		// (remove) Token: 0x06003BE0 RID: 15328
		event ChartEvents_MouseUpEventHandler MouseUp;

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x06003BE1 RID: 15329
		// (remove) Token: 0x06003BE2 RID: 15330
		event ChartEvents_MouseMoveEventHandler MouseMove;

		// Token: 0x14000052 RID: 82
		// (add) Token: 0x06003BE3 RID: 15331
		// (remove) Token: 0x06003BE4 RID: 15332
		event ChartEvents_BeforeRightClickEventHandler BeforeRightClick;

		// Token: 0x14000053 RID: 83
		// (add) Token: 0x06003BE5 RID: 15333
		// (remove) Token: 0x06003BE6 RID: 15334
		event ChartEvents_DragPlotEventHandler DragPlot;

		// Token: 0x14000054 RID: 84
		// (add) Token: 0x06003BE7 RID: 15335
		// (remove) Token: 0x06003BE8 RID: 15336
		event ChartEvents_DragOverEventHandler DragOver;

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x06003BE9 RID: 15337
		// (remove) Token: 0x06003BEA RID: 15338
		event ChartEvents_BeforeDoubleClickEventHandler BeforeDoubleClick;

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x06003BEB RID: 15339
		// (remove) Token: 0x06003BEC RID: 15340
		event ChartEvents_SelectEventHandler Select;

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x06003BED RID: 15341
		// (remove) Token: 0x06003BEE RID: 15342
		event ChartEvents_SeriesChangeEventHandler SeriesChange;

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x06003BEF RID: 15343
		// (remove) Token: 0x06003BF0 RID: 15344
		event ChartEvents_CalculateEventHandler Calculate;
	}
}
