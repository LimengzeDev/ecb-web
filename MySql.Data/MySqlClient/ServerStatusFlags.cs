using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200000C RID: 12
	[Flags]
	internal enum ServerStatusFlags
	{
		// Token: 0x04000067 RID: 103
		InTransaction = 1,
		// Token: 0x04000068 RID: 104
		AutoCommitMode = 2,
		// Token: 0x04000069 RID: 105
		MoreResults = 4,
		// Token: 0x0400006A RID: 106
		AnotherQuery = 8,
		// Token: 0x0400006B RID: 107
		BadIndex = 16,
		// Token: 0x0400006C RID: 108
		NoIndex = 32,
		// Token: 0x0400006D RID: 109
		CursorExists = 64,
		// Token: 0x0400006E RID: 110
		LastRowSent = 128
	}
}
