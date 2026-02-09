using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003D0 RID: 976
	public class DataListItemEventArgs : EventArgs
	{
		// Token: 0x06002F2F RID: 12079 RVA: 0x0009A1B1 File Offset: 0x000983B1
		public DataListItemEventArgs(DataListItem item)
		{
			this.item = item;
		}

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06002F30 RID: 12080 RVA: 0x0009A1C0 File Offset: 0x000983C0
		public DataListItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x04002026 RID: 8230
		private DataListItem item;
	}
}
