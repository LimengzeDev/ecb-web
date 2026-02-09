using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003CC RID: 972
	public class DataListCommandEventArgs : CommandEventArgs
	{
		// Token: 0x06002F12 RID: 12050 RVA: 0x00099F69 File Offset: 0x00098169
		public DataListCommandEventArgs(DataListItem item, object commandSource, CommandEventArgs originalArgs) : base(originalArgs)
		{
			this.item = item;
			this.commandSource = commandSource;
		}

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06002F13 RID: 12051 RVA: 0x00099F80 File Offset: 0x00098180
		public DataListItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06002F14 RID: 12052 RVA: 0x00099F88 File Offset: 0x00098188
		public object CommandSource
		{
			get
			{
				return this.commandSource;
			}
		}

		// Token: 0x04002020 RID: 8224
		private DataListItem item;

		// Token: 0x04002021 RID: 8225
		private object commandSource;
	}
}
