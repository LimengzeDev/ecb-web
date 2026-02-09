using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000042 RID: 66
	internal struct MySqlInt16 : IMySqlValue
	{
		// Token: 0x060003A5 RID: 933 RVA: 0x000185B7 File Offset: 0x000175B7
		public MySqlInt16(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x000185C7 File Offset: 0x000175C7
		public MySqlInt16(short val)
		{
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x000185D7 File Offset: 0x000175D7
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x000185DF File Offset: 0x000175DF
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Int16;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x000185E2 File Offset: 0x000175E2
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Int16;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060003AA RID: 938 RVA: 0x000185E6 File Offset: 0x000175E6
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060003AB RID: 939 RVA: 0x000185F3 File Offset: 0x000175F3
		public short Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060003AC RID: 940 RVA: 0x000185FB File Offset: 0x000175FB
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(short);
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00018607 File Offset: 0x00017607
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "SMALLINT";
			}
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00018610 File Offset: 0x00017610
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			int value = Convert.ToInt32(val);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes(value));
				return;
			}
			stream.WriteStringNoNull(value.ToString());
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00018641 File Offset: 0x00017641
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlInt16(true);
			}
			if (length == -1L)
			{
				return new MySqlInt16((short)stream.ReadInteger(2));
			}
			return new MySqlInt16(short.Parse(stream.ReadString(length)));
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00018680 File Offset: 0x00017680
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.SkipBytes(2);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0001868C File Offset: 0x0001768C
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "SMALLINT";
			dataRow["ProviderDbType"] = MySqlDbType.Int16;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "SMALLINT";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.Int16";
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

		// Token: 0x040002D7 RID: 727
		private short mValue;

		// Token: 0x040002D8 RID: 728
		private bool isNull;
	}
}
