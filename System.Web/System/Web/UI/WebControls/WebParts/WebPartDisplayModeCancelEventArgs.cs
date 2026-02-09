using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000593 RID: 1427
	public class WebPartDisplayModeCancelEventArgs : CancelEventArgs
	{
		// Token: 0x06004805 RID: 18437 RVA: 0x000ECB55 File Offset: 0x000EAD55
		public WebPartDisplayModeCancelEventArgs(WebPartDisplayMode newDisplayMode)
		{
			this._newDisplayMode = newDisplayMode;
		}

		// Token: 0x1700154C RID: 5452
		// (get) Token: 0x06004806 RID: 18438 RVA: 0x000ECB64 File Offset: 0x000EAD64
		// (set) Token: 0x06004807 RID: 18439 RVA: 0x000ECB6C File Offset: 0x000EAD6C
		public WebPartDisplayMode NewDisplayMode
		{
			get
			{
				return this._newDisplayMode;
			}
			set
			{
				this._newDisplayMode = value;
			}
		}

		// Token: 0x0400271B RID: 10011
		private WebPartDisplayMode _newDisplayMode;
	}
}
