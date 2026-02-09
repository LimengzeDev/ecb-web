using System;
using System.Data;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000056 RID: 86
	internal struct MySqlUInt32 : IMySqlValue
	{
		// Token: 0x0600049E RID: 1182 RVA: 0x0001DBD3 File Offset: 0x0001CBD3
		private MySqlUInt32(MySqlDbType type)
		{
			this.is24Bit = (type == MySqlDbType.Int24);
			this.isNull = true;
			this.mValue = 0U;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0001DBF2 File Offset: 0x0001CBF2
		public MySqlUInt32(MySqlDbType type, bool isNull)
		{
			this = new MySqlUInt32(type);
			this.isNull = isNull;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0001DC02 File Offset: 0x0001CC02
		public MySqlUInt32(MySqlDbType type, uint val)
		{
			this = new MySqlUInt32(type);
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x0001DC19 File Offset: 0x0001CC19
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x0001DC21 File Offset: 0x0001CC21
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.UInt32;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0001DC28 File Offset: 0x0001CC28
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.UInt32;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x0001DC2C File Offset: 0x0001CC2C
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0001DC39 File Offset: 0x0001CC39
		public uint Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x0001DC41 File Offset: 0x0001CC41
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(uint);
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0001DC4D File Offset: 0x0001CC4D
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

		// Token: 0x060004A8 RID: 1192 RVA: 0x0001DC64 File Offset: 0x0001CC64
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object v, int length)
		{
			uint value = Convert.ToUInt32(v);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes(value));
				return;
			}
			stream.WriteStringNoNull(value.ToString());
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0001DC98 File Offset: 0x0001CC98
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlUInt32(((IMySqlValue)this).MySqlDbType, true);
			}
			if (length == -1L)
			{
				return new MySqlUInt32(((IMySqlValue)this).MySqlDbType, (uint)stream.ReadInteger(4));
			}
			return new MySqlUInt32(((IMySqlValue)this).MySqlDbType, uint.Parse(stream.ReadString(length), NumberStyles.Any, CultureInfo.InvariantCulture));
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0001DD1B File Offset: 0x0001CD1B
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.SkipBytes(4);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0001DD24 File Offset: 0x0001CD24
		internal static void SetDSInfo(DataTable dsTable)
		{
			string[] array = new string[]
			{
				"MEDIUMINT",
				"INT"
			};
			MySqlDbType[] array2 = new MySqlDbType[]
			{
				MySqlDbType.UInt24,
				MySqlDbType.UInt32
			};
			for (int i = 0; i < array.Length; i++)
			{
				DataRow dataRow = dsTable.NewRow();
				dataRow["TypeName"] = array[i];
				dataRow["ProviderDbType"] = array2[i];
				dataRow["ColumnSize"] = 0;
				dataRow["CreateFormat"] = array[i] + " UNSIGNED";
				dataRow["CreateParameters"] = null;
				dataRow["DataType"] = "System.UInt32";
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
		}

		// Token: 0x0400032F RID: 815
		private uint mValue;

		// Token: 0x04000330 RID: 816
		private bool isNull;

		// Token: 0x04000331 RID: 817
		private bool is24Bit;
	}
}
