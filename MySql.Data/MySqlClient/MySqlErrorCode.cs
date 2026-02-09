using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000064 RID: 100
	public enum MySqlErrorCode
	{
		// Token: 0x0400035B RID: 859
		DuplicateKey = 1022,
		// Token: 0x0400035C RID: 860
		KeyNotFound = 1032,
		// Token: 0x0400035D RID: 861
		UnableToConnectToHost = 1042,
		// Token: 0x0400035E RID: 862
		DuplicateKeyName = 1061,
		// Token: 0x0400035F RID: 863
		DuplicateKeyEntry,
		// Token: 0x04000360 RID: 864
		HostNotPrivileged = 1130,
		// Token: 0x04000361 RID: 865
		AnonymousUser,
		// Token: 0x04000362 RID: 866
		PasswordNotAllowed,
		// Token: 0x04000363 RID: 867
		PasswordNoMatch,
		// Token: 0x04000364 RID: 868
		PacketTooLarge = 1153
	}
}
