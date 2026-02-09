using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200059C RID: 1436
	public class WebPartEventArgs : EventArgs
	{
		// Token: 0x0600483A RID: 18490 RVA: 0x000ECF86 File Offset: 0x000EB186
		public WebPartEventArgs(WebPart webPart)
		{
			this._webPart = webPart;
		}

		// Token: 0x1700155B RID: 5467
		// (get) Token: 0x0600483B RID: 18491 RVA: 0x000ECF95 File Offset: 0x000EB195
		public WebPart WebPart
		{
			get
			{
				return this._webPart;
			}
		}

		// Token: 0x04002721 RID: 10017
		private WebPart _webPart;
	}
}
