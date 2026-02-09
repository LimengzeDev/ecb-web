using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000061 RID: 97
	internal struct MySqlInt64 : IMySqlValue
	{
		// Token: 0x0600052B RID: 1323 RVA: 0x0001F4FF File Offset: 0x0001E4FF
		public MySqlInt64(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0L;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0001F510 File Offset: 0x0001E510
		public MySqlInt64(long val)
		{
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x0001F520 File Offset: 0x0001E520
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x0001F528 File Offset: 0x0001E528
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Int64;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x0001F52B File Offset: 0x0001E52B
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Int64;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0001F52F File Offset: 0x0001E52F
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x0001F53C File Offset: 0x0001E53C
		public long Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x0001F544 File Offset: 0x0001E544
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(long);
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0001F550 File Offset: 0x0001E550
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "BIGINT";
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0001F558 File Offset: 0x0001E558
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			long value = Convert.ToInt64(val);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes(value));
				return;
			}
			stream.WriteStringNoNull(value.ToString());
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001F589 File Offset: 0x0001E589
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlInt64(true);
			}
			if (length == -1L)
			{
				return new MySqlInt64((long)stream.ReadLong(8));
			}
			return new MySqlInt64(long.Parse(stream.ReadString(length)));
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001F5C7 File Offset: 0x0001E5C7
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.SkipBytes(8);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001F5D0 File Offset: 0x0001E5D0
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "BIGINT";
			dataRow["ProviderDbType"] = MySqlDbType.Int64;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "BIGINT";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.Int64";
			dataRow["IsAutoincrementable"] = true;
			dataRow["IsBestMatch"] = true;
			dataRow["IsCaseSensitive"] = false;
			dataRow["IsFixedLength"] = true;
			dataRow["IsFixedPrecisionScale"] = true;
			dataRow["IsLong"] = false;
			dataRow["IsNullable"] = true;
			dataRow["IsSearchable"] = true;
			dataRow["IsSearchableWithLike"] = false;
			dataRow["IsUnsigned"] = false;
			dataRow["MaximumScale"] = 0;
			dataRow["MinimumScale"] = 0;
			dataRow["IsConcurrencyType"] = DBNull.Value;
			dataRow["IsLiteralsSupported"] = false;
			dataRow["LiteralPrefix"] = null;
			dataRow["LiteralSuffix"] = null;
			dataRow["NativeDataType"] = null;
			dsTable.Rows.Add(dataRow);
		}

		// Token: 0x04000352 RID: 850
		private long mValue;

		// Token: 0x04000353 RID: 851
		private bool isNull;
	}
}
