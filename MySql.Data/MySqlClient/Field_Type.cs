using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200000F RID: 15
	internal enum Field_Type : byte
	{
		// Token: 0x040000B5 RID: 181
		DECIMAL,
		// Token: 0x040000B6 RID: 182
		BYTE,
		// Token: 0x040000B7 RID: 183
		SHORT,
		// Token: 0x040000B8 RID: 184
		LONG,
		// Token: 0x040000B9 RID: 185
		FLOAT,
		// Token: 0x040000BA RID: 186
		DOUBLE,
		// Token: 0x040000BB RID: 187
		NULL,
		// Token: 0x040000BC RID: 188
		TIMESTAMP,
		// Token: 0x040000BD RID: 189
		LONGLONG,
		// Token: 0x040000BE RID: 190
		INT24,
		// Token: 0x040000BF RID: 191
		DATE,
		// Token: 0x040000C0 RID: 192
		TIME,
		// Token: 0x040000C1 RID: 193
		DATETIME,
		// Token: 0x040000C2 RID: 194
		YEAR,
		// Token: 0x040000C3 RID: 195
		NEWDATE,
		// Token: 0x040000C4 RID: 196
		ENUM = 247,
		// Token: 0x040000C5 RID: 197
		SET,
		// Token: 0x040000C6 RID: 198
		TINY_BLOB,
		// Token: 0x040000C7 RID: 199
		MEDIUM_BLOB,
		// Token: 0x040000C8 RID: 200
		LONG_BLOB,
		// Token: 0x040000C9 RID: 201
		BLOB,
		// Token: 0x040000CA RID: 202
		VAR_STRING,
		// Token: 0x040000CB RID: 203
		STRING
	}
}
