using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003C6 RID: 966
	public class DataGridSortCommandEventArgs : EventArgs
	{
		// Token: 0x06002E8D RID: 11917 RVA: 0x000986E9 File Offset: 0x000968E9
		public DataGridSortCommandEventArgs(object commandSource, DataGridCommandEventArgs dce)
		{
			this.commandSource = commandSource;
			this.sortExpression = (string)dce.CommandArgument;
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06002E8E RID: 11918 RVA: 0x00098709 File Offset: 0x00096909
		public object CommandSource
		{
			get
			{
				return this.commandSource;
			}
		}

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06002E8F RID: 11919 RVA: 0x00098711 File Offset: 0x00096911
		public string SortExpression
		{
			get
			{
				return this.sortExpression;
			}
		}

		// Token: 0x04001FF8 RID: 8184
		private string sortExpression;

		// Token: 0x04001FF9 RID: 8185
		private object commandSource;
	}
}
