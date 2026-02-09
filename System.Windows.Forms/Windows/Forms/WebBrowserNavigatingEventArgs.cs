using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x0200042F RID: 1071
	public class WebBrowserNavigatingEventArgs : CancelEventArgs
	{
		// Token: 0x06004AD0 RID: 19152 RVA: 0x0013577F File Offset: 0x0013397F
		public WebBrowserNavigatingEventArgs(Uri url, string targetFrameName)
		{
			this.url = url;
			this.targetFrameName = targetFrameName;
		}

		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x06004AD1 RID: 19153 RVA: 0x00135795 File Offset: 0x00133995
		public Uri Url
		{
			get
			{
				WebBrowser.EnsureUrlConnectPermission(this.url);
				return this.url;
			}
		}

		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x06004AD2 RID: 19154 RVA: 0x001357A8 File Offset: 0x001339A8
		public string TargetFrameName
		{
			get
			{
				WebBrowser.EnsureUrlConnectPermission(this.url);
				return this.targetFrameName;
			}
		}

		// Token: 0x04002751 RID: 10065
		private Uri url;

		// Token: 0x04002752 RID: 10066
		private string targetFrameName;
	}
}
