using System;
using System.Data;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x0200001F RID: 31
	internal struct MySqlDouble : IMySqlValue
	{
		// Token: 0x06000120 RID: 288 RVA: 0x00008365 File Offset: 0x00007365
		public MySqlDouble(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0.0;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000837D File Offset: 0x0000737D
		public MySqlDouble(double val)
		{
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000122 RID: 290 RVA: 0x0000838D File Offset: 0x0000738D
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00008395 File Offset: 0x00007395
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Double;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00008398 File Offset: 0x00007398
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Double;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0000839B File Offset: 0x0000739B
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000126 RID: 294 RVA: 0x000083A8 File Offset: 0x000073A8
		public double Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000127 RID: 295 RVA: 0x000083B0 File Offset: 0x000073B0
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(double);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000128 RID: 296 RVA: 0x000083BC File Offset: 0x000073BC
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "DOUBLE";
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000083C4 File Offset: 0x000073C4
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			double value = Convert.ToDouble(val);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes(value));
				return;
			}
			stream.WriteStringNoNull(value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000083FC File Offset: 0x000073FC
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlDouble(true);
			}
			if (length == -1L)
			{
				byte[] array = new byte[8];
				stream.Read(array, 0, 8);
				return new MySqlDouble(BitConverter.ToDouble(array, 0));
			}
			return new MySqlDouble(double.Parse(stream.ReadString(length), CultureInfo.InvariantCulture));
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000845B File Offset: 0x0000745B
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.SkipBytes(8);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00008464 File Offset: 0x00007464
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "DOUBLE";
			dataRow["ProviderDbType"] = MySqlDbType.Double;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "DOUBLE";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.Double";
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

		// Token: 0x0400015C RID: 348
		private double mValue;

		// Token: 0x0400015D RID: 349
		private bool isNull;
	}
}
