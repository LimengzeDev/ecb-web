using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Threading;

namespace System.Net
{
	// Token: 0x02000162 RID: 354
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class SocketPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06000CBE RID: 3262 RVA: 0x00043F41 File Offset: 0x00042141
		public SocketPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x00043F4A File Offset: 0x0004214A
		// (set) Token: 0x06000CC0 RID: 3264 RVA: 0x00043F52 File Offset: 0x00042152
		public string Access
		{
			get
			{
				return this.m_access;
			}
			set
			{
				if (this.m_access != null)
				{
					throw new ArgumentException(SR.GetString("net_perm_attrib_multi", new object[]
					{
						"Access",
						value
					}), "value");
				}
				this.m_access = value;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x00043F8A File Offset: 0x0004218A
		// (set) Token: 0x06000CC2 RID: 3266 RVA: 0x00043F92 File Offset: 0x00042192
		public string Host
		{
			get
			{
				return this.m_host;
			}
			set
			{
				if (this.m_host != null)
				{
					throw new ArgumentException(SR.GetString("net_perm_attrib_multi", new object[]
					{
						"Host",
						value
					}), "value");
				}
				this.m_host = value;
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x00043FCA File Offset: 0x000421CA
		// (set) Token: 0x06000CC4 RID: 3268 RVA: 0x00043FD2 File Offset: 0x000421D2
		public string Transport
		{
			get
			{
				return this.m_transport;
			}
			set
			{
				if (this.m_transport != null)
				{
					throw new ArgumentException(SR.GetString("net_perm_attrib_multi", new object[]
					{
						"Transport",
						value
					}), "value");
				}
				this.m_transport = value;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x0004400A File Offset: 0x0004220A
		// (set) Token: 0x06000CC6 RID: 3270 RVA: 0x00044012 File Offset: 0x00042212
		public string Port
		{
			get
			{
				return this.m_port;
			}
			set
			{
				if (this.m_port != null)
				{
					throw new ArgumentException(SR.GetString("net_perm_attrib_multi", new object[]
					{
						"Port",
						value
					}), "value");
				}
				this.m_port = value;
			}
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x0004404C File Offset: 0x0004224C
		public override IPermission CreatePermission()
		{
			SocketPermission socketPermission;
			if (base.Unrestricted)
			{
				socketPermission = new SocketPermission(PermissionState.Unrestricted);
			}
			else
			{
				socketPermission = new SocketPermission(PermissionState.None);
				if (this.m_access == null)
				{
					throw new ArgumentException(SR.GetString("net_perm_attrib_count", new object[]
					{
						"Access"
					}));
				}
				if (this.m_host == null)
				{
					throw new ArgumentException(SR.GetString("net_perm_attrib_count", new object[]
					{
						"Host"
					}));
				}
				if (this.m_transport == null)
				{
					throw new ArgumentException(SR.GetString("net_perm_attrib_count", new object[]
					{
						"Transport"
					}));
				}
				if (this.m_port == null)
				{
					throw new ArgumentException(SR.GetString("net_perm_attrib_count", new object[]
					{
						"Port"
					}));
				}
				this.ParseAddPermissions(socketPermission);
			}
			return socketPermission;
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x00044118 File Offset: 0x00042318
		private void ParseAddPermissions(SocketPermission perm)
		{
			NetworkAccess access;
			if (string.Compare(this.m_access, "Connect", StringComparison.OrdinalIgnoreCase) == 0)
			{
				access = NetworkAccess.Connect;
			}
			else
			{
				if (string.Compare(this.m_access, "Accept", StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw new ArgumentException(SR.GetString("net_perm_invalid_val", new object[]
					{
						"Access",
						this.m_access
					}));
				}
				access = NetworkAccess.Accept;
			}
			TransportType transport;
			try
			{
				transport = (TransportType)Enum.Parse(typeof(TransportType), this.m_transport, true);
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				throw new ArgumentException(SR.GetString("net_perm_invalid_val", new object[]
				{
					"Transport",
					this.m_transport
				}), ex);
			}
			if (string.Compare(this.m_port, "All", StringComparison.OrdinalIgnoreCase) == 0)
			{
				this.m_port = "-1";
			}
			int num;
			try
			{
				num = int.Parse(this.m_port, NumberFormatInfo.InvariantInfo);
			}
			catch (Exception ex2)
			{
				if (ex2 is ThreadAbortException || ex2 is StackOverflowException || ex2 is OutOfMemoryException)
				{
					throw;
				}
				throw new ArgumentException(SR.GetString("net_perm_invalid_val", new object[]
				{
					"Port",
					this.m_port
				}), ex2);
			}
			if (!ValidationHelper.ValidateTcpPort(num) && num != -1)
			{
				throw new ArgumentOutOfRangeException("port", num, SR.GetString("net_perm_invalid_val", new object[]
				{
					"Port",
					this.m_port
				}));
			}
			perm.AddPermission(access, transport, this.m_host, num);
		}

		// Token: 0x040011A6 RID: 4518
		private string m_access;

		// Token: 0x040011A7 RID: 4519
		private string m_host;

		// Token: 0x040011A8 RID: 4520
		private string m_port;

		// Token: 0x040011A9 RID: 4521
		private string m_transport;

		// Token: 0x040011AA RID: 4522
		private const string strAccess = "Access";

		// Token: 0x040011AB RID: 4523
		private const string strConnect = "Connect";

		// Token: 0x040011AC RID: 4524
		private const string strAccept = "Accept";

		// Token: 0x040011AD RID: 4525
		private const string strHost = "Host";

		// Token: 0x040011AE RID: 4526
		private const string strTransport = "Transport";

		// Token: 0x040011AF RID: 4527
		private const string strPort = "Port";
	}
}
