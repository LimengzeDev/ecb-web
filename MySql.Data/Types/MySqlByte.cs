using System;
using System.Data;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x0200003E RID: 62
	internal struct MySqlByte : IMySqlValue
	{
		// Token: 0x06000371 RID: 881 RVA: 0x00015B32 File Offset: 0x00014B32
		public MySqlByte(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0;
			this.treatAsBool = false;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00015B49 File Offset: 0x00014B49
		public MySqlByte(sbyte val)
		{
			this.isNull = false;
			this.mValue = val;
			this.treatAsBool = false;
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00015B60 File Offset: 0x00014B60
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00015B68 File Offset: 0x00014B68
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Byte;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000375 RID: 885 RVA: 0x00015B6B File Offset: 0x00014B6B
		DbType IMySqlValue.DbType
		{
			get
			{
				if (this.TreatAsBoolean)
				{
					return DbType.Boolean;
				}
				return DbType.SByte;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00015B79 File Offset: 0x00014B79
		object IMySqlValue.Value
		{
			get
			{
				if (this.TreatAsBoolean)
				{
					return Convert.ToBoolean(this.mValue);
				}
				return this.mValue;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000377 RID: 887 RVA: 0x00015B9F File Offset: 0x00014B9F
		// (set) Token: 0x06000378 RID: 888 RVA: 0x00015BA7 File Offset: 0x00014BA7
		public sbyte Value
		{
			get
			{
				return this.mValue;
			}
			set
			{
				this.mValue = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00015BB0 File Offset: 0x00014BB0
		Type IMySqlValue.SystemType
		{
			get
			{
				if (this.TreatAsBoolean)
				{
					return typeof(bool);
				}
				return typeof(sbyte);
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600037A RID: 890 RVA: 0x00015BCF File Offset: 0x00014BCF
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "TINYINT";
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00015BD8 File Offset: 0x00014BD8
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			sbyte value = ((IConvertible)val).ToSByte(null);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes((short)value));
				return;
			}
			stream.WriteStringNoNull(value.ToString());
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00015C10 File Offset: 0x00014C10
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlByte(true);
			}
			if (length == -1L)
			{
				return new MySqlByte((sbyte)stream.ReadByte());
			}
			string s = stream.ReadString(length);
			return new MySqlByte(sbyte.Parse(s, NumberStyles.Any, CultureInfo.InvariantCulture))
			{
				TreatAsBoolean = this.TreatAsBoolean
			};
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00015C75 File Offset: 0x00014C75
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.ReadByte();
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600037E RID: 894 RVA: 0x00015C7E File Offset: 0x00014C7E
		// (set) Token: 0x0600037F RID: 895 RVA: 0x00015C86 File Offset: 0x00014C86
		internal bool TreatAsBoolean
		{
			get
			{
				return this.treatAsBool;
			}
			set
			{
				this.treatAsBool = value;
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00015C90 File Offset: 0x00014C90
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "TINYINT";
			dataRow["ProviderDbType"] = MySqlDbType.Byte;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "TINYINT";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.SByte";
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

		// Token: 0x040002A0 RID: 672
		private sbyte mValue;

		// Token: 0x040002A1 RID: 673
		private bool isNull;

		// Token: 0x040002A2 RID: 674
		private bool treatAsBool;
	}
}
