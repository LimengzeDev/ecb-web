using System;
using System.Data;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000007 RID: 7
	internal struct MySqlDecimal : IMySqlValue
	{
		// Token: 0x06000029 RID: 41 RVA: 0x00002E8C File Offset: 0x00001E8C
		public MySqlDecimal(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0m;
			this.precision = (this.scale = 0);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002EBC File Offset: 0x00001EBC
		public MySqlDecimal(decimal val)
		{
			this.isNull = false;
			this.precision = (this.scale = 0);
			this.mValue = val;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002EE7 File Offset: 0x00001EE7
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002EEF File Offset: 0x00001EEF
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Decimal;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002EF2 File Offset: 0x00001EF2
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002EFA File Offset: 0x00001EFA
		public byte Precision
		{
			get
			{
				return this.precision;
			}
			set
			{
				this.precision = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002F03 File Offset: 0x00001F03
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00002F0B File Offset: 0x00001F0B
		public byte Scale
		{
			get
			{
				return this.scale;
			}
			set
			{
				this.scale = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002F14 File Offset: 0x00001F14
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Decimal;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002F17 File Offset: 0x00001F17
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002F24 File Offset: 0x00001F24
		public decimal Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002F2C File Offset: 0x00001F2C
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(decimal);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002F38 File Offset: 0x00001F38
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "DECIMAL";
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002F40 File Offset: 0x00001F40
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			string text = Convert.ToDecimal(val).ToString(CultureInfo.InvariantCulture);
			if (binary)
			{
				stream.WriteLenString(text);
				return;
			}
			stream.WriteStringNoNull(text);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002F74 File Offset: 0x00001F74
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlDecimal(true);
			}
			if (length == -1L)
			{
				string s = stream.ReadLenString();
				return new MySqlDecimal(decimal.Parse(s, CultureInfo.InvariantCulture));
			}
			string s2 = stream.ReadString(length);
			return new MySqlDecimal(decimal.Parse(s2, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002FD0 File Offset: 0x00001FD0
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			long num = stream.ReadFieldLength();
			stream.SkipBytes((int)num);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002FEC File Offset: 0x00001FEC
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "DECIMAL";
			dataRow["ProviderDbType"] = MySqlDbType.NewDecimal;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "DECIMAL({0},{1})";
			dataRow["CreateParameters"] = "precision,scale";
			dataRow["DataType"] = "System.Decimal";
			dataRow["IsAutoincrementable"] = false;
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

		// Token: 0x04000033 RID: 51
		private byte precision;

		// Token: 0x04000034 RID: 52
		private byte scale;

		// Token: 0x04000035 RID: 53
		private decimal mValue;

		// Token: 0x04000036 RID: 54
		private bool isNull;
	}
}
