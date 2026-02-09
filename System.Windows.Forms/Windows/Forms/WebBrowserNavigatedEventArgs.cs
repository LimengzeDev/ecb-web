using System;

namespace System.Windows.Forms
{
	// Token: 0x0200042D RID: 1069
	public class WebBrowserNavigatedEventArgs : EventArgs
	{
		// Token: 0x06004ACA RID: 19146 RVA: 0x0013575D File Offset: 0x0013395D
		public WebBrowserNavigatedEventArgs(Uri url)
		{
			this.url = url;
		}

		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x06004ACB RID: 19147 RVA: 0x0013576C File Offset: 0x0013396C
		public Uri Url
		{
			get
			{
				WebBrowser.EnsureUrlConnectPermission(this.url);
				return this.url;
			}
		}

		// Token: 0x04002750 RID: 10064
		private Uri url;
	}
}
