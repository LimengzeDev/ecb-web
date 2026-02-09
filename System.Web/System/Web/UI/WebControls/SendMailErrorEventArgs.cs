using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004C1 RID: 1217
	public class SendMailErrorEventArgs : EventArgs
	{
		// Token: 0x06003CA6 RID: 15526 RVA: 0x000C461A File Offset: 0x000C281A
		public SendMailErrorEventArgs(Exception e)
		{
			this._exception = e;
		}

		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x06003CA7 RID: 15527 RVA: 0x000C4629 File Offset: 0x000C2829
		// (set) Token: 0x06003CA8 RID: 15528 RVA: 0x000C4631 File Offset: 0x000C2831
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
			set
			{
				this._exception = value;
			}
		}

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x06003CA9 RID: 15529 RVA: 0x000C463A File Offset: 0x000C283A
		// (set) Token: 0x06003CAA RID: 15530 RVA: 0x000C4642 File Offset: 0x000C2842
		public bool Handled
		{
			get
			{
				return this._handled;
			}
			set
			{
				this._handled = value;
			}
		}

		// Token: 0x0400238E RID: 9102
		private Exception _exception;

		// Token: 0x0400238F RID: 9103
		private bool _handled;
	}
}
