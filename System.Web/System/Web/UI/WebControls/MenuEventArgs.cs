using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200046B RID: 1131
	public sealed class MenuEventArgs : CommandEventArgs
	{
		// Token: 0x06003784 RID: 14212 RVA: 0x000B46E1 File Offset: 0x000B28E1
		public MenuEventArgs(MenuItem item, object commandSource, CommandEventArgs originalArgs) : base(originalArgs)
		{
			this._item = item;
			this._commandSource = commandSource;
		}

		// Token: 0x06003785 RID: 14213 RVA: 0x000B46F8 File Offset: 0x000B28F8
		public MenuEventArgs(MenuItem item) : this(item, null, new CommandEventArgs(string.Empty, null))
		{
		}

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x06003786 RID: 14214 RVA: 0x000B470D File Offset: 0x000B290D
		public object CommandSource
		{
			get
			{
				return this._commandSource;
			}
		}

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x06003787 RID: 14215 RVA: 0x000B4715 File Offset: 0x000B2915
		public MenuItem Item
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x0400225A RID: 8794
		private MenuItem _item;

		// Token: 0x0400225B RID: 8795
		private object _commandSource;
	}
}
