using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000034 RID: 52
	internal struct MySqlBinary : IMySqlValue
	{
		// Token: 0x060002C9 RID: 713 RVA: 0x00010D59 File Offset: 0x0000FD59
		public MySqlBinary(MySqlDbType type, bool isNull)
		{
			this.type = type;
			this.isNull = isNull;
			this.mValue = null;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00010D70 File Offset: 0x0000FD70
		public MySqlBinary(MySqlDbType type, byte[] val)
		{
			this.type = type;
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060002CB RID: 715 RVA: 0x00010D87 File Offset: 0x0000FD87
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060002CC RID: 716 RVA: 0x00010D8F File Offset: 0x0000FD8F
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060002CD RID: 717 RVA: 0x00010D97 File Offset: 0x0000FD97
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Binary;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060002CE RID: 718 RVA: 0x00010D9A File Offset: 0x0000FD9A
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060002CF RID: 719 RVA: 0x00010DA2 File Offset: 0x0000FDA2
		public byte[] Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x00010DAA File Offset: 0x0000FDAA
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(byte[]);
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x00010DB8 File Offset: 0x0000FDB8
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				switch (this.type)
				{
				case MySqlDbType.TinyBlob:
					return "TINY_BLOB";
				case MySqlDbType.MediumBlob:
					return "MEDIUM_BLOB";
				case MySqlDbType.LongBlob:
					return "LONG_BLOB";
				}
				return "BLOB";
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00010E04 File Offset: 0x0000FE04
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			byte[] array;
			if (val is byte[])
			{
				array = (byte[])val;
			}
			else if (val is char[])
			{
				array = stream.Encoding.GetBytes(val as char[]);
			}
			else
			{
				string text = val.ToString();
				if (length == 0)
				{
					length = text.Length;
				}
				else
				{
					text = text.Substring(0, length);
				}
				array = stream.Encoding.GetBytes(text);
			}
			if (length == 0)
			{
				length = array.Length;
			}
			if (array == null)
			{
				throw new MySqlException("Only byte arrays and strings can be serialized by MySqlBinary");
			}
			if (binary)
			{
				stream.WriteLength((long)length);
				stream.Write(array, 0, length);
				return;
			}
			if (stream.Version.isAtLeast(4, 1, 0))
			{
				stream.WriteStringNoNull("_binary ");
			}
			stream.WriteByte(39);
			this.EscapeByteArray(array, length, stream);
			stream.WriteByte(39);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00010ED4 File Offset: 0x0000FED4
		private void EscapeByteArray(byte[] bytes, int length, MySqlStream stream)
		{
			for (int i = 0; i < length; i++)
			{
				byte b = bytes[i];
				if (b == 0)
				{
					stream.WriteByte(92);
					stream.WriteByte(48);
				}
				else if (b == 92 || b == 39 || b == 34)
				{
					stream.WriteByte(92);
					stream.WriteByte(b);
				}
				else
				{
					stream.WriteByte(b);
				}
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00010F30 File Offset: 0x0000FF30
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlBinary(this.type, true);
			}
			if (length == -1L)
			{
				length = stream.ReadFieldLength();
			}
			byte[] array = new byte[length];
			stream.Read(array, 0, (int)length);
			return new MySqlBinary(this.type, array);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00010F84 File Offset: 0x0000FF84
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			long num = stream.ReadFieldLength();
			stream.SkipBytes((int)num);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00010FA0 File Offset: 0x0000FFA0
		public static void SetDSInfo(DataTable dsTable)
		{
			string[] array = new string[]
			{
				"BLOB",
				"TINYBLOB",
				"MEDIUMBLOB",
				"LONGBLOB"
			};
			MySqlDbType[] array2 = new MySqlDbType[]
			{
				MySqlDbType.Blob,
				MySqlDbType.TinyBlob,
				MySqlDbType.MediumBlob,
				MySqlDbType.LongBlob
			};
			for (int i = 0; i < array.Length; i++)
			{
				DataRow dataRow = dsTable.NewRow();
				dataRow["TypeName"] = array[i];
				dataRow["ProviderDbType"] = array2[i];
				dataRow["ColumnSize"] = 0;
				dataRow["CreateFormat"] = array[i];
				dataRow["CreateParameters"] = null;
				dataRow["DataType"] = "System.Byte[]";
				dataRow["IsAutoincrementable"] = false;
				dataRow["IsBestMatch"] = true;
				dataRow["IsCaseSensitive"] = false;
				dataRow["IsFixedLength"] = false;
				dataRow["IsFixedPrecisionScale"] = true;
				dataRow["IsLong"] = true;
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

		// Token: 0x040001FF RID: 511
		private MySqlDbType type;

		// Token: 0x04000200 RID: 512
		private byte[] mValue;

		// Token: 0x04000201 RID: 513
		private bool isNull;
	}
}
