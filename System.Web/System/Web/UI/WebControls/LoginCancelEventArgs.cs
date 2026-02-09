using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200045E RID: 1118
	public class LoginCancelEventArgs : EventArgs
	{
		// Token: 0x06003672 RID: 13938 RVA: 0x000B0369 File Offset: 0x000AE569
		public LoginCancelEventArgs() : this(false)
		{
		}

		// Token: 0x06003673 RID: 13939 RVA: 0x000B0372 File Offset: 0x000AE572
		public LoginCancelEventArgs(bool cancel)
		{
			this._cancel = cancel;
		}

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x06003674 RID: 13940 RVA: 0x000B0381 File Offset: 0x000AE581
		// (set) Token: 0x06003675 RID: 13941 RVA: 0x000B0389 File Offset: 0x000AE589
		public bool Cancel
		{
			get
			{
				return this._cancel;
			}
			set
			{
				this._cancel = value;
			}
		}

		// Token: 0x04002203 RID: 8707
		private bool _cancel;
	}
}
