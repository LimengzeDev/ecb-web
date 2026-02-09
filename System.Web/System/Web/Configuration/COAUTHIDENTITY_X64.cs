using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x020006BD RID: 1725
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
	internal class COAUTHIDENTITY_X64
	{
		// Token: 0x0600534C RID: 21324 RVA: 0x001249EC File Offset: 0x00122BEC
		internal COAUTHIDENTITY_X64(string usr, string dom, string pwd)
		{
			this.user = usr;
			this.userlen = ((this.user == null) ? 0 : this.user.Length);
			this.domain = dom;
			this.domainlen = ((this.domain == null) ? 0 : this.domain.Length);
			this.password = pwd;
			this.passwordlen = ((this.password == null) ? 0 : this.password.Length);
		}

		// Token: 0x04002BC6 RID: 11206
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string user;

		// Token: 0x04002BC7 RID: 11207
		internal int userlen;

		// Token: 0x04002BC8 RID: 11208
		internal int padding1;

		// Token: 0x04002BC9 RID: 11209
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string domain;

		// Token: 0x04002BCA RID: 11210
		internal int domainlen;

		// Token: 0x04002BCB RID: 11211
		internal int padding2;

		// Token: 0x04002BCC RID: 11212
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string password;

		// Token: 0x04002BCD RID: 11213
		internal int passwordlen;

		// Token: 0x04002BCE RID: 11214
		internal int flags = 2;
	}
}
