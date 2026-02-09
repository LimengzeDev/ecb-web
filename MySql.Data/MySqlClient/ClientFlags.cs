using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200000B RID: 11
	[Flags]
	internal enum ClientFlags
	{
		// Token: 0x04000054 RID: 84
		LONG_PASSWORD = 1,
		// Token: 0x04000055 RID: 85
		FOUND_ROWS = 2,
		// Token: 0x04000056 RID: 86
		LONG_FLAG = 4,
		// Token: 0x04000057 RID: 87
		CONNECT_WITH_DB = 8,
		// Token: 0x04000058 RID: 88
		NO_SCHEMA = 16,
		// Token: 0x04000059 RID: 89
		COMPRESS = 32,
		// Token: 0x0400005A RID: 90
		ODBC = 64,
		// Token: 0x0400005B RID: 91
		LOCAL_FILES = 128,
		// Token: 0x0400005C RID: 92
		IGNORE_SPACE = 256,
		// Token: 0x0400005D RID: 93
		PROTOCOL_41 = 512,
		// Token: 0x0400005E RID: 94
		INTERACTIVE = 1024,
		// Token: 0x0400005F RID: 95
		SSL = 2048,
		// Token: 0x04000060 RID: 96
		IGNORE_SIGPIPE = 4096,
		// Token: 0x04000061 RID: 97
		TRANSACTIONS = 8192,
		// Token: 0x04000062 RID: 98
		RESERVED = 16384,
		// Token: 0x04000063 RID: 99
		SECURE_CONNECTION = 32768,
		// Token: 0x04000064 RID: 100
		MULTI_STATEMENTS = 65536,
		// Token: 0x04000065 RID: 101
		MULTI_RESULTS = 131072
	}
}
