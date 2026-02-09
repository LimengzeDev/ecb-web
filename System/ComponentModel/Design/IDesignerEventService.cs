using System;

namespace System.ComponentModel.Design
{
	// Token: 0x020005E5 RID: 1509
	public interface IDesignerEventService
	{
		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x060037E0 RID: 14304
		IDesignerHost ActiveDesigner { get; }

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x060037E1 RID: 14305
		DesignerCollection Designers { get; }

		// Token: 0x1400005A RID: 90
		// (add) Token: 0x060037E2 RID: 14306
		// (remove) Token: 0x060037E3 RID: 14307
		event ActiveDesignerEventHandler ActiveDesignerChanged;

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x060037E4 RID: 14308
		// (remove) Token: 0x060037E5 RID: 14309
		event DesignerEventHandler DesignerCreated;

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x060037E6 RID: 14310
		// (remove) Token: 0x060037E7 RID: 14311
		event DesignerEventHandler DesignerDisposed;

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x060037E8 RID: 14312
		// (remove) Token: 0x060037E9 RID: 14313
		event EventHandler SelectionChanged;
	}
}
