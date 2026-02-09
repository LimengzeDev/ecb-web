using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;

namespace System.Net.Http
{
	// Token: 0x02000043 RID: 67
	public class HttpRequestMessage : IDisposable
	{
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x0000EC7F File Offset: 0x0000CE7F
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x0000EC87 File Offset: 0x0000CE87
		public Version Version
		{
			get
			{
				return this.version;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.CheckDisposed();
				this.version = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x0000ECAA File Offset: 0x0000CEAA
		// (set) Token: 0x060003BA RID: 954 RVA: 0x0000ECB2 File Offset: 0x0000CEB2
		public HttpContent Content
		{
			get
			{
				return this.content;
			}
			set
			{
				this.CheckDisposed();
				if (Logging.On)
				{
					if (value == null)
					{
						Logging.PrintInfo(Logging.Http, this, SR.net_http_log_content_null);
					}
					else
					{
						Logging.Associate(Logging.Http, this, value);
					}
				}
				this.content = value;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060003BB RID: 955 RVA: 0x0000ECE9 File Offset: 0x0000CEE9
		// (set) Token: 0x060003BC RID: 956 RVA: 0x0000ECF1 File Offset: 0x0000CEF1
		public HttpMethod Method
		{
			get
			{
				return this.method;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.CheckDisposed();
				this.method = value;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060003BD RID: 957 RVA: 0x0000ED14 File Offset: 0x0000CF14
		// (set) Token: 0x060003BE RID: 958 RVA: 0x0000ED1C File Offset: 0x0000CF1C
		public Uri RequestUri
		{
			get
			{
				return this.requestUri;
			}
			set
			{
				if (value != null && value.IsAbsoluteUri && !HttpUtilities.IsHttpUri(value))
				{
					throw new ArgumentException(SR.net_http_client_http_baseaddress_required, "value");
				}
				this.CheckDisposed();
				this.requestUri = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003BF RID: 959 RVA: 0x0000ED54 File Offset: 0x0000CF54
		public HttpRequestHeaders Headers
		{
			get
			{
				if (this.headers == null)
				{
					this.headers = new HttpRequestHeaders();
				}
				return this.headers;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x0000ED6F File Offset: 0x0000CF6F
		public IDictionary<string, object> Properties
		{
			get
			{
				if (this.properties == null)
				{
					this.properties = new Dictionary<string, object>();
				}
				return this.properties;
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0000ED8A File Offset: 0x0000CF8A
		public HttpRequestMessage() : this(HttpMethod.Get, null)
		{
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0000ED98 File Offset: 0x0000CF98
		public HttpRequestMessage(HttpMethod method, Uri requestUri)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Http, this, ".ctor", string.Concat(new object[]
				{
					"Method: ",
					method,
					", Uri: '",
					requestUri,
					"'"
				}));
			}
			this.InitializeValues(method, requestUri);
			if (Logging.On)
			{
				Logging.Exit(Logging.Http, this, ".ctor", null);
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0000EE10 File Offset: 0x0000D010
		public HttpRequestMessage(HttpMethod method, string requestUri)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Http, this, ".ctor", string.Concat(new object[]
				{
					"Method: ",
					method,
					", Uri: '",
					requestUri,
					"'"
				}));
			}
			if (string.IsNullOrEmpty(requestUri))
			{
				this.InitializeValues(method, null);
			}
			else
			{
				this.InitializeValues(method, new Uri(requestUri, UriKind.RelativeOrAbsolute));
			}
			if (Logging.On)
			{
				Logging.Exit(Logging.Http, this, ".ctor", null);
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0000EEA0 File Offset: 0x0000D0A0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Method: ");
			stringBuilder.Append(this.method);
			stringBuilder.Append(", RequestUri: '");
			stringBuilder.Append((this.requestUri == null) ? "<null>" : this.requestUri.ToString());
			stringBuilder.Append("', Version: ");
			stringBuilder.Append(this.version);
			stringBuilder.Append(", Content: ");
			stringBuilder.Append((this.content == null) ? "<null>" : this.content.GetType().FullName);
			stringBuilder.Append(", Headers:\r\n");
			stringBuilder.Append(HeaderUtilities.DumpHeaders(new HttpHeaders[]
			{
				this.headers,
				(this.content == null) ? null : this.content.Headers
			}));
			return stringBuilder.ToString();
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0000EF94 File Offset: 0x0000D194
		private void InitializeValues(HttpMethod method, Uri requestUri)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (requestUri != null && requestUri.IsAbsoluteUri && !HttpUtilities.IsHttpUri(requestUri))
			{
				throw new ArgumentException(SR.net_http_client_http_baseaddress_required, "requestUri");
			}
			this.method = method;
			this.requestUri = requestUri;
			this.version = HttpUtilities.DefaultVersion;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0000EFF7 File Offset: 0x0000D1F7
		internal bool MarkAsSent()
		{
			return Interlocked.Exchange(ref this.sendStatus, 1) == 0;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0000F008 File Offset: 0x0000D208
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && !this.disposed)
			{
				this.disposed = true;
				if (this.content != null)
				{
					this.content.Dispose();
				}
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0000F02F File Offset: 0x0000D22F
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0000F03E File Offset: 0x0000D23E
		private void CheckDisposed()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		// Token: 0x04000116 RID: 278
		private const int messageAlreadySent = 1;

		// Token: 0x04000117 RID: 279
		private const int messageNotYetSent = 0;

		// Token: 0x04000118 RID: 280
		private int sendStatus;

		// Token: 0x04000119 RID: 281
		private HttpMethod method;

		// Token: 0x0400011A RID: 282
		private Uri requestUri;

		// Token: 0x0400011B RID: 283
		private HttpRequestHeaders headers;

		// Token: 0x0400011C RID: 284
		private Version version;

		// Token: 0x0400011D RID: 285
		private HttpContent content;

		// Token: 0x0400011E RID: 286
		private bool disposed;

		// Token: 0x0400011F RID: 287
		private IDictionary<string, object> properties;
	}
}
