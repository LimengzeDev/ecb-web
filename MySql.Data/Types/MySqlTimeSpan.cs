using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x0200004E RID: 78
	internal struct MySqlTimeSpan : IMySqlValue
	{
		// Token: 0x06000447 RID: 1095 RVA: 0x0001C1F5 File Offset: 0x0001B1F5
		public MySqlTimeSpan(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = TimeSpan.MinValue;
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0001C209 File Offset: 0x0001B209
		public MySqlTimeSpan(TimeSpan val)
		{
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x0001C219 File Offset: 0x0001B219
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x0001C221 File Offset: 0x0001B221
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Time;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x0001C225 File Offset: 0x0001B225
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Time;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x0001C229 File Offset: 0x0001B229
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x0001C236 File Offset: 0x0001B236
		public TimeSpan Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0001C23E File Offset: 0x0001B23E
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(TimeSpan);
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x0001C24A File Offset: 0x0001B24A
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "TIME";
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0001C254 File Offset: 0x0001B254
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			if (!(val is TimeSpan))
			{
				throw new MySqlException("Only TimeSpan objects can be serialized by MySqlTimeSpan");
			}
			TimeSpan timeSpan = (TimeSpan)val;
			if (binary)
			{
				stream.WriteByte(8);
				stream.WriteByte((timeSpan.TotalSeconds < 0.0) ? 1 : 0);
				stream.WriteInteger((long)timeSpan.Days, 4);
				stream.WriteByte((byte)timeSpan.Hours);
				stream.WriteByte((byte)timeSpan.Minutes);
				stream.WriteByte((byte)timeSpan.Seconds);
				return;
			}
			stream.WriteStringNoNull(string.Format("'{0} {1:00}:{2:00}:{3:00}.{4}'", new object[]
			{
				timeSpan.Days,
				timeSpan.Hours,
				timeSpan.Minutes,
				timeSpan.Seconds,
				timeSpan.Milliseconds
			}));
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0001C340 File Offset: 0x0001B340
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlTimeSpan(true);
			}
			if (length >= 0L)
			{
				string s = stream.ReadString(length);
				this.ParseMySql(s, stream.Version.isAtLeast(4, 1, 0));
				return this;
			}
			long num = (long)stream.ReadByte();
			int num2 = 0;
			if (num > 0L)
			{
				num2 = stream.ReadByte();
			}
			this.isNull = false;
			if (num == 0L)
			{
				this.isNull = true;
			}
			else if (num == 5L)
			{
				this.mValue = new TimeSpan(stream.ReadInteger(4), 0, 0, 0);
			}
			else if (num == 8L)
			{
				this.mValue = new TimeSpan(stream.ReadInteger(4), stream.ReadByte(), stream.ReadByte(), stream.ReadByte());
			}
			else
			{
				this.mValue = new TimeSpan(stream.ReadInteger(4), stream.ReadByte(), stream.ReadByte(), stream.ReadByte(), stream.ReadInteger(4) / 1000000);
			}
			if (num2 == 1)
			{
				this.mValue = this.mValue.Negate();
			}
			return this;
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0001C450 File Offset: 0x0001B450
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			int len = stream.ReadByte();
			stream.SkipBytes(len);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0001C46C File Offset: 0x0001B46C
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "TIME";
			dataRow["ProviderDbType"] = MySqlDbType.Time;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "TIME";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.TimeSpan";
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

		// Token: 0x06000454 RID: 1108 RVA: 0x0001C5FC File Offset: 0x0001B5FC
		public override string ToString()
		{
			return string.Format("{0} {1:00}:{2:00}:{3:00}.{4}", new object[]
			{
				this.mValue.Days,
				this.mValue.Hours,
				this.mValue.Minutes,
				this.mValue.Seconds,
				this.mValue.Milliseconds
			});
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0001C67C File Offset: 0x0001B67C
		private void ParseMySql(string s, bool is41)
		{
			string[] array = s.Split(new char[]
			{
				':'
			});
			int num = int.Parse(array[0]);
			int num2 = int.Parse(array[1]);
			int num3 = int.Parse(array[2]);
			if (num < 0)
			{
				num2 *= -1;
				num3 *= -1;
			}
			int num4 = num / 24;
			num -= num4 * 24;
			this.mValue = new TimeSpan(num4, num, num2, num3, 0);
			this.isNull = false;
		}

		// Token: 0x0400031D RID: 797
		private TimeSpan mValue;

		// Token: 0x0400031E RID: 798
		private bool isNull;
	}
}
