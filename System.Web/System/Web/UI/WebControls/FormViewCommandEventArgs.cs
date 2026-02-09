using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003FE RID: 1022
	public class FormViewCommandEventArgs : CommandEventArgs
	{
		// Token: 0x060031F2 RID: 12786 RVA: 0x000A3501 File Offset: 0x000A1701
		public FormViewCommandEventArgs(object commandSource, CommandEventArgs originalArgs) : base(originalArgs)
		{
			this._commandSource = commandSource;
		}

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x060031F3 RID: 12787 RVA: 0x000A3511 File Offset: 0x000A1711
		public object CommandSource
		{
			get
			{
				return this._commandSource;
			}
		}

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x060031F4 RID: 12788 RVA: 0x000A3519 File Offset: 0x000A1719
		// (set) Token: 0x060031F5 RID: 12789 RVA: 0x000A3521 File Offset: 0x000A1721
		public bool Handled { get; set; }

		// Token: 0x040020EC RID: 8428
		private object _commandSource;
	}
}
