using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000060 RID: 96
	internal struct MySqlUInt64 : IMySqlValue
	{
		// Token: 0x0600051E RID: 1310 RVA: 0x0001F296 File Offset: 0x0001E296
		public MySqlUInt64(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0UL;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0001F2A7 File Offset: 0x0001E2A7
		public MySqlUInt64(ulong val)
		{
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x0001F2B7 File Offset: 0x0001E2B7
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0001F2BF File Offset: 0x0001E2BF
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.UInt64;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x0001F2C6 File Offset: 0x0001E2C6
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.UInt64;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x0001F2CA File Offset: 0x0001E2CA
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x0001F2D7 File Offset: 0x0001E2D7
		public ulong Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x0001F2DF File Offset: 0x0001E2DF
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(ulong);
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x0001F2EB File Offset: 0x0001E2EB
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "BIGINT";
			}
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0001F2F4 File Offset: 0x0001E2F4
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			ulong value = Convert.ToUInt64(val);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes(value));
				return;
			}
			stream.WriteStringNoNull(value.ToString());
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0001F325 File Offset: 0x0001E325
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlUInt64(true);
			}
			if (length == -1L)
			{
				return new MySqlUInt64(stream.ReadLong(8));
			}
			return new MySqlUInt64(ulong.Parse(stream.ReadString(length)));
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0001F363 File Offset: 0x0001E363
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.SkipBytes(8);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0001F36C File Offset: 0x0001E36C
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "BIGINT";
			dataRow["ProviderDbType"] = MySqlDbType.UInt64;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "BIGINT UNSIGNED";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.UInt64";
			dataRow["IsAutoincrementable"] = true;
			dataRow["IsBestMatch"] = true;
			dataRow["IsCaseSensitive"] = false;
			dataRow["IsFixedLength"] = true;
			dataRow["IsFixedPrecisionScale"] = true;
			dataRow["IsLong"] = false;
			dataRow["IsNullable"] = true;
			dataRow["IsSearchable"] = true;
			dataRow["IsSearchableWithLike"] = false;
			dataRow["IsUnsigned"] = true;
			dataRow["MaximumScale"] = 0;
			dataRow["MinimumScale"] = 0;
			dataRow["IsConcurrencyType"] = DBNull.Value;
			dataRow["IsLiteralsSupported"] = false;
			dataRow["LiteralPrefix"] = null;
			dataRow["LiteralSuffix"] = null;
			dataRow["NativeDataType"] = null;
			dsTable.Rows.Add(dataRow);
		}

		// Token: 0x04000350 RID: 848
		private ulong mValue;

		// Token: 0x04000351 RID: 849
		private bool isNull;
	}
}
