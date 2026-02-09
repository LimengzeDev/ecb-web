using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x020006BC RID: 1724
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
	internal class COAUTHIDENTITY
	{
		// Token: 0x0600534B RID: 21323 RVA: 0x00124968 File Offset: 0x00122B68
		internal COAUTHIDENTITY(string usr, string dom, string pwd)
		{
			this.user = usr;
			this.userlen = ((this.user == null) ? 0 : this.user.Length);
			this.domain = dom;
			this.domainlen = ((this.domain == null) ? 0 : this.domain.Length);
			this.password = pwd;
			this.passwordlen = ((this.password == null) ? 0 : this.password.Length);
		}

		// Token: 0x04002BBF RID: 11199
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string user;

		// Token: 0x04002BC0 RID: 11200
		internal int userlen;

		// Token: 0x04002BC1 RID: 11201
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string domain;

		// Token: 0x04002BC2 RID: 11202
		internal int domainlen;

		// Token: 0x04002BC3 RID: 11203
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string password;

		// Token: 0x04002BC4 RID: 11204
		internal int passwordlen;

		// Token: 0x04002BC5 RID: 11205
		internal int flags = 2;
	}
}
