using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200057C RID: 1404
	public class WebPartCancelEventArgs : CancelEventArgs
	{
		// Token: 0x06004744 RID: 18244 RVA: 0x000EA6C8 File Offset: 0x000E88C8
		public WebPartCancelEventArgs(WebPart webPart)
		{
			this._webPart = webPart;
		}

		// Token: 0x17001503 RID: 5379
		// (get) Token: 0x06004745 RID: 18245 RVA: 0x000EA6D7 File Offset: 0x000E88D7
		// (set) Token: 0x06004746 RID: 18246 RVA: 0x000EA6DF File Offset: 0x000E88DF
		public WebPart WebPart
		{
			get
			{
				return this._webPart;
			}
			set
			{
				this._webPart = value;
			}
		}

		// Token: 0x040026E7 RID: 9959
		private WebPart _webPart;
	}
}
