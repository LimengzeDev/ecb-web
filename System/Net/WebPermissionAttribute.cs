using System;
using System.Security;
using System.Security.Permissions;

namespace System.Net
{
	// Token: 0x02000185 RID: 389
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class WebPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06000E69 RID: 3689 RVA: 0x0004B612 File Offset: 0x00049812
		public WebPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x0004B61B File Offset: 0x0004981B
		// (set) Token: 0x06000E6B RID: 3691 RVA: 0x0004B628 File Offset: 0x00049828
		public string Connect
		{
			get
			{
				return this.m_connect as string;
			}
			set
			{
				if (this.m_connect != null)
				{
					throw new ArgumentException(SR.GetString("net_perm_attrib_multi", new object[]
					{
						"Connect",
						value
					}), "value");
				}
				this.m_connect = value;
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x0004B660 File Offset: 0x00049860
		// (set) Token: 0x06000E6D RID: 3693 RVA: 0x0004B66D File Offset: 0x0004986D
		public string Accept
		{
			get
			{
				return this.m_accept as string;
			}
			set
			{
				if (this.m_accept != null)
				{
					throw new ArgumentException(SR.GetString("net_perm_attrib_multi", new object[]
					{
						"Accept",
						value
					}), "value");
				}
				this.m_accept = value;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000E6E RID: 3694 RVA: 0x0004B6A5 File Offset: 0x000498A5
		// (set) Token: 0x06000E6F RID: 3695 RVA: 0x0004B6E4 File Offset: 0x000498E4
		public string ConnectPattern
		{
			get
			{
				if (this.m_connect is DelayedRegex)
				{
					return this.m_connect.ToString();
				}
				if (!(this.m_connect is bool) || !(bool)this.m_connect)
				{
					return null;
				}
				return ".*";
			}
			set
			{
				if (this.m_connect != null)
				{
					throw new ArgumentException(SR.GetString("net_perm_attrib_multi", new object[]
					{
						"ConnectPatern",
						value
					}), "value");
				}
				if (value == ".*")
				{
					this.m_connect = true;
					return;
				}
				this.m_connect = new DelayedRegex(value);
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000E70 RID: 3696 RVA: 0x0004B746 File Offset: 0x00049946
		// (set) Token: 0x06000E71 RID: 3697 RVA: 0x0004B784 File Offset: 0x00049984
		public string AcceptPattern
		{
			get
			{
				if (this.m_accept is DelayedRegex)
				{
					return this.m_accept.ToString();
				}
				if (!(this.m_accept is bool) || !(bool)this.m_accept)
				{
					return null;
				}
				return ".*";
			}
			set
			{
				if (this.m_accept != null)
				{
					throw new ArgumentException(SR.GetString("net_perm_attrib_multi", new object[]
					{
						"AcceptPattern",
						value
					}), "value");
				}
				if (value == ".*")
				{
					this.m_accept = true;
					return;
				}
				this.m_accept = new DelayedRegex(value);
			}
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x0004B7E8 File Offset: 0x000499E8
		public override IPermission CreatePermission()
		{
			WebPermission webPermission;
			if (base.Unrestricted)
			{
				webPermission = new WebPermission(PermissionState.Unrestricted);
			}
			else
			{
				NetworkAccess networkAccess = (NetworkAccess)0;
				if (this.m_connect is bool)
				{
					if ((bool)this.m_connect)
					{
						networkAccess |= NetworkAccess.Connect;
					}
					this.m_connect = null;
				}
				if (this.m_accept is bool)
				{
					if ((bool)this.m_accept)
					{
						networkAccess |= NetworkAccess.Accept;
					}
					this.m_accept = null;
				}
				webPermission = new WebPermission(networkAccess);
				if (this.m_accept != null)
				{
					if (this.m_accept is DelayedRegex)
					{
						webPermission.AddAsPattern(NetworkAccess.Accept, (DelayedRegex)this.m_accept);
					}
					else
					{
						webPermission.AddPermission(NetworkAccess.Accept, (string)this.m_accept);
					}
				}
				if (this.m_connect != null)
				{
					if (this.m_connect is DelayedRegex)
					{
						webPermission.AddAsPattern(NetworkAccess.Connect, (DelayedRegex)this.m_connect);
					}
					else
					{
						webPermission.AddPermission(NetworkAccess.Connect, (string)this.m_connect);
					}
				}
			}
			return webPermission;
		}

		// Token: 0x0400125B RID: 4699
		private object m_accept;

		// Token: 0x0400125C RID: 4700
		private object m_connect;
	}
}
