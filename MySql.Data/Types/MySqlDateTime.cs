using System;
using System.Data;
using System.Globalization;
using MySql.Data.Common;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000046 RID: 70
	public struct MySqlDateTime : IMySqlValue, IConvertible, IComparable
	{
		// Token: 0x060003D3 RID: 979 RVA: 0x00018F5C File Offset: 0x00017F5C
		public MySqlDateTime(int year, int month, int day, int hour, int minute, int second)
		{
			this = new MySqlDateTime(MySqlDbType.Datetime, year, month, day, hour, minute, second);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00018F6F File Offset: 0x00017F6F
		public MySqlDateTime(DateTime dt)
		{
			this = new MySqlDateTime(MySqlDbType.Datetime, dt);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00018F7C File Offset: 0x00017F7C
		public MySqlDateTime(MySqlDateTime mdt)
		{
			this.year = mdt.Year;
			this.month = mdt.Month;
			this.day = mdt.Day;
			this.hour = mdt.Hour;
			this.minute = mdt.Minute;
			this.second = mdt.Second;
			this.millisecond = 0;
			this.type = MySqlDbType.Datetime;
			this.isNull = false;
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00018FED File Offset: 0x00017FED
		public MySqlDateTime(string s)
		{
			this = new MySqlDateTime(MySqlDateTime.Parse(s));
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00018FFC File Offset: 0x00017FFC
		internal MySqlDateTime(MySqlDbType type, int year, int month, int day, int hour, int minute, int second)
		{
			this.isNull = false;
			this.type = type;
			this.year = year;
			this.month = month;
			this.day = day;
			this.hour = hour;
			this.minute = minute;
			this.second = second;
			this.millisecond = 0;
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0001904C File Offset: 0x0001804C
		internal MySqlDateTime(MySqlDbType type, bool isNull)
		{
			this = new MySqlDateTime(type, 0, 0, 0, 0, 0, 0);
			this.isNull = isNull;
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00019064 File Offset: 0x00018064
		internal MySqlDateTime(MySqlDbType type, DateTime val)
		{
			this = new MySqlDateTime(type, 0, 0, 0, 0, 0, 0);
			this.isNull = false;
			this.year = val.Year;
			this.month = val.Month;
			this.day = val.Day;
			this.hour = val.Hour;
			this.minute = val.Minute;
			this.second = val.Second;
			this.millisecond = val.Millisecond;
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060003DA RID: 986 RVA: 0x000190E0 File Offset: 0x000180E0
		public bool IsValidDateTime
		{
			get
			{
				return this.year != 0 && this.month != 0 && this.day != 0;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060003DB RID: 987 RVA: 0x00019100 File Offset: 0x00018100
		// (set) Token: 0x060003DC RID: 988 RVA: 0x00019108 File Offset: 0x00018108
		public int Year
		{
			get
			{
				return this.year;
			}
			set
			{
				this.year = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060003DD RID: 989 RVA: 0x00019111 File Offset: 0x00018111
		// (set) Token: 0x060003DE RID: 990 RVA: 0x00019119 File Offset: 0x00018119
		public int Month
		{
			get
			{
				return this.month;
			}
			set
			{
				this.month = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00019122 File Offset: 0x00018122
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x0001912A File Offset: 0x0001812A
		public int Day
		{
			get
			{
				return this.day;
			}
			set
			{
				this.day = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x00019133 File Offset: 0x00018133
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x0001913B File Offset: 0x0001813B
		public int Hour
		{
			get
			{
				return this.hour;
			}
			set
			{
				this.hour = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x00019144 File Offset: 0x00018144
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x0001914C File Offset: 0x0001814C
		public int Minute
		{
			get
			{
				return this.minute;
			}
			set
			{
				this.minute = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x00019155 File Offset: 0x00018155
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x0001915D File Offset: 0x0001815D
		public int Second
		{
			get
			{
				return this.second;
			}
			set
			{
				this.second = value;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x00019166 File Offset: 0x00018166
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x0001916E File Offset: 0x0001816E
		public int Millisecond
		{
			get
			{
				return this.millisecond;
			}
			set
			{
				this.millisecond = value;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x00019177 File Offset: 0x00018177
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x0001917F File Offset: 0x0001817F
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x00019187 File Offset: 0x00018187
		DbType IMySqlValue.DbType
		{
			get
			{
				if (this.type == MySqlDbType.Date || this.type == MySqlDbType.Newdate)
				{
					return DbType.Date;
				}
				return DbType.DateTime;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x000191A0 File Offset: 0x000181A0
		object IMySqlValue.Value
		{
			get
			{
				return this.GetDateTime();
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x000191AD File Offset: 0x000181AD
		public DateTime Value
		{
			get
			{
				return this.GetDateTime();
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x000191B5 File Offset: 0x000181B5
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(DateTime);
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x000191C4 File Offset: 0x000181C4
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				MySqlDbType mySqlDbType = this.type;
				if (mySqlDbType == MySqlDbType.Timestamp)
				{
					return "TIMESTAMP";
				}
				if (mySqlDbType == MySqlDbType.Date)
				{
					return "DATE";
				}
				if (mySqlDbType != MySqlDbType.Newdate)
				{
					return "DATETIME";
				}
				return "NEWDATE";
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00019200 File Offset: 0x00018200
		private void SerializeText(MySqlStream stream, MySqlDateTime value)
		{
			string text = string.Empty;
			if (this.type == MySqlDbType.Timestamp && !stream.Version.isAtLeast(4, 1, 0))
			{
				text = string.Format("{0:0000}{1:00}{2:00}{3:00}{4:00}{5:00}", new object[]
				{
					value.Year,
					value.Month,
					value.Day,
					value.Hour,
					value.Minute,
					value.Second
				});
			}
			else
			{
				text = string.Format("{0:0000}-{1:00}-{2:00}", value.Year, value.Month, value.Day);
				if (this.type != MySqlDbType.Date)
				{
					text = string.Format("{0}  {1:00}:{2:00}:{3:00}", new object[]
					{
						text,
						value.Hour,
						value.Minute,
						value.Second
					});
				}
			}
			stream.WriteStringNoNull("'" + text + "'");
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00019334 File Offset: 0x00018334
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object value, int length)
		{
			MySqlDateTime value2;
			if (value is DateTime)
			{
				value2 = new MySqlDateTime(this.type, (DateTime)value);
			}
			else if (value is string)
			{
				value2 = new MySqlDateTime(this.type, DateTime.Parse((string)value, CultureInfo.CurrentCulture));
			}
			else
			{
				if (!(value is MySqlDateTime))
				{
					throw new MySqlException("Unable to serialize date/time value.");
				}
				value2 = (MySqlDateTime)value;
			}
			if (!binary)
			{
				this.SerializeText(stream, value2);
				return;
			}
			if (this.type == MySqlDbType.Timestamp)
			{
				stream.WriteByte(11);
			}
			else
			{
				stream.WriteByte(7);
			}
			stream.WriteInteger((long)value2.Year, 2);
			stream.WriteByte((byte)value2.Month);
			stream.WriteByte((byte)value2.Day);
			if (this.type == MySqlDbType.Date)
			{
				stream.WriteByte(0);
				stream.WriteByte(0);
				stream.WriteByte(0);
			}
			else
			{
				stream.WriteByte((byte)value2.Hour);
				stream.WriteByte((byte)value2.Minute);
				stream.WriteByte((byte)value2.Second);
			}
			if (this.type == MySqlDbType.Timestamp)
			{
				stream.WriteInteger((long)value2.Millisecond, 4);
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00019458 File Offset: 0x00018458
		private MySqlDateTime Parse40Timestamp(string s)
		{
			int num = 0;
			this.year = (this.month = (this.day = 1));
			this.hour = (this.minute = (this.second = 0));
			if (s.Length == 14 || s.Length == 8)
			{
				this.year = int.Parse(s.Substring(num, 4));
				num += 4;
			}
			else
			{
				this.year = int.Parse(s.Substring(num, 2));
				num += 2;
				if (this.year >= 70)
				{
					this.year += 1900;
				}
				else
				{
					this.year += 2000;
				}
			}
			if (s.Length > 2)
			{
				this.month = int.Parse(s.Substring(num, 2));
				num += 2;
			}
			if (s.Length > 4)
			{
				this.day = int.Parse(s.Substring(num, 2));
				num += 2;
			}
			if (s.Length > 8)
			{
				this.hour = int.Parse(s.Substring(num, 2));
				this.minute = int.Parse(s.Substring(num + 2, 2));
				num += 4;
			}
			if (s.Length > 10)
			{
				this.second = int.Parse(s.Substring(num, 2));
			}
			return new MySqlDateTime(this.type, this.year, this.month, this.day, this.hour, this.minute, this.second);
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x000195D0 File Offset: 0x000185D0
		internal static MySqlDateTime Parse(string s)
		{
			return default(MySqlDateTime).ParseMySql(s, true);
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x000195F0 File Offset: 0x000185F0
		internal static MySqlDateTime Parse(string s, DBVersion version)
		{
			return default(MySqlDateTime).ParseMySql(s, version.isAtLeast(4, 1, 0));
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00019618 File Offset: 0x00018618
		private MySqlDateTime ParseMySql(string s, bool is41)
		{
			if (this.type == MySqlDbType.Timestamp && !is41)
			{
				return this.Parse40Timestamp(s);
			}
			string[] array = s.Split(new char[]
			{
				'-',
				' ',
				':',
				'/'
			});
			int num = int.Parse(array[0]);
			int num2 = int.Parse(array[1]);
			int num3 = int.Parse(array[2]);
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			if (array.Length > 3)
			{
				num4 = int.Parse(array[3]);
				num5 = int.Parse(array[4]);
				num6 = int.Parse(array[5]);
			}
			return new MySqlDateTime(this.type, num, num2, num3, num4, num5, num6);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x000196C0 File Offset: 0x000186C0
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlDateTime(this.type, true);
			}
			if (length >= 0L)
			{
				string s = stream.ReadString(length);
				return this.ParseMySql(s, stream.Version.isAtLeast(4, 1, 0));
			}
			long num = (long)stream.ReadByte();
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			if (num >= 4L)
			{
				num2 = stream.ReadInteger(2);
				num3 = stream.ReadByte();
				num4 = stream.ReadByte();
			}
			if (num > 4L)
			{
				num5 = stream.ReadByte();
				num6 = stream.ReadByte();
				num7 = stream.ReadByte();
			}
			if (num > 7L)
			{
				stream.ReadInteger(4);
			}
			return new MySqlDateTime(this.type, num2, num3, num4, num5, num6, num7);
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00019788 File Offset: 0x00018788
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			long num = (long)stream.ReadByte();
			stream.SkipBytes((int)num);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x000197A5 File Offset: 0x000187A5
		public DateTime GetDateTime()
		{
			if (!this.IsValidDateTime)
			{
				throw new MySqlConversionException("Unable to convert MySQL date/time value to System.DateTime");
			}
			return new DateTime(this.year, this.month, this.day, this.hour, this.minute, this.second);
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x000197E4 File Offset: 0x000187E4
		private string FormatDateCustom(string format, int monthVal, int dayVal, int yearVal)
		{
			format = format.Replace("MM", "{0:00}");
			format = format.Replace("M", "{0}");
			format = format.Replace("dd", "{1:00}");
			format = format.Replace("d", "{1}");
			format = format.Replace("yyyy", "{2:0000}");
			format = format.Replace("yy", "{3:00}");
			format = format.Replace("y", "{4:0}");
			int num = yearVal - yearVal / 1000 * 1000;
			num -= num / 100 * 100;
			int num2 = num - num / 10 * 10;
			return string.Format(format, new object[]
			{
				monthVal,
				dayVal,
				yearVal,
				num,
				num2
			});
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x000198D4 File Offset: 0x000188D4
		public override string ToString()
		{
			if (this.IsValidDateTime)
			{
				DateTime dateTime = new DateTime(this.year, this.month, this.day, this.hour, this.minute, this.second);
				if (this.type != MySqlDbType.Date)
				{
					return dateTime.ToString();
				}
				return dateTime.ToString("d");
			}
			else
			{
				string text = this.FormatDateCustom(CultureInfo.CurrentUICulture.DateTimeFormat.ShortDatePattern, this.month, this.day, this.year);
				if (this.type == MySqlDbType.Date)
				{
					return text;
				}
				DateTime dateTime2 = new DateTime(1, 2, 3, this.hour, this.minute, this.second);
				return string.Format("{0} {1}", text, dateTime2.ToLongTimeString());
			}
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0001999D File Offset: 0x0001899D
		public static explicit operator DateTime(MySqlDateTime val)
		{
			if (!val.IsValidDateTime)
			{
				return DateTime.MinValue;
			}
			return val.GetDateTime();
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x000199B8 File Offset: 0x000189B8
		internal static void SetDSInfo(DataTable dsTable)
		{
			string[] array = new string[]
			{
				"DATE",
				"DATETIME",
				"TIMESTAMP"
			};
			MySqlDbType[] array2 = new MySqlDbType[]
			{
				MySqlDbType.Date,
				MySqlDbType.Datetime,
				MySqlDbType.Timestamp
			};
			for (int i = 0; i < array.Length; i++)
			{
				DataRow dataRow = dsTable.NewRow();
				dataRow["TypeName"] = array[i];
				dataRow["ProviderDbType"] = array2[i];
				dataRow["ColumnSize"] = 0;
				dataRow["CreateFormat"] = array[i];
				dataRow["CreateParameters"] = null;
				dataRow["DataType"] = "System.DateTime";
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
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00019B9B File Offset: 0x00018B9B
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00019B9F File Offset: 0x00018B9F
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00019BA2 File Offset: 0x00018BA2
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00019BAD File Offset: 0x00018BAD
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return this.GetDateTime();
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00019BB5 File Offset: 0x00018BB5
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00019BBC File Offset: 0x00018BBC
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return false;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00019BBF File Offset: 0x00018BBF
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00019BC2 File Offset: 0x00018BC2
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00019BC5 File Offset: 0x00018BC5
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00019BC8 File Offset: 0x00018BC8
		string IConvertible.ToString(IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00019BCB File Offset: 0x00018BCB
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00019BCE File Offset: 0x00018BCE
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00019BD1 File Offset: 0x00018BD1
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00019BD5 File Offset: 0x00018BD5
		TypeCode IConvertible.GetTypeCode()
		{
			return TypeCode.Empty;
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00019BD8 File Offset: 0x00018BD8
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00019BE0 File Offset: 0x00018BE0
		object IConvertible.ToType(Type conversionType, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00019BE3 File Offset: 0x00018BE3
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00019BE8 File Offset: 0x00018BE8
		int IComparable.CompareTo(object obj)
		{
			MySqlDateTime mySqlDateTime = (MySqlDateTime)obj;
			if (this.Year < mySqlDateTime.Year)
			{
				return -1;
			}
			if (this.Year > mySqlDateTime.Year)
			{
				return 1;
			}
			if (this.Month < mySqlDateTime.Month)
			{
				return -1;
			}
			if (this.Month > mySqlDateTime.Month)
			{
				return 1;
			}
			if (this.Day < mySqlDateTime.Day)
			{
				return -1;
			}
			if (this.Day > mySqlDateTime.Day)
			{
				return 1;
			}
			if (this.Hour < mySqlDateTime.Hour)
			{
				return -1;
			}
			if (this.Hour > mySqlDateTime.Hour)
			{
				return 1;
			}
			if (this.Minute < mySqlDateTime.Minute)
			{
				return -1;
			}
			if (this.Minute > mySqlDateTime.Minute)
			{
				return 1;
			}
			if (this.Second < mySqlDateTime.Second)
			{
				return -1;
			}
			if (this.Second > mySqlDateTime.Second)
			{
				return 1;
			}
			if (this.Millisecond < mySqlDateTime.Millisecond)
			{
				return -1;
			}
			if (this.Millisecond > mySqlDateTime.Millisecond)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x040002E0 RID: 736
		private bool isNull;

		// Token: 0x040002E1 RID: 737
		private MySqlDbType type;

		// Token: 0x040002E2 RID: 738
		private int year;

		// Token: 0x040002E3 RID: 739
		private int month;

		// Token: 0x040002E4 RID: 740
		private int day;

		// Token: 0x040002E5 RID: 741
		private int hour;

		// Token: 0x040002E6 RID: 742
		private int minute;

		// Token: 0x040002E7 RID: 743
		private int second;

		// Token: 0x040002E8 RID: 744
		private int millisecond;
	}
}
