using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000006 RID: 6
	internal interface IMySqlValue
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000020 RID: 32
		bool IsNull { get; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000021 RID: 33
		MySqlDbType MySqlDbType { get; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000022 RID: 34
		DbType DbType { get; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000023 RID: 35
		object Value { get; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000024 RID: 36
		Type SystemType { get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000025 RID: 37
		string MySqlTypeName { get; }

		// Token: 0x06000026 RID: 38
		void WriteValue(MySqlStream stream, bool binary, object value, int length);

		// Token: 0x06000027 RID: 39
		IMySqlValue ReadValue(MySqlStream stream, long length, bool isNull);

		// Token: 0x06000028 RID: 40
		void SkipValue(MySqlStream stream);
	}
}
