using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200000E RID: 14
	public enum MySqlDbType
	{
		// Token: 0x0400008E RID: 142
		Decimal,
		// Token: 0x0400008F RID: 143
		Byte,
		// Token: 0x04000090 RID: 144
		Int16,
		// Token: 0x04000091 RID: 145
		Int24 = 9,
		// Token: 0x04000092 RID: 146
		Int32 = 3,
		// Token: 0x04000093 RID: 147
		Int64 = 8,
		// Token: 0x04000094 RID: 148
		Float = 4,
		// Token: 0x04000095 RID: 149
		Double,
		// Token: 0x04000096 RID: 150
		Timestamp = 7,
		// Token: 0x04000097 RID: 151
		Date = 10,
		// Token: 0x04000098 RID: 152
		Time,
		// Token: 0x04000099 RID: 153
		[Obsolete("The Datetime enum value is obsolete.  Please use DateTime.")]
		Datetime,
		// Token: 0x0400009A RID: 154
		DateTime = 12,
		// Token: 0x0400009B RID: 155
		Year,
		// Token: 0x0400009C RID: 156
		Newdate,
		// Token: 0x0400009D RID: 157
		VarString,
		// Token: 0x0400009E RID: 158
		Bit,
		// Token: 0x0400009F RID: 159
		NewDecimal = 246,
		// Token: 0x040000A0 RID: 160
		Enum,
		// Token: 0x040000A1 RID: 161
		Set,
		// Token: 0x040000A2 RID: 162
		TinyBlob,
		// Token: 0x040000A3 RID: 163
		MediumBlob,
		// Token: 0x040000A4 RID: 164
		LongBlob,
		// Token: 0x040000A5 RID: 165
		Blob,
		// Token: 0x040000A6 RID: 166
		VarChar,
		// Token: 0x040000A7 RID: 167
		String,
		// Token: 0x040000A8 RID: 168
		Geometry,
		// Token: 0x040000A9 RID: 169
		UByte = 501,
		// Token: 0x040000AA RID: 170
		UInt16,
		// Token: 0x040000AB RID: 171
		UInt24 = 509,
		// Token: 0x040000AC RID: 172
		UInt32 = 503,
		// Token: 0x040000AD RID: 173
		UInt64 = 508,
		// Token: 0x040000AE RID: 174
		Binary = 600,
		// Token: 0x040000AF RID: 175
		VarBinary,
		// Token: 0x040000B0 RID: 176
		TinyText = 749,
		// Token: 0x040000B1 RID: 177
		MediumText,
		// Token: 0x040000B2 RID: 178
		LongText,
		// Token: 0x040000B3 RID: 179
		Text
	}
}
