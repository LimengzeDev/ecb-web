using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003D6 RID: 982
	public class DetailsViewCommandEventArgs : CommandEventArgs
	{
		// Token: 0x06003018 RID: 12312 RVA: 0x0009E201 File Offset: 0x0009C401
		public DetailsViewCommandEventArgs(object commandSource, CommandEventArgs originalArgs) : base(originalArgs)
		{
			this._commandSource = commandSource;
		}

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06003019 RID: 12313 RVA: 0x0009E211 File Offset: 0x0009C411
		public object CommandSource
		{
			get
			{
				return this._commandSource;
			}
		}

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x0600301A RID: 12314 RVA: 0x0009E219 File Offset: 0x0009C419
		// (set) Token: 0x0600301B RID: 12315 RVA: 0x0009E221 File Offset: 0x0009C421
		public bool Handled { get; set; }

		// Token: 0x0400206A RID: 8298
		private object _commandSource;
	}
}
