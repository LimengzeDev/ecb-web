using System;
using System.Collections.Specialized;
using System.Net.Http;
using System.Web.Http.Hosting;

namespace System.Web.Http.WebHost.Routing
{
	// Token: 0x0200000E RID: 14
	internal class HttpRequestMessageWrapper : HttpRequestBase
	{
		// Token: 0x06000060 RID: 96 RVA: 0x00003DAB File Offset: 0x00001FAB
		public HttpRequestMessageWrapper(string virtualPathRoot, HttpRequestMessage httpRequest)
		{
			if (virtualPathRoot == null)
			{
				throw Error.ArgumentNull("virtualPathRoot");
			}
			if (httpRequest == null)
			{
				throw Error.ArgumentNull("httpRequest");
			}
			this._virtualPathRoot = virtualPathRoot;
			this._httpRequest = httpRequest;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003DDD File Offset: 0x00001FDD
		public override string ApplicationPath
		{
			get
			{
				return this._virtualPathRoot;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003DE8 File Offset: 0x00001FE8
		public override string AppRelativeCurrentExecutionFilePath
		{
			get
			{
				string absolutePath = this._httpRequest.RequestUri.AbsolutePath;
				if (absolutePath.StartsWith(this._virtualPathRoot, StringComparison.OrdinalIgnoreCase))
				{
					string text = (this._virtualPathRoot.Length == 1) ? absolutePath : absolutePath.Substring(this._virtualPathRoot.Length);
					return "~" + text.TrimEnd(new char[]
					{
						'/'
					});
				}
				return null;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003E57 File Offset: 0x00002057
		public override string CurrentExecutionFilePath
		{
			get
			{
				return this.FilePath;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003E60 File Offset: 0x00002060
		public override string FilePath
		{
			get
			{
				string absolutePath = this._httpRequest.RequestUri.AbsolutePath;
				if (absolutePath.StartsWith(this._virtualPathRoot, StringComparison.OrdinalIgnoreCase))
				{
					return absolutePath.TrimEnd(new char[]
					{
						'/'
					});
				}
				return null;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003EA2 File Offset: 0x000020A2
		public override string HttpMethod
		{
			get
			{
				return this._httpRequest.Method.ToString();
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00003EB4 File Offset: 0x000020B4
		public override bool IsLocal
		{
			get
			{
				Lazy<bool> lazy;
				return this._httpRequest.Properties.TryGetValue(HttpPropertyKeys.IsLocalKey, out lazy) && lazy.Value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00003EE2 File Offset: 0x000020E2
		public override string Path
		{
			get
			{
				return this._httpRequest.RequestUri.AbsolutePath;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00003EF4 File Offset: 0x000020F4
		public override string PathInfo
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00003EFB File Offset: 0x000020FB
		public override NameValueCollection QueryString
		{
			get
			{
				return this._httpRequest.RequestUri.ParseQueryString();
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003F0D File Offset: 0x0000210D
		public override string RawUrl
		{
			get
			{
				return this._httpRequest.RequestUri.PathAndQuery;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00003F1F File Offset: 0x0000211F
		public override string RequestType
		{
			get
			{
				return this._httpRequest.Method.ToString();
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003F31 File Offset: 0x00002131
		public override Uri Url
		{
			get
			{
				return this._httpRequest.RequestUri;
			}
		}

		// Token: 0x0400000A RID: 10
		private readonly string _virtualPathRoot;

		// Token: 0x0400000B RID: 11
		private readonly HttpRequestMessage _httpRequest;
	}
}
