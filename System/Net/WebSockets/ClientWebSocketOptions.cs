using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

namespace System.Net.WebSockets
{
	// Token: 0x0200022B RID: 555
	public sealed class ClientWebSocketOptions
	{
		// Token: 0x06001474 RID: 5236 RVA: 0x0006BFE4 File Offset: 0x0006A1E4
		internal ClientWebSocketOptions()
		{
			this.requestedSubProtocols = new List<string>();
			this.requestHeaders = new WebHeaderCollection(WebHeaderCollectionType.HttpWebRequest);
			this.Proxy = WebRequest.DefaultWebProxy;
			this.receiveBufferSize = 16384;
			this.sendBufferSize = 16384;
			this.keepAliveInterval = WebSocket.DefaultKeepAliveInterval;
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x0006C03A File Offset: 0x0006A23A
		public void SetRequestHeader(string headerName, string headerValue)
		{
			this.ThrowIfReadOnly();
			this.requestHeaders.Set(headerName, headerValue);
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001476 RID: 5238 RVA: 0x0006C04F File Offset: 0x0006A24F
		internal WebHeaderCollection RequestHeaders
		{
			get
			{
				return this.requestHeaders;
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06001477 RID: 5239 RVA: 0x0006C057 File Offset: 0x0006A257
		// (set) Token: 0x06001478 RID: 5240 RVA: 0x0006C05F File Offset: 0x0006A25F
		public bool UseDefaultCredentials
		{
			get
			{
				return this.useDefaultCredentials;
			}
			set
			{
				this.ThrowIfReadOnly();
				this.useDefaultCredentials = value;
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06001479 RID: 5241 RVA: 0x0006C06E File Offset: 0x0006A26E
		// (set) Token: 0x0600147A RID: 5242 RVA: 0x0006C076 File Offset: 0x0006A276
		public ICredentials Credentials
		{
			get
			{
				return this.credentials;
			}
			set
			{
				this.ThrowIfReadOnly();
				this.credentials = value;
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x0600147B RID: 5243 RVA: 0x0006C085 File Offset: 0x0006A285
		// (set) Token: 0x0600147C RID: 5244 RVA: 0x0006C08D File Offset: 0x0006A28D
		public IWebProxy Proxy
		{
			get
			{
				return this.proxy;
			}
			set
			{
				this.ThrowIfReadOnly();
				this.proxy = value;
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x0600147D RID: 5245 RVA: 0x0006C09C File Offset: 0x0006A29C
		// (set) Token: 0x0600147E RID: 5246 RVA: 0x0006C0B7 File Offset: 0x0006A2B7
		public X509CertificateCollection ClientCertificates
		{
			get
			{
				if (this.clientCertificates == null)
				{
					this.clientCertificates = new X509CertificateCollection();
				}
				return this.clientCertificates;
			}
			set
			{
				this.ThrowIfReadOnly();
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.clientCertificates = value;
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x0600147F RID: 5247 RVA: 0x0006C0D4 File Offset: 0x0006A2D4
		internal X509CertificateCollection InternalClientCertificates
		{
			get
			{
				return this.clientCertificates;
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06001480 RID: 5248 RVA: 0x0006C0DC File Offset: 0x0006A2DC
		// (set) Token: 0x06001481 RID: 5249 RVA: 0x0006C0E4 File Offset: 0x0006A2E4
		public CookieContainer Cookies
		{
			get
			{
				return this.cookies;
			}
			set
			{
				this.ThrowIfReadOnly();
				this.cookies = value;
			}
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x0006C0F3 File Offset: 0x0006A2F3
		public void SetBuffer(int receiveBufferSize, int sendBufferSize)
		{
			this.ThrowIfReadOnly();
			WebSocketHelpers.ValidateBufferSizes(receiveBufferSize, sendBufferSize);
			this.buffer = null;
			this.receiveBufferSize = receiveBufferSize;
			this.sendBufferSize = sendBufferSize;
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x0006C11C File Offset: 0x0006A31C
		public void SetBuffer(int receiveBufferSize, int sendBufferSize, ArraySegment<byte> buffer)
		{
			this.ThrowIfReadOnly();
			WebSocketHelpers.ValidateBufferSizes(receiveBufferSize, sendBufferSize);
			WebSocketHelpers.ValidateArraySegment<byte>(buffer, "buffer");
			WebSocketBuffer.Validate(buffer.Count, receiveBufferSize, sendBufferSize, false);
			this.receiveBufferSize = receiveBufferSize;
			this.sendBufferSize = sendBufferSize;
			if (AppDomain.CurrentDomain.IsFullyTrusted)
			{
				this.buffer = new ArraySegment<byte>?(buffer);
				return;
			}
			this.buffer = null;
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001484 RID: 5252 RVA: 0x0006C183 File Offset: 0x0006A383
		internal int ReceiveBufferSize
		{
			get
			{
				return this.receiveBufferSize;
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06001485 RID: 5253 RVA: 0x0006C18B File Offset: 0x0006A38B
		internal int SendBufferSize
		{
			get
			{
				return this.sendBufferSize;
			}
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x0006C193 File Offset: 0x0006A393
		internal ArraySegment<byte> GetOrCreateBuffer()
		{
			if (this.buffer == null)
			{
				this.buffer = new ArraySegment<byte>?(WebSocket.CreateClientBuffer(this.receiveBufferSize, this.sendBufferSize));
			}
			return this.buffer.Value;
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x0006C1CC File Offset: 0x0006A3CC
		public void AddSubProtocol(string subProtocol)
		{
			this.ThrowIfReadOnly();
			WebSocketHelpers.ValidateSubprotocol(subProtocol);
			foreach (string a in this.requestedSubProtocols)
			{
				if (string.Equals(a, subProtocol, StringComparison.OrdinalIgnoreCase))
				{
					throw new ArgumentException(SR.GetString("net_WebSockets_NoDuplicateProtocol", new object[]
					{
						subProtocol
					}), "subProtocol");
				}
			}
			this.requestedSubProtocols.Add(subProtocol);
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06001488 RID: 5256 RVA: 0x0006C254 File Offset: 0x0006A454
		internal IList<string> RequestedSubProtocols
		{
			get
			{
				return this.requestedSubProtocols;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06001489 RID: 5257 RVA: 0x0006C25C File Offset: 0x0006A45C
		// (set) Token: 0x0600148A RID: 5258 RVA: 0x0006C264 File Offset: 0x0006A464
		public TimeSpan KeepAliveInterval
		{
			get
			{
				return this.keepAliveInterval;
			}
			set
			{
				this.ThrowIfReadOnly();
				if (value < Timeout.InfiniteTimeSpan)
				{
					throw new ArgumentOutOfRangeException("value", value, SR.GetString("net_WebSockets_ArgumentOutOfRange_TooSmall", new object[]
					{
						Timeout.InfiniteTimeSpan.ToString()
					}));
				}
				this.keepAliveInterval = value;
			}
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x0006C2C2 File Offset: 0x0006A4C2
		internal void SetToReadOnly()
		{
			this.isReadOnly = true;
		}

		// Token: 0x0600148C RID: 5260 RVA: 0x0006C2CB File Offset: 0x0006A4CB
		private void ThrowIfReadOnly()
		{
			if (this.isReadOnly)
			{
				throw new InvalidOperationException(SR.GetString("net_WebSockets_AlreadyStarted"));
			}
		}

		// Token: 0x0400161D RID: 5661
		private bool isReadOnly;

		// Token: 0x0400161E RID: 5662
		private readonly IList<string> requestedSubProtocols;

		// Token: 0x0400161F RID: 5663
		private readonly WebHeaderCollection requestHeaders;

		// Token: 0x04001620 RID: 5664
		private TimeSpan keepAliveInterval;

		// Token: 0x04001621 RID: 5665
		private int receiveBufferSize;

		// Token: 0x04001622 RID: 5666
		private int sendBufferSize;

		// Token: 0x04001623 RID: 5667
		private ArraySegment<byte>? buffer;

		// Token: 0x04001624 RID: 5668
		private bool useDefaultCredentials;

		// Token: 0x04001625 RID: 5669
		private ICredentials credentials;

		// Token: 0x04001626 RID: 5670
		private IWebProxy proxy;

		// Token: 0x04001627 RID: 5671
		private X509CertificateCollection clientCertificates;

		// Token: 0x04001628 RID: 5672
		private CookieContainer cookies;
	}
}
