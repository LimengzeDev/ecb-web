using System;

namespace System.Windows.Forms
{
	// Token: 0x020003AA RID: 938
	public class ToolStripDropDownClosedEventArgs : EventArgs
	{
		// Token: 0x06003DEC RID: 15852 RVA: 0x0010E060 File Offset: 0x0010C260
		public ToolStripDropDownClosedEventArgs(ToolStripDropDownCloseReason reason)
		{
			this.closeReason = reason;
		}

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x06003DED RID: 15853 RVA: 0x0010E06F File Offset: 0x0010C26F
		public ToolStripDropDownCloseReason CloseReason
		{
			get
			{
				return this.closeReason;
			}
		}

		// Token: 0x040023D9 RID: 9177
		private ToolStripDropDownCloseReason closeReason;
	}
}
