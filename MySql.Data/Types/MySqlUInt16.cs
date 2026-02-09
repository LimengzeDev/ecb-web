using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000041 RID: 65
	internal struct MySqlUInt16 : IMySqlValue
	{
		// Token: 0x06000398 RID: 920 RVA: 0x0001834A File Offset: 0x0001734A
		public MySqlUInt16(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0001835A File Offset: 0x0001735A
		public MySqlUInt16(ushort val)
		{
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600039A RID: 922 RVA: 0x0001836A File Offset: 0x0001736A
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00018372 File Offset: 0x00017372
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.UInt16;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00018379 File Offset: 0x00017379
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.UInt16;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600039D RID: 925 RVA: 0x0001837D File Offset: 0x0001737D
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600039E RID: 926 RVA: 0x0001838A File Offset: 0x0001738A
		public ushort Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00018392 File Offset: 0x00017392
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(ushort);
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x0001839E File Offset: 0x0001739E
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "SMALLINT";
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x000183A8 File Offset: 0x000173A8
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			int value = (int)Convert.ToUInt16(val);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes(value));
				return;
			}
			stream.WriteStringNoNull(value.ToString());
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x000183D9 File Offset: 0x000173D9
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlUInt16(true);
			}
			if (length == -1L)
			{
				return new MySqlUInt16((ushort)stream.ReadInteger(2));
			}
			return new MySqlUInt16(ushort.Parse(stream.ReadString(length)));
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00018418 File Offset: 0x00017418
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.SkipBytes(2);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00018424 File Offset: 0x00017424
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "SMALLINT";
			dataRow["ProviderDbType"] = MySqlDbType.UInt16;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "SMALLINT UNSIGNED";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.UInt16";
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

		// Token: 0x040002D5 RID: 725
		private ushort mValue;

		// Token: 0x040002D6 RID: 726
		private bool isNull;
	}
}
