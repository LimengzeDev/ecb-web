using System;
using System.Net.Sockets;

namespace System.Net
{
	// Token: 0x020000E0 RID: 224
	[__DynamicallyInvokable]
	public class DnsEndPoint : EndPoint
	{
		// Token: 0x060007B3 RID: 1971 RVA: 0x0002B057 File Offset: 0x00029257
		[__DynamicallyInvokable]
		public DnsEndPoint(string host, int port) : this(host, port, AddressFamily.Unspecified)
		{
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x0002B064 File Offset: 0x00029264
		[__DynamicallyInvokable]
		public DnsEndPoint(string host, int port, AddressFamily addressFamily)
		{
			if (host == null)
			{
				throw new ArgumentNullException("host");
			}
			if (string.IsNullOrEmpty(host))
			{
				throw new ArgumentException(SR.GetString("net_emptystringcall", new object[]
				{
					"host"
				}));
			}
			if (port < 0 || port > 65535)
			{
				throw new ArgumentOutOfRangeException("port");
			}
			if (addressFamily != AddressFamily.InterNetwork && addressFamily != AddressFamily.InterNetworkV6 && addressFamily != AddressFamily.Unspecified)
			{
				throw new ArgumentException(SR.GetString("net_sockets_invalid_optionValue_all"), "addressFamily");
			}
			this.m_Host = host;
			this.m_Port = port;
			this.m_Family = addressFamily;
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x0002B0F8 File Offset: 0x000292F8
		[__DynamicallyInvokable]
		public override bool Equals(object comparand)
		{
			DnsEndPoint dnsEndPoint = comparand as DnsEndPoint;
			return dnsEndPoint != null && (this.m_Family == dnsEndPoint.m_Family && this.m_Port == dnsEndPoint.m_Port) && this.m_Host == dnsEndPoint.m_Host;
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x0002B140 File Offset: 0x00029340
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return StringComparer.InvariantCultureIgnoreCase.GetHashCode(this.ToString());
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0002B154 File Offset: 0x00029354
		[__DynamicallyInvokable]
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				this.m_Family,
				"/",
				this.m_Host,
				":",
				this.m_Port
			});
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x0002B1A1 File Offset: 0x000293A1
		[__DynamicallyInvokable]
		public string Host
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_Host;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x0002B1A9 File Offset: 0x000293A9
		[__DynamicallyInvokable]
		public override AddressFamily AddressFamily
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_Family;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x0002B1B1 File Offset: 0x000293B1
		[__DynamicallyInvokable]
		public int Port
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_Port;
			}
		}

		// Token: 0x04000D27 RID: 3367
		private string m_Host;

		// Token: 0x04000D28 RID: 3368
		private int m_Port;

		// Token: 0x04000D29 RID: 3369
		private AddressFamily m_Family;
	}
}
