using System;

namespace System.Windows.Forms
{
	// Token: 0x020001FC RID: 508
	public class DataGridViewRowDividerDoubleClickEventArgs : HandledMouseEventArgs
	{
		// Token: 0x06001F29 RID: 7977 RVA: 0x0009CEB0 File Offset: 0x0009B0B0
		public DataGridViewRowDividerDoubleClickEventArgs(int rowIndex, HandledMouseEventArgs e) : base(e.Button, e.Clicks, e.X, e.Y, e.Delta, e.Handled)
		{
			if (rowIndex < -1)
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			this.rowIndex = rowIndex;
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06001F2A RID: 7978 RVA: 0x0009CEFD File Offset: 0x0009B0FD
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x04000D7C RID: 3452
		private int rowIndex;
	}
}
