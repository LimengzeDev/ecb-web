using System;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200049C RID: 1180
	[Flags]
	public enum ToolStripItemDesignerAvailability
	{
		// Token: 0x04003402 RID: 13314
		None = 0,
		// Token: 0x04003403 RID: 13315
		ToolStrip = 1,
		// Token: 0x04003404 RID: 13316
		MenuStrip = 2,
		// Token: 0x04003405 RID: 13317
		ContextMenuStrip = 4,
		// Token: 0x04003406 RID: 13318
		StatusStrip = 8,
		// Token: 0x04003407 RID: 13319
		All = 15
	}
}
