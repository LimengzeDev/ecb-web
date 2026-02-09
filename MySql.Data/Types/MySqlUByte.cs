using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000028 RID: 40
	internal struct MySqlUByte : IMySqlValue
	{
		// Token: 0x060001B1 RID: 433 RVA: 0x0000A717 File Offset: 0x00009717
		public MySqlUByte(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000A727 File Offset: 0x00009727
		public MySqlUByte(byte val)
		{
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000A737 File Offset: 0x00009737
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x0000A73F File Offset: 0x0000973F
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.UByte;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000A746 File Offset: 0x00009746
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Byte;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x0000A749 File Offset: 0x00009749
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000A756 File Offset: 0x00009756
		public byte Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x0000A75E File Offset: 0x0000975E
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(byte);
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000A76A File Offset: 0x0000976A
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "TINYINT";
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000A774 File Offset: 0x00009774
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			byte value = ((IConvertible)val).ToByte(null);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes((short)value));
				return;
			}
			stream.WriteStringNoNull(value.ToString());
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000A7AB File Offset: 0x000097AB
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlUByte(true);
			}
			if (length == -1L)
			{
				return new MySqlUByte((byte)stream.ReadByte());
			}
			return new MySqlUByte(byte.Parse(stream.ReadString(length)));
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000A7E9 File Offset: 0x000097E9
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.ReadByte();
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000A7F4 File Offset: 0x000097F4
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "TINY INT";
			dataRow["ProviderDbType"] = MySqlDbType.UByte;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "TINYINT UNSIGNED";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.Byte";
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

		// Token: 0x04000188 RID: 392
		private byte mValue;

		// Token: 0x04000189 RID: 393
		private bool isNull;
	}
}
