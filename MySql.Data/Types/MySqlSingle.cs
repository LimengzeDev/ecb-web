using System;
using System.Data;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000039 RID: 57
	internal struct MySqlSingle : IMySqlValue
	{
		// Token: 0x060002F7 RID: 759 RVA: 0x0001200C File Offset: 0x0001100C
		public MySqlSingle(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0f;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00012020 File Offset: 0x00011020
		public MySqlSingle(float val)
		{
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x00012030 File Offset: 0x00011030
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060002FA RID: 762 RVA: 0x00012038 File Offset: 0x00011038
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Float;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0001203B File Offset: 0x0001103B
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Single;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060002FC RID: 764 RVA: 0x0001203F File Offset: 0x0001103F
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0001204C File Offset: 0x0001104C
		public float Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060002FE RID: 766 RVA: 0x00012054 File Offset: 0x00011054
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(float);
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060002FF RID: 767 RVA: 0x00012060 File Offset: 0x00011060
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "FLOAT";
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00012068 File Offset: 0x00011068
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			float value = Convert.ToSingle(val);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes(value));
				return;
			}
			stream.WriteStringNoNull(value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x06000301 RID: 769 RVA: 0x000120A0 File Offset: 0x000110A0
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlSingle(true);
			}
			if (length == -1L)
			{
				byte[] array = new byte[4];
				stream.Read(array, 0, 4);
				return new MySqlSingle(BitConverter.ToSingle(array, 0));
			}
			return new MySqlSingle(float.Parse(stream.ReadString(length), CultureInfo.InvariantCulture));
		}

		// Token: 0x06000302 RID: 770 RVA: 0x000120FF File Offset: 0x000110FF
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.SkipBytes(4);
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00012108 File Offset: 0x00011108
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "FLOAT";
			dataRow["ProviderDbType"] = MySqlDbType.Float;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "FLOAT";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.Single";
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

		// Token: 0x04000214 RID: 532
		private float mValue;

		// Token: 0x04000215 RID: 533
		private bool isNull;
	}
}
