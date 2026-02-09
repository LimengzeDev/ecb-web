using System;
using System.Security;
using System.Security.Permissions;

namespace System.Net
{
	// Token: 0x02000155 RID: 341
	[__DynamicallyInvokable]
	public class NetworkCredential : ICredentials, ICredentialsByHost
	{
		// Token: 0x06000BEF RID: 3055 RVA: 0x00040D77 File Offset: 0x0003EF77
		[__DynamicallyInvokable]
		public NetworkCredential() : this(string.Empty, string.Empty, string.Empty)
		{
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00040D8E File Offset: 0x0003EF8E
		[__DynamicallyInvokable]
		public NetworkCredential(string userName, string password) : this(userName, password, string.Empty)
		{
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00040D9D File Offset: 0x0003EF9D
		public NetworkCredential(string userName, SecureString password) : this(userName, password, string.Empty)
		{
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x00040DAC File Offset: 0x0003EFAC
		[__DynamicallyInvokable]
		public NetworkCredential(string userName, string password, string domain)
		{
			this.UserName = userName;
			this.Password = password;
			this.Domain = domain;
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00040DC9 File Offset: 0x0003EFC9
		public NetworkCredential(string userName, SecureString password, string domain)
		{
			this.UserName = userName;
			this.SecurePassword = password;
			this.Domain = domain;
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x00040DE8 File Offset: 0x0003EFE8
		private void InitializePart1()
		{
			if (NetworkCredential.m_environmentUserNamePermission == null)
			{
				object obj = NetworkCredential.lockingObject;
				lock (obj)
				{
					if (NetworkCredential.m_environmentUserNamePermission == null)
					{
						NetworkCredential.m_environmentDomainNamePermission = new EnvironmentPermission(EnvironmentPermissionAccess.Read, "USERDOMAIN");
						NetworkCredential.m_environmentUserNamePermission = new EnvironmentPermission(EnvironmentPermissionAccess.Read, "USERNAME");
					}
				}
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x00040E58 File Offset: 0x0003F058
		// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x00040E72 File Offset: 0x0003F072
		[__DynamicallyInvokable]
		public string UserName
		{
			[__DynamicallyInvokable]
			get
			{
				this.InitializePart1();
				NetworkCredential.m_environmentUserNamePermission.Demand();
				return this.InternalGetUserName();
			}
			[__DynamicallyInvokable]
			set
			{
				if (value == null)
				{
					this.m_userName = string.Empty;
					return;
				}
				this.m_userName = value;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x00040E8A File Offset: 0x0003F08A
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x00040E9C File Offset: 0x0003F09C
		[__DynamicallyInvokable]
		public string Password
		{
			[__DynamicallyInvokable]
			get
			{
				ExceptionHelper.UnmanagedPermission.Demand();
				return this.InternalGetPassword();
			}
			[__DynamicallyInvokable]
			set
			{
				this.m_password = UnsafeNclNativeMethods.SecureStringHelper.CreateSecureString(value);
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x00040EAA File Offset: 0x0003F0AA
		// (set) Token: 0x06000BFA RID: 3066 RVA: 0x00040EC1 File Offset: 0x0003F0C1
		public SecureString SecurePassword
		{
			get
			{
				ExceptionHelper.UnmanagedPermission.Demand();
				return this.InternalGetSecurePassword().Copy();
			}
			set
			{
				if (value == null)
				{
					this.m_password = new SecureString();
					return;
				}
				this.m_password = value.Copy();
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x00040EDE File Offset: 0x0003F0DE
		// (set) Token: 0x06000BFC RID: 3068 RVA: 0x00040EF8 File Offset: 0x0003F0F8
		[__DynamicallyInvokable]
		public string Domain
		{
			[__DynamicallyInvokable]
			get
			{
				this.InitializePart1();
				NetworkCredential.m_environmentDomainNamePermission.Demand();
				return this.InternalGetDomain();
			}
			[__DynamicallyInvokable]
			set
			{
				if (value == null)
				{
					this.m_domain = string.Empty;
					return;
				}
				this.m_domain = value;
			}
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x00040F10 File Offset: 0x0003F110
		internal string InternalGetUserName()
		{
			return this.m_userName;
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x00040F18 File Offset: 0x0003F118
		internal string InternalGetPassword()
		{
			return UnsafeNclNativeMethods.SecureStringHelper.CreateString(this.m_password);
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x00040F32 File Offset: 0x0003F132
		internal SecureString InternalGetSecurePassword()
		{
			return this.m_password;
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x00040F3A File Offset: 0x0003F13A
		internal string InternalGetDomain()
		{
			return this.m_domain;
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x00040F44 File Offset: 0x0003F144
		internal string InternalGetDomainUserName()
		{
			string text = this.InternalGetDomain();
			if (text.Length != 0)
			{
				text += "\\";
			}
			return text + this.InternalGetUserName();
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00040F7A File Offset: 0x0003F17A
		[__DynamicallyInvokable]
		public NetworkCredential GetCredential(Uri uri, string authType)
		{
			return this;
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x00040F7D File Offset: 0x0003F17D
		[__DynamicallyInvokable]
		public NetworkCredential GetCredential(string host, int port, string authenticationType)
		{
			return this;
		}

		// Token: 0x0400112F RID: 4399
		private static volatile EnvironmentPermission m_environmentUserNamePermission;

		// Token: 0x04001130 RID: 4400
		private static volatile EnvironmentPermission m_environmentDomainNamePermission;

		// Token: 0x04001131 RID: 4401
		private static readonly object lockingObject = new object();

		// Token: 0x04001132 RID: 4402
		private string m_domain;

		// Token: 0x04001133 RID: 4403
		private string m_userName;

		// Token: 0x04001134 RID: 4404
		private SecureString m_password;
	}
}
