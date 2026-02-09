using System;
using System.Data;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000057 RID: 87
	internal struct MySqlInt32 : IMySqlValue
	{
		// Token: 0x060004AC RID: 1196 RVA: 0x0001DF09 File Offset: 0x0001CF09
		private MySqlInt32(MySqlDbType type)
		{
			this.is24Bit = (type == MySqlDbType.Int24);
			this.isNull = true;
			this.mValue = 0;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0001DF28 File Offset: 0x0001CF28
		public MySqlInt32(MySqlDbType type, bool isNull)
		{
			this = new MySqlInt32(type);
			this.isNull = isNull;
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0001DF38 File Offset: 0x0001CF38
		public MySqlInt32(MySqlDbType type, int val)
		{
			this = new MySqlInt32(type);
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x0001DF4F File Offset: 0x0001CF4F
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0001DF57 File Offset: 0x0001CF57
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Int32;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0001DF5A File Offset: 0x0001CF5A
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Int32;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0001DF5E File Offset: 0x0001CF5E
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0001DF6B File Offset: 0x0001CF6B
		public int Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0001DF73 File Offset: 0x0001CF73
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(int);
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x0001DF7F File Offset: 0x0001CF7F
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				if (!this.is24Bit)
				{
					return "INT";
				}
				return "MEDIUMINT";
			}
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0001DF94 File Offset: 0x0001CF94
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

		// Token: 0x060004B7 RID: 1207 RVA: 0x0001DFC8 File Offset: 0x0001CFC8
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlInt32(((IMySqlValue)this).MySqlDbType, true);
			}
			if (length == -1L)
			{
				return new MySqlInt32(((IMySqlValue)this).MySqlDbType, stream.ReadInteger(4));
			}
			return new MySqlInt32(((IMySqlValue)this).MySqlDbType, int.Parse(stream.ReadString(length), CultureInfo.InvariantCulture));
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0001E046 File Offset: 0x0001D046
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.SkipBytes(4);
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0001E050 File Offset: 0x0001D050
		internal static void SetDSInfo(DataTable dsTable)
		{
			string[] array = new string[]
			{
				"INT",
				"YEAR",
				"MEDIUMINT"
			};
			MySqlDbType[] array2 = new MySqlDbType[]
			{
				MySqlDbType.Int32,
				MySqlDbType.Year,
				MySqlDbType.Int24
			};
			for (int i = 0; i < array.Length; i++)
			{
				DataRow dataRow = dsTable.NewRow();
				dataRow["TypeName"] = array[i];
				dataRow["ProviderDbType"] = array2[i];
				dataRow["ColumnSize"] = 0;
				dataRow["CreateFormat"] = array[i];
				dataRow["CreateParameters"] = null;
				dataRow["DataType"] = "System.Int32";
				dataRow["IsAutoincrementable"] = (array2[i] != MySqlDbType.Year);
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
		}

		// Token: 0x04000332 RID: 818
		private int mValue;

		// Token: 0x04000333 RID: 819
		private bool isNull;

		// Token: 0x04000334 RID: 820
		private bool is24Bit;
	}
}
