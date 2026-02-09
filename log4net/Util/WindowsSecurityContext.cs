using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x0200011D RID: 285
	public class WindowsSecurityContext : log4net.Core.SecurityContext, IOptionHandler
	{
		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x00020C8C File Offset: 0x0001FC8C
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x00020CA4 File Offset: 0x0001FCA4
		public WindowsSecurityContext.ImpersonationMode Credentials
		{
			get
			{
				return this.m_impersonationMode;
			}
			set
			{
				this.m_impersonationMode = value;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x00020CB0 File Offset: 0x0001FCB0
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x00020CC8 File Offset: 0x0001FCC8
		public string UserName
		{
			get
			{
				return this.m_userName;
			}
			set
			{
				this.m_userName = value;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x00020CD4 File Offset: 0x0001FCD4
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x00020CEC File Offset: 0x0001FCEC
		public string DomainName
		{
			get
			{
				return this.m_domainName;
			}
			set
			{
				this.m_domainName = value;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (set) Token: 0x06000867 RID: 2151 RVA: 0x00020CF6 File Offset: 0x0001FCF6
		public string Password
		{
			set
			{
				this.m_password = value;
			}
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00020D00 File Offset: 0x0001FD00
		public void ActivateOptions()
		{
			if (this.m_impersonationMode == WindowsSecurityContext.ImpersonationMode.User)
			{
				if (this.m_userName == null)
				{
					throw new ArgumentNullException("m_userName");
				}
				if (this.m_domainName == null)
				{
					throw new ArgumentNullException("m_domainName");
				}
				if (this.m_password == null)
				{
					throw new ArgumentNullException("m_password");
				}
				this.m_identity = WindowsSecurityContext.LogonUser(this.m_userName, this.m_domainName, this.m_password);
			}
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00020D90 File Offset: 0x0001FD90
		public override IDisposable Impersonate(object state)
		{
			if (this.m_impersonationMode == WindowsSecurityContext.ImpersonationMode.User)
			{
				if (this.m_identity != null)
				{
					return new WindowsSecurityContext.DisposableImpersonationContext(this.m_identity.Impersonate());
				}
			}
			else if (this.m_impersonationMode == WindowsSecurityContext.ImpersonationMode.Process)
			{
				return new WindowsSecurityContext.DisposableImpersonationContext(WindowsIdentity.Impersonate(IntPtr.Zero));
			}
			return null;
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00020DFC File Offset: 0x0001FDFC
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		private static WindowsIdentity LogonUser(string userName, string domainName, string password)
		{
			IntPtr zero = IntPtr.Zero;
			if (!WindowsSecurityContext.LogonUser(userName, domainName, password, 2, 0, ref zero))
			{
				NativeError lastError = NativeError.GetLastError();
				throw new Exception(string.Concat(new string[]
				{
					"Failed to LogonUser [",
					userName,
					"] in Domain [",
					domainName,
					"]. Error: ",
					lastError.ToString()
				}));
			}
			IntPtr zero2 = IntPtr.Zero;
			if (!WindowsSecurityContext.DuplicateToken(zero, 2, ref zero2))
			{
				NativeError lastError = NativeError.GetLastError();
				if (zero != IntPtr.Zero)
				{
					WindowsSecurityContext.CloseHandle(zero);
				}
				throw new Exception("Failed to DuplicateToken after LogonUser. Error: " + lastError.ToString());
			}
			WindowsIdentity result = new WindowsIdentity(zero2);
			if (zero2 != IntPtr.Zero)
			{
				WindowsSecurityContext.CloseHandle(zero2);
			}
			if (zero != IntPtr.Zero)
			{
				WindowsSecurityContext.CloseHandle(zero);
			}
			return result;
		}

		// Token: 0x0600086B RID: 2155
		[DllImport("advapi32.dll", SetLastError = true)]
		private static extern bool LogonUser(string lpszUsername, string lpszDomain, string lpszPassword, int dwLogonType, int dwLogonProvider, ref IntPtr phToken);

		// Token: 0x0600086C RID: 2156
		[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
		private static extern bool CloseHandle(IntPtr handle);

		// Token: 0x0600086D RID: 2157
		[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern bool DuplicateToken(IntPtr ExistingTokenHandle, int SECURITY_IMPERSONATION_LEVEL, ref IntPtr DuplicateTokenHandle);

		// Token: 0x04000302 RID: 770
		private WindowsSecurityContext.ImpersonationMode m_impersonationMode = WindowsSecurityContext.ImpersonationMode.User;

		// Token: 0x04000303 RID: 771
		private string m_userName;

		// Token: 0x04000304 RID: 772
		private string m_domainName = Environment.MachineName;

		// Token: 0x04000305 RID: 773
		private string m_password;

		// Token: 0x04000306 RID: 774
		private WindowsIdentity m_identity;

		// Token: 0x0200011E RID: 286
		public enum ImpersonationMode
		{
			// Token: 0x04000308 RID: 776
			User,
			// Token: 0x04000309 RID: 777
			Process
		}

		// Token: 0x0200011F RID: 287
		private sealed class DisposableImpersonationContext : IDisposable
		{
			// Token: 0x0600086E RID: 2158 RVA: 0x00020F04 File Offset: 0x0001FF04
			public DisposableImpersonationContext(WindowsImpersonationContext impersonationContext)
			{
				this.m_impersonationContext = impersonationContext;
			}

			// Token: 0x0600086F RID: 2159 RVA: 0x00020F16 File Offset: 0x0001FF16
			public void Dispose()
			{
				this.m_impersonationContext.Undo();
			}

			// Token: 0x0400030A RID: 778
			private readonly WindowsImpersonationContext m_impersonationContext;
		}
	}
}
