using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020001D0 RID: 464
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	internal struct AuthIdentity
	{
		// Token: 0x06001260 RID: 4704 RVA: 0x00062398 File Offset: 0x00060598
		internal AuthIdentity(string userName, string password, string domain)
		{
			this.UserName = userName;
			this.UserNameLength = ((userName == null) ? 0 : userName.Length);
			this.Password = password;
			this.PasswordLength = ((password == null) ? 0 : password.Length);
			this.Domain = domain;
			this.DomainLength = ((domain == null) ? 0 : domain.Length);
			this.Flags = 2;
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x000623F7 File Offset: 0x000605F7
		public override string ToString()
		{
			return ValidationHelper.ToString(this.Domain) + "\\" + ValidationHelper.ToString(this.UserName);
		}

		// Token: 0x040014B1 RID: 5297
		internal string UserName;

		// Token: 0x040014B2 RID: 5298
		internal int UserNameLength;

		// Token: 0x040014B3 RID: 5299
		internal string Domain;

		// Token: 0x040014B4 RID: 5300
		internal int DomainLength;

		// Token: 0x040014B5 RID: 5301
		internal string Password;

		// Token: 0x040014B6 RID: 5302
		internal int PasswordLength;

		// Token: 0x040014B7 RID: 5303
		internal int Flags;
	}
}
