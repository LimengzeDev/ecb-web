using System;

namespace System.Windows.Forms
{
	// Token: 0x0200042A RID: 1066
	public class WebBrowserDocumentCompletedEventArgs : EventArgs
	{
		// Token: 0x06004ABB RID: 19131 RVA: 0x00135515 File Offset: 0x00133715
		public WebBrowserDocumentCompletedEventArgs(Uri url)
		{
			this.url = url;
		}

		// Token: 0x17001244 RID: 4676
		// (get) Token: 0x06004ABC RID: 19132 RVA: 0x00135524 File Offset: 0x00133724
		public Uri Url
		{
			get
			{
				WebBrowser.EnsureUrlConnectPermission(this.url);
				return this.url;
			}
		}

		// Token: 0x0400273D RID: 10045
		private Uri url;
	}
}
