using System;

namespace System.Windows.Forms
{
	// Token: 0x02000143 RID: 323
	public class ColumnClickEventArgs : EventArgs
	{
		// Token: 0x06000A4B RID: 2635 RVA: 0x0001F273 File Offset: 0x0001D473
		public ColumnClickEventArgs(int column)
		{
			this.column = column;
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x0001F282 File Offset: 0x0001D482
		public int Column
		{
			get
			{
				return this.column;
			}
		}

		// Token: 0x040006DF RID: 1759
		private readonly int column;
	}
}
