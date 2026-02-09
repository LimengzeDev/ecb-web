using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000047 RID: 71
	internal struct MySqlBit : IMySqlValue
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x00019CEB File Offset: 0x00018CEB
		public MySqlBit(bool isnull)
		{
			this.mValue = 0UL;
			this.isNull = isnull;
			this.buffer = new byte[8];
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x00019D08 File Offset: 0x00018D08
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00019D10 File Offset: 0x00018D10
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Bit;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x00019D14 File Offset: 0x00018D14
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.UInt64;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00019D18 File Offset: 0x00018D18
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x00019D25 File Offset: 0x00018D25
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(ulong);
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00019D31 File Offset: 0x00018D31
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "BIT";
			}
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00019D38 File Offset: 0x00018D38
		public void WriteValue(MySqlStream stream, bool binary, object value, int length)
		{
			ulong value2 = Convert.ToUInt64(value);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes(value2));
				return;
			}
			stream.WriteStringNoNull(value2.ToString());
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00019D6C File Offset: 0x00018D6C
		public IMySqlValue ReadValue(MySqlStream stream, long length, bool isNull)
		{
			if (isNull)
			{
				this.isNull = true;
				return this;
			}
			if (this.buffer == null)
			{
				this.buffer = new byte[8];
			}
			if (length == -1L)
			{
				length = stream.ReadFieldLength();
			}
			Array.Clear(this.buffer, 0, this.buffer.Length);
			for (long num = length - 1L; num >= 0L; num -= 1L)
			{
				this.buffer[(int)(checked((IntPtr)num))] = (byte)stream.ReadByte();
			}
			this.mValue = BitConverter.ToUInt64(this.buffer, 0);
			return this;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00019E04 File Offset: 0x00018E04
		public void SkipValue(MySqlStream stream)
		{
			long num = stream.ReadFieldLength();
			stream.SkipBytes((int)num);
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00019E20 File Offset: 0x00018E20
		public static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "BIT";
			dataRow["ProviderDbType"] = MySqlDbType.Bit;
			dataRow["ColumnSize"] = 64;
			dataRow["CreateFormat"] = "BIT";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = typeof(ulong).ToString();
			dataRow["IsAutoincrementable"] = false;
			dataRow["IsBestMatch"] = true;
			dataRow["IsCaseSensitive"] = false;
			dataRow["IsFixedLength"] = false;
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

		// Token: 0x040002E9 RID: 745
		private ulong mValue;

		// Token: 0x040002EA RID: 746
		private bool isNull;

		// Token: 0x040002EB RID: 747
		private byte[] buffer;
	}
}
