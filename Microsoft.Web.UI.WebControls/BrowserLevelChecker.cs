using System;
using System.Collections;
using System.Web;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000004 RID: 4
	public class BrowserLevelChecker
	{
		// Token: 0x0600001A RID: 26 RVA: 0x00002610 File Offset: 0x00001610
		public BrowserLevelChecker()
		{
			this._Browsers = new Hashtable();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002630 File Offset: 0x00001630
		public BrowserLevelChecker(string browser, int majorversion, double minorversion, bool requireWindows) : this()
		{
			this.Add(browser, majorversion, minorversion, requireWindows);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002650 File Offset: 0x00001650
		public BrowserLevelChecker(string browser, BrowserLevel minBrowser) : this()
		{
			this.Add(browser, minBrowser);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000266C File Offset: 0x0000166C
		public void Add(string browser, int majorversion, double minorversion, bool requireWindows)
		{
			BrowserLevel minBrowser = new BrowserLevel(majorversion, minorversion, requireWindows);
			this.Add(browser, minBrowser);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000268C File Offset: 0x0000168C
		public void Add(string browser, BrowserLevel minBrowser)
		{
			this._Browsers.Add(browser.ToLower(), minBrowser);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000026AC File Offset: 0x000016AC
		public bool IsUpLevelBrowser(HttpContext context)
		{
			if (context == null || context.Request == null)
			{
				return false;
			}
			HttpBrowserCapabilities browser = context.Request.Browser;
			if (browser == null)
			{
				return false;
			}
			BrowserLevel bl = new BrowserLevel(browser.MajorVersion, browser.MinorVersion, browser.Win32);
			object obj = this._Browsers[browser.Browser.ToLower()];
			if (obj == null)
			{
				return false;
			}
			BrowserLevel bl2 = (BrowserLevel)obj;
			return bl >= bl2;
		}

		// Token: 0x04000005 RID: 5
		private Hashtable _Browsers;
	}
}
