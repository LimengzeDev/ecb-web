using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Text;
using System.Web.UI;

namespace System.Web.Configuration
{
	// Token: 0x020006A6 RID: 1702
	public class BrowserCapabilitiesFactoryBase
	{
		// Token: 0x17001773 RID: 6003
		// (get) Token: 0x0600529C RID: 21148 RVA: 0x001228A4 File Offset: 0x00120AA4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected IDictionary BrowserElements
		{
			get
			{
				if (this._browserElements == null)
				{
					object @lock = this._lock;
					lock (@lock)
					{
						if (this._browserElements == null)
						{
							Hashtable hashtable = Hashtable.Synchronized(new Hashtable(StringComparer.OrdinalIgnoreCase));
							this.PopulateBrowserElements(hashtable);
							this._browserElements = hashtable;
						}
					}
				}
				return this._browserElements;
			}
		}

		// Token: 0x0600529D RID: 21149 RVA: 0x00003A85 File Offset: 0x00001C85
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void PopulateBrowserElements(IDictionary dictionary)
		{
		}

		// Token: 0x0600529E RID: 21150 RVA: 0x00122914 File Offset: 0x00120B14
		internal IDictionary InternalGetMatchedHeaders()
		{
			return this.MatchedHeaders;
		}

		// Token: 0x0600529F RID: 21151 RVA: 0x0012291C File Offset: 0x00120B1C
		internal IDictionary InternalGetBrowserElements()
		{
			return this.BrowserElements;
		}

		// Token: 0x17001774 RID: 6004
		// (get) Token: 0x060052A0 RID: 21152 RVA: 0x00122924 File Offset: 0x00120B24
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected IDictionary MatchedHeaders
		{
			get
			{
				if (this._matchedHeaders == null)
				{
					object @lock = this._lock;
					lock (@lock)
					{
						if (this._matchedHeaders == null)
						{
							Hashtable hashtable = Hashtable.Synchronized(new Hashtable(24, StringComparer.OrdinalIgnoreCase));
							this.PopulateMatchedHeaders(hashtable);
							this._matchedHeaders = hashtable;
						}
					}
				}
				return this._matchedHeaders;
			}
		}

		// Token: 0x060052A1 RID: 21153 RVA: 0x00003A85 File Offset: 0x00001C85
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void PopulateMatchedHeaders(IDictionary dictionary)
		{
		}

		// Token: 0x060052A2 RID: 21154 RVA: 0x00122994 File Offset: 0x00120B94
		internal int CompareFilters(string filter1, string filter2)
		{
			bool flag = string.IsNullOrEmpty(filter1);
			bool flag2 = string.IsNullOrEmpty(filter2);
			IDictionary browserElements = this.BrowserElements;
			bool flag3 = browserElements.Contains(filter1) || flag;
			bool flag4 = browserElements.Contains(filter2) || flag2;
			if (!flag3)
			{
				if (!flag4)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (!flag4)
				{
					return 1;
				}
				if (flag && !flag2)
				{
					return 1;
				}
				if (flag2 && !flag)
				{
					return -1;
				}
				if (flag && flag2)
				{
					return 0;
				}
				int num = (int)((Triplet)this.BrowserElements[filter1]).Third;
				int num2 = (int)((Triplet)this.BrowserElements[filter2]).Third;
				return num2 - num;
			}
		}

		// Token: 0x060052A3 RID: 21155 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void ConfigureBrowserCapabilities(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x060052A4 RID: 21156 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void ConfigureCustomCapabilities(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x060052A5 RID: 21157 RVA: 0x00122A34 File Offset: 0x00120C34
		internal static string GetBrowserCapKey(IDictionary headers, HttpRequest request)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in headers.Keys)
			{
				string text = (string)obj;
				if (text.Length == 0)
				{
					stringBuilder.Append(HttpCapabilitiesDefaultProvider.GetUserAgent(request));
				}
				else
				{
					stringBuilder.Append(request.Headers[text]);
				}
				stringBuilder.Append("\n");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060052A6 RID: 21158 RVA: 0x00122AC8 File Offset: 0x00120CC8
		internal HttpBrowserCapabilities GetHttpBrowserCapabilities(HttpRequest request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			NameValueCollection headers = request.Headers;
			HttpBrowserCapabilities httpBrowserCapabilities = new HttpBrowserCapabilities();
			Hashtable hashtable = new Hashtable(180, StringComparer.OrdinalIgnoreCase);
			hashtable[string.Empty] = HttpCapabilitiesDefaultProvider.GetUserAgent(request);
			httpBrowserCapabilities.Capabilities = hashtable;
			this.ConfigureBrowserCapabilities(headers, httpBrowserCapabilities);
			this.ConfigureCustomCapabilities(headers, httpBrowserCapabilities);
			return httpBrowserCapabilities;
		}

		// Token: 0x060052A7 RID: 21159 RVA: 0x00122B29 File Offset: 0x00120D29
		protected bool IsBrowserUnknown(HttpCapabilitiesBase browserCaps)
		{
			return browserCaps.Browsers == null || browserCaps.Browsers.Count <= 1;
		}

		// Token: 0x04002B4E RID: 11086
		private IDictionary _matchedHeaders;

		// Token: 0x04002B4F RID: 11087
		private IDictionary _browserElements;

		// Token: 0x04002B50 RID: 11088
		private object _lock = new object();
	}
}
