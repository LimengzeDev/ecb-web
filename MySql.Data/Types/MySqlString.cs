using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000033 RID: 51
	internal struct MySqlString : IMySqlValue
	{
		// Token: 0x060002BB RID: 699 RVA: 0x0001090B File Offset: 0x0000F90B
		public MySqlString(MySqlDbType type, bool isNull)
		{
			this.type = type;
			this.isNull = isNull;
			this.mValue = string.Empty;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00010926 File Offset: 0x0000F926
		public MySqlString(MySqlDbType type, string val)
		{
			this.type = type;
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0001093D File Offset: 0x0000F93D
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060002BE RID: 702 RVA: 0x00010945 File Offset: 0x0000F945
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060002BF RID: 703 RVA: 0x0001094D File Offset: 0x0000F94D
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.String;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x00010951 File Offset: 0x0000F951
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x00010959 File Offset: 0x0000F959
		public string Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x00010961 File Offset: 0x0000F961
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(string);
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x0001096D File Offset: 0x0000F96D
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				if (this.type == MySqlDbType.Set)
				{
					return "SET";
				}
				if (this.type != MySqlDbType.Enum)
				{
					return "VARCHAR";
				}
				return "ENUM";
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0001099C File Offset: 0x0000F99C
		private string EscapeString(string s)
		{
			s = s.Replace("\\", "\\\\");
			s = s.Replace("'", "\\'");
			s = s.Replace("\"", "\\\"");
			s = s.Replace("`", "\\`");
			s = s.Replace("´", "\\´");
			s = s.Replace("’", "\\’");
			s = s.Replace("‘", "\\‘");
			return s;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00010A28 File Offset: 0x0000FA28
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			string text = val.ToString();
			if (length > 0)
			{
				length = Math.Min(length, text.Length);
				text = text.Substring(0, length);
			}
			if (binary)
			{
				stream.WriteLenString(text);
				return;
			}
			stream.WriteStringNoNull("'" + this.EscapeString(text) + "'");
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00010A84 File Offset: 0x0000FA84
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlString(this.type, true);
			}
			string val = string.Empty;
			if (length == -1L)
			{
				val = stream.ReadLenString();
			}
			else
			{
				val = stream.ReadString(length);
			}
			MySqlString mySqlString = new MySqlString(this.type, val);
			return mySqlString;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00010AD8 File Offset: 0x0000FAD8
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			long num = stream.ReadFieldLength();
			stream.SkipBytes((int)num);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00010AF4 File Offset: 0x0000FAF4
		internal static void SetDSInfo(DataTable dsTable)
		{
			string[] array = new string[]
			{
				"CHAR",
				"VARCHAR",
				"SET",
				"ENUM",
				"TINYTEXT",
				"TEXT",
				"MEDIUMTEXT",
				"LONGTEXT"
			};
			MySqlDbType[] array2 = new MySqlDbType[]
			{
				MySqlDbType.String,
				MySqlDbType.VarChar,
				MySqlDbType.Set,
				MySqlDbType.Enum,
				MySqlDbType.TinyText,
				MySqlDbType.Text,
				MySqlDbType.MediumText,
				MySqlDbType.LongText
			};
			for (int i = 0; i < array.Length; i++)
			{
				DataRow dataRow = dsTable.NewRow();
				dataRow["TypeName"] = array[i];
				dataRow["ProviderDbType"] = array2[i];
				dataRow["ColumnSize"] = 0;
				dataRow["CreateFormat"] = ((i < 2) ? (array[i] + "({0})") : array[i]);
				dataRow["CreateParameters"] = ((i < 2) ? "size" : null);
				dataRow["DataType"] = "System.String";
				dataRow["IsAutoincrementable"] = false;
				dataRow["IsBestMatch"] = true;
				dataRow["IsCaseSensitive"] = false;
				dataRow["IsFixedLength"] = false;
				dataRow["IsFixedPrecisionScale"] = true;
				dataRow["IsLong"] = false;
				dataRow["IsNullable"] = true;
				dataRow["IsSearchable"] = true;
				dataRow["IsSearchableWithLike"] = true;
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

		// Token: 0x040001FC RID: 508
		private string mValue;

		// Token: 0x040001FD RID: 509
		private bool isNull;

		// Token: 0x040001FE RID: 510
		private MySqlDbType type;
	}
}
