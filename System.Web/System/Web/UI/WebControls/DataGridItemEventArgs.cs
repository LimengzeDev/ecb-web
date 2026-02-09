using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003C0 RID: 960
	public class DataGridItemEventArgs : EventArgs
	{
		// Token: 0x06002E6B RID: 11883 RVA: 0x000980F1 File Offset: 0x000962F1
		public DataGridItemEventArgs(DataGridItem item)
		{
			this.item = item;
		}

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06002E6C RID: 11884 RVA: 0x00098100 File Offset: 0x00096300
		public DataGridItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x04001FEE RID: 8174
		private DataGridItem item;
	}
}
