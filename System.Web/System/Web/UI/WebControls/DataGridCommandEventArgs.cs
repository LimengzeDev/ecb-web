using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003BC RID: 956
	public class DataGridCommandEventArgs : CommandEventArgs
	{
		// Token: 0x06002E51 RID: 11857 RVA: 0x00097FC7 File Offset: 0x000961C7
		public DataGridCommandEventArgs(DataGridItem item, object commandSource, CommandEventArgs originalArgs) : base(originalArgs)
		{
			this.item = item;
			this.commandSource = commandSource;
		}

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06002E52 RID: 11858 RVA: 0x00097FDE File Offset: 0x000961DE
		public object CommandSource
		{
			get
			{
				return this.commandSource;
			}
		}

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06002E53 RID: 11859 RVA: 0x00097FE6 File Offset: 0x000961E6
		public DataGridItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x04001FE7 RID: 8167
		private DataGridItem item;

		// Token: 0x04001FE8 RID: 8168
		private object commandSource;
	}
}
