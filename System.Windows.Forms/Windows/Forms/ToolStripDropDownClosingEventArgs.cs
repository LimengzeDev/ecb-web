using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x020003AC RID: 940
	public class ToolStripDropDownClosingEventArgs : CancelEventArgs
	{
		// Token: 0x06003DF2 RID: 15858 RVA: 0x0010E077 File Offset: 0x0010C277
		public ToolStripDropDownClosingEventArgs(ToolStripDropDownCloseReason reason)
		{
			this.closeReason = reason;
		}

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x06003DF3 RID: 15859 RVA: 0x0010E086 File Offset: 0x0010C286
		public ToolStripDropDownCloseReason CloseReason
		{
			get
			{
				return this.closeReason;
			}
		}

		// Token: 0x040023DA RID: 9178
		private ToolStripDropDownCloseReason closeReason;
	}
}
