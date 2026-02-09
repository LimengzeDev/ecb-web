using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Text;
using System.Web;

namespace Manager.Net.Html
{
	// Token: 0x02000004 RID: 4
	public class PostWeb
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002EB8 File Offset: 0x00001EB8
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002EAD File Offset: 0x00001EAD
		public string OtherUrl
		{
			get
			{
				return this.otherUrl;
			}
			set
			{
				this.otherUrl = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002EDC File Offset: 0x00001EDC
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00002ED0 File Offset: 0x00001ED0
		public string CookieHeader
		{
			get
			{
				return this.cookieHeader;
			}
			set
			{
				this.cookieHeader = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002F00 File Offset: 0x00001F00
		// (set) Token: 0x06000020 RID: 32 RVA: 0x00002EF4 File Offset: 0x00001EF4
		public string Encod
		{
			get
			{
				return this.encod;
			}
			set
			{
				this.encod = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002F24 File Offset: 0x00001F24
		// (set) Token: 0x06000022 RID: 34 RVA: 0x00002F18 File Offset: 0x00001F18
		public bool SetCookies
		{
			get
			{
				return this.setCookies;
			}
			set
			{
				this.setCookies = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002F48 File Offset: 0x00001F48
		// (set) Token: 0x06000024 RID: 36 RVA: 0x00002F3C File Offset: 0x00001F3C
		public bool IsProxy
		{
			get
			{
				return this.isProxy;
			}
			set
			{
				this.isProxy = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002F6C File Offset: 0x00001F6C
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00002F60 File Offset: 0x00001F60
		public string Proxyaddress
		{
			get
			{
				return this.proxyaddress;
			}
			set
			{
				this.proxyaddress = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002F90 File Offset: 0x00001F90
		// (set) Token: 0x06000028 RID: 40 RVA: 0x00002F84 File Offset: 0x00001F84
		public string CredentialUserName
		{
			get
			{
				return this.credentialUserName;
			}
			set
			{
				this.credentialUserName = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002FB4 File Offset: 0x00001FB4
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002FA8 File Offset: 0x00001FA8
		public string CredentialPassWord
		{
			get
			{
				return this.credentialPassWord;
			}
			set
			{
				this.credentialPassWord = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002FD8 File Offset: 0x00001FD8
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002FCC File Offset: 0x00001FCC
		public string CredentialDoMain
		{
			get
			{
				return this.credentialDoMain;
			}
			set
			{
				this.credentialDoMain = value;
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002FF0 File Offset: 0x00001FF0
		private void ProxySetting(HttpWebRequest request)
		{
			bool flag = this.IsProxy;
			if (flag)
			{
				WebProxy defaultProxy = WebProxy.GetDefaultProxy();
				bool flag2 = defaultProxy.Address == null && !string.IsNullOrEmpty(this.proxyaddress);
				if (flag2)
				{
					defaultProxy.Address = new Uri(this.proxyaddress);
				}
				request.Proxy = defaultProxy;
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003050 File Offset: 0x00002050
		private void NetworkCredentialSetting(HttpWebRequest request)
		{
			bool flag = !string.IsNullOrEmpty(this.CredentialUserName) && !string.IsNullOrEmpty(this.CredentialPassWord) && !string.IsNullOrEmpty(this.CredentialDoMain);
			if (flag)
			{
				request.PreAuthenticate = true;
				NetworkCredential credentials = new NetworkCredential(this.CredentialUserName, this.CredentialPassWord, this.CredentialDoMain);
				request.Credentials = credentials;
				request.SendChunked = false;
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000030C0 File Offset: 0x000020C0
		private void SetEncod(string cod)
		{
			bool flag = this.tmpEncod == null;
			if (flag)
			{
				bool flag2 = this.Encod.Length > 0;
				if (flag2)
				{
					this.tmpEncod = Encoding.GetEncoding(this.Encod);
				}
				else
				{
					this.tmpEncod = Encoding.GetEncoding(cod);
				}
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000310E File Offset: 0x0000210E
		private void WebConfig(HttpWebRequest myHttpWebRequest)
		{
			myHttpWebRequest.Accept = "image/gif, image/x-xbitmap, image/jpeg, image/pjpeg, application/vnd.ms-excel, application/vnd.ms-powerpoint, application/msword, application/x-ms-application, application/x-ms-xbap, application/vnd.ms-xpsdocument, application/xaml+xml, application/x-shockwave-flash, */*";
			myHttpWebRequest.AllowAutoRedirect = true;
			myHttpWebRequest.KeepAlive = true;
			myHttpWebRequest.UserAgent = "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; SV1; .NET CLR 1.1.4322; .NET CLR 2.0.50727; .NET CLR 3.0.04506.648; .NET CLR 3.5.21022; .NET CLR 3.0.4506.2152; .NET CLR 3.5.30729; MAXTHON 2.0)";
			myHttpWebRequest.Timeout = 3000;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003148 File Offset: 0x00002148
		public void GetCode(string strURL, string dir, string filename, ImageFormat imageFormat)
		{
			string str = "";
			bool flag = !string.IsNullOrEmpty(dir);
			if (flag)
			{
				Directory.CreateDirectory(dir);
				str = dir + "\\";
			}
			string filename2 = str + filename;
			Image code = this.GetCode(strURL);
			code.Save(filename2, imageFormat);
			code.Dispose();
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000031A0 File Offset: 0x000021A0
		public Image GetCode(string strURL)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(strURL);
			this.ProxySetting(httpWebRequest);
			this.NetworkCredentialSetting(httpWebRequest);
			httpWebRequest.Method = "GET";
			httpWebRequest.KeepAlive = true;
			CookieContainer cookieContainer = new CookieContainer();
			httpWebRequest.CookieContainer = cookieContainer;
			Image result;
			try
			{
				using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
				{
					this.cookieHeader = httpWebRequest.CookieContainer.GetCookieHeader(new Uri(strURL));
					CookieCollection cookies = httpWebResponse.Cookies;
					Image image = Image.FromStream(httpWebResponse.GetResponseStream(), false, false);
					result = image;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003260 File Offset: 0x00002260
		public string GetCookies(string strURL)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(strURL);
			httpWebRequest.Method = "Get";
			CookieContainer cookieContainer = new CookieContainer();
			httpWebRequest.CookieContainer = new CookieContainer();
			string result;
			try
			{
				using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
				{
					this.cookieHeader = httpWebRequest.CookieContainer.GetCookieHeader(httpWebRequest.RequestUri);
					CookieCollection cookies = httpWebRequest.CookieContainer.GetCookies(httpWebRequest.RequestUri);
					this.SetEncod(httpWebResponse.CharacterSet);
					result = HttpUtility.HtmlDecode(HttpUtility.UrlDecode(CHtml.HtmlStr(httpWebResponse.GetResponseStream(), this.tmpEncod))).Replace("\r", "").Replace("\n", "").Replace("\t", "").Replace("  ", "");
				}
			}
			catch
			{
				this.cookieHeader = "";
				result = "";
			}
			return result;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003378 File Offset: 0x00002378
		public string LoginGet(string strURL, string strReferer)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(strURL);
			this.ProxySetting(httpWebRequest);
			this.NetworkCredentialSetting(httpWebRequest);
			this.WebConfig(httpWebRequest);
			httpWebRequest.Referer = strReferer;
			httpWebRequest.Method = "Get";
			CookieContainer cookieContainer = new CookieContainer();
			httpWebRequest.CookieContainer = new CookieContainer();
			bool flag = this.cookieHeader.Length > 0;
			if (flag)
			{
				cookieContainer.SetCookies(new Uri(strURL), this.cookieHeader);
				httpWebRequest.CookieContainer = cookieContainer;
			}
			string result;
			try
			{
				using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
				{
					this.cookieHeader = httpWebRequest.CookieContainer.GetCookieHeader(httpWebRequest.RequestUri);
					CookieCollection cookies = httpWebRequest.CookieContainer.GetCookies(httpWebRequest.RequestUri);
					this.SetEncod(httpWebResponse.CharacterSet);
					result = HttpUtility.HtmlDecode(HttpUtility.UrlDecode(CHtml.HtmlStr(httpWebResponse.GetResponseStream(), this.tmpEncod))).Replace("\r", "").Replace("\n", "").Replace("\t", "").Replace("  ", "");
				}
			}
			catch
			{
				this.cookieHeader = "";
				result = "";
			}
			return result;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000034E8 File Offset: 0x000024E8
		public string LoginPost(string strURL, string strArgs, string strReferer)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(strURL);
			this.ProxySetting(httpWebRequest);
			this.NetworkCredentialSetting(httpWebRequest);
			this.WebConfig(httpWebRequest);
			httpWebRequest.Referer = strReferer;
			httpWebRequest.Method = "Post";
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			byte[] bytes = Encoding.ASCII.GetBytes(strArgs);
			httpWebRequest.ContentLength = (long)bytes.Length;
			string result;
			try
			{
				CookieContainer cookieContainer = new CookieContainer();
				httpWebRequest.CookieContainer = new CookieContainer();
				bool flag = this.cookieHeader.Length > 0;
				if (flag)
				{
					cookieContainer.SetCookies(new Uri(strURL), this.cookieHeader);
					httpWebRequest.CookieContainer = cookieContainer;
				}
				using (Stream requestStream = httpWebRequest.GetRequestStream())
				{
					requestStream.Write(bytes, 0, bytes.Length);
				}
				using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
				{
					this.cookieHeader = httpWebRequest.CookieContainer.GetCookieHeader(httpWebRequest.RequestUri);
					CookieCollection cookies = httpWebRequest.CookieContainer.GetCookies(httpWebRequest.RequestUri);
					this.SetEncod(httpWebResponse.CharacterSet);
					result = HttpUtility.HtmlDecode(HttpUtility.UrlDecode(CHtml.HtmlStr(httpWebResponse.GetResponseStream(), this.tmpEncod))).Replace("\r", "").Replace("\n", "").Replace("\t", "").Replace("  ", "");
				}
			}
			catch (Exception ex)
			{
				this.cookieHeader = "";
				result = "";
			}
			return result;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000036D0 File Offset: 0x000026D0
		public string GetPage(string strURL, string strReferer)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(strURL);
			this.ProxySetting(httpWebRequest);
			this.NetworkCredentialSetting(httpWebRequest);
			this.WebConfig(httpWebRequest);
			httpWebRequest.Method = "Get";
			bool flag = !string.IsNullOrEmpty(strReferer);
			if (flag)
			{
				httpWebRequest.Referer = strReferer;
			}
			httpWebRequest.Headers.Add("cookie:" + this.cookieHeader);
			CookieContainer cookieContainer = new CookieContainer();
			string result;
			try
			{
				using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
				{
					this.SetEncod(httpWebResponse.CharacterSet);
					result = HttpUtility.HtmlDecode(HttpUtility.UrlDecode(CHtml.HtmlStr(httpWebResponse.GetResponseStream(), this.tmpEncod))).Replace("\r", "").Replace("\n", "").Replace("\t", "").Replace("  ", "");
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000037F0 File Offset: 0x000027F0
		public string PostPage(string strURL, string strArgs, string strReferer)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(strURL);
			this.ProxySetting(httpWebRequest);
			this.NetworkCredentialSetting(httpWebRequest);
			this.WebConfig(httpWebRequest);
			httpWebRequest.Referer = strReferer;
			httpWebRequest.Method = "Post";
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			byte[] bytes = Encoding.ASCII.GetBytes(strArgs);
			httpWebRequest.ContentLength = (long)bytes.Length;
			bool flag = this.cookieHeader.Length > 0;
			if (flag)
			{
				httpWebRequest.Headers.Add("cookie:" + this.cookieHeader);
			}
			CookieContainer cookieContainer = new CookieContainer();
			string result;
			try
			{
				using (Stream requestStream = httpWebRequest.GetRequestStream())
				{
					requestStream.Write(bytes, 0, bytes.Length);
				}
				using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
				{
					this.SetEncod(httpWebResponse.CharacterSet);
					result = HttpUtility.HtmlDecode(HttpUtility.UrlDecode(CHtml.HtmlStr(httpWebResponse.GetResponseStream(), this.tmpEncod))).Replace("\r", "").Replace("\n", "").Replace("\t", "").Replace("  ", "");
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x04000006 RID: 6
		private string otherUrl = "";

		// Token: 0x04000007 RID: 7
		private string cookieHeader = "";

		// Token: 0x04000008 RID: 8
		private string encod = "";

		// Token: 0x04000009 RID: 9
		private bool setCookies = false;

		// Token: 0x0400000A RID: 10
		private bool isProxy = false;

		// Token: 0x0400000B RID: 11
		private string proxyaddress = "";

		// Token: 0x0400000C RID: 12
		private string credentialUserName = "";

		// Token: 0x0400000D RID: 13
		private string credentialPassWord = "";

		// Token: 0x0400000E RID: 14
		private string credentialDoMain = "";

		// Token: 0x0400000F RID: 15
		private Encoding tmpEncod;
	}
}
