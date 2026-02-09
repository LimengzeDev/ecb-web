using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000596 RID: 1430
	public class WebPartDisplayModeEventArgs : EventArgs
	{
		// Token: 0x0600481D RID: 18461 RVA: 0x000ECD8F File Offset: 0x000EAF8F
		public WebPartDisplayModeEventArgs(WebPartDisplayMode oldDisplayMode)
		{
			this._oldDisplayMode = oldDisplayMode;
		}

		// Token: 0x17001550 RID: 5456
		// (get) Token: 0x0600481E RID: 18462 RVA: 0x000ECD9E File Offset: 0x000EAF9E
		// (set) Token: 0x0600481F RID: 18463 RVA: 0x000ECDA6 File Offset: 0x000EAFA6
		public WebPartDisplayMode OldDisplayMode
		{
			get
			{
				return this._oldDisplayMode;
			}
			set
			{
				this._oldDisplayMode = value;
			}
		}

		// Token: 0x0400271E RID: 10014
		private WebPartDisplayMode _oldDisplayMode;
	}
}
