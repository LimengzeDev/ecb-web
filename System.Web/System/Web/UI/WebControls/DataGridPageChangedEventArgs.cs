using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003C3 RID: 963
	public class DataGridPageChangedEventArgs : EventArgs
	{
		// Token: 0x06002E74 RID: 11892 RVA: 0x00098171 File Offset: 0x00096371
		public DataGridPageChangedEventArgs(object commandSource, int newPageIndex)
		{
			this.commandSource = commandSource;
			this.newPageIndex = newPageIndex;
		}

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06002E75 RID: 11893 RVA: 0x00098187 File Offset: 0x00096387
		public object CommandSource
		{
			get
			{
				return this.commandSource;
			}
		}

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06002E76 RID: 11894 RVA: 0x0009818F File Offset: 0x0009638F
		public int NewPageIndex
		{
			get
			{
				return this.newPageIndex;
			}
		}

		// Token: 0x04001FEF RID: 8175
		private object commandSource;

		// Token: 0x04001FF0 RID: 8176
		private int newPageIndex;
	}
}
