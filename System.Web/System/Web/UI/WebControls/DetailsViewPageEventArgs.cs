using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003E3 RID: 995
	public class DetailsViewPageEventArgs : CancelEventArgs
	{
		// Token: 0x06003051 RID: 12369 RVA: 0x0009E3DB File Offset: 0x0009C5DB
		public DetailsViewPageEventArgs(int newPageIndex)
		{
			this._newPageIndex = newPageIndex;
		}

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x06003052 RID: 12370 RVA: 0x0009E3EA File Offset: 0x0009C5EA
		// (set) Token: 0x06003053 RID: 12371 RVA: 0x0009E3F2 File Offset: 0x0009C5F2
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

		// Token: 0x04002081 RID: 8321
		private int _newPageIndex;
	}
}
