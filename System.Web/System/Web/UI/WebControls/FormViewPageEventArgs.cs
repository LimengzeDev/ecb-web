using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200040B RID: 1035
	public class FormViewPageEventArgs : CancelEventArgs
	{
		// Token: 0x0600322B RID: 12843 RVA: 0x000A36DB File Offset: 0x000A18DB
		public FormViewPageEventArgs(int newPageIndex)
		{
			this._newPageIndex = newPageIndex;
		}

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x0600322C RID: 12844 RVA: 0x000A36EA File Offset: 0x000A18EA
		// (set) Token: 0x0600322D RID: 12845 RVA: 0x000A36F2 File Offset: 0x000A18F2
		public int NewPageIndex
		{
			get
			{
				return this._newPageIndex;
			}
			set
			{
				this._newPageIndex = value;
			}
		}

		// Token: 0x04002103 RID: 8451
		private int _newPageIndex;
	}
}
