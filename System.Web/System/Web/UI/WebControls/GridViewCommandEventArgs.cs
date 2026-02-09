using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000417 RID: 1047
	public class GridViewCommandEventArgs : CommandEventArgs
	{
		// Token: 0x06003366 RID: 13158 RVA: 0x000A8CCA File Offset: 0x000A6ECA
		public GridViewCommandEventArgs(GridViewRow row, object commandSource, CommandEventArgs originalArgs) : base(originalArgs)
		{
			this._row = row;
			this._commandSource = commandSource;
		}

		// Token: 0x06003367 RID: 13159 RVA: 0x000A8CE1 File Offset: 0x000A6EE1
		public GridViewCommandEventArgs(object commandSource, CommandEventArgs originalArgs) : base(originalArgs)
		{
			this._commandSource = commandSource;
		}

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x06003368 RID: 13160 RVA: 0x000A8CF1 File Offset: 0x000A6EF1
		public object CommandSource
		{
			get
			{
				return this._commandSource;
			}
		}

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06003369 RID: 13161 RVA: 0x000A8CF9 File Offset: 0x000A6EF9
		// (set) Token: 0x0600336A RID: 13162 RVA: 0x000A8D01 File Offset: 0x000A6F01
		public bool Handled { get; set; }

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x0600336B RID: 13163 RVA: 0x000A8D0A File Offset: 0x000A6F0A
		internal GridViewRow Row
		{
			get
			{
				return this._row;
			}
		}

		// Token: 0x0400215D RID: 8541
		private GridViewRow _row;

		// Token: 0x0400215E RID: 8542
		private object _commandSource;
	}
}
