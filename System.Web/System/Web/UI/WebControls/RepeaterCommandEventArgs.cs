using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004B2 RID: 1202
	public class RepeaterCommandEventArgs : CommandEventArgs
	{
		// Token: 0x06003C41 RID: 15425 RVA: 0x000C36A2 File Offset: 0x000C18A2
		public RepeaterCommandEventArgs(RepeaterItem item, object commandSource, CommandEventArgs originalArgs) : base(originalArgs)
		{
			this.item = item;
			this.commandSource = commandSource;
		}

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x06003C42 RID: 15426 RVA: 0x000C36B9 File Offset: 0x000C18B9
		public RepeaterItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x06003C43 RID: 15427 RVA: 0x000C36C1 File Offset: 0x000C18C1
		public object CommandSource
		{
			get
			{
				return this.commandSource;
			}
		}

		// Token: 0x0400236F RID: 9071
		private RepeaterItem item;

		// Token: 0x04002370 RID: 9072
		private object commandSource;
	}
}
