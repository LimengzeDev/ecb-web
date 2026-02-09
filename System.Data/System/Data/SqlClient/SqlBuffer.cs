using System;
using System.Data.SqlTypes;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Data.SqlClient
{
	// Token: 0x020001A4 RID: 420
	internal sealed class SqlBuffer
	{
		// Token: 0x06001857 RID: 6231 RVA: 0x000AD7AC File Offset: 0x000ACBAC
		internal SqlBuffer()
		{
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x000AD7C0 File Offset: 0x000ACBC0
		private SqlBuffer(SqlBuffer value)
		{
			this._isNull = value._isNull;
			this._type = value._type;
			this._value = value._value;
			this._object = value._object;
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06001859 RID: 6233 RVA: 0x000AD804 File Offset: 0x000ACC04
		internal bool IsEmpty
		{
			get
			{
				return this._type == SqlBuffer.StorageType.Empty;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x0600185A RID: 6234 RVA: 0x000AD81C File Offset: 0x000ACC1C
		internal bool IsNull
		{
			get
			{
				return this._isNull;
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x0600185B RID: 6235 RVA: 0x000AD830 File Offset: 0x000ACC30
		internal SqlBuffer.StorageType VariantInternalStorageType
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x0600185C RID: 6236 RVA: 0x000AD844 File Offset: 0x000ACC44
		// (set) Token: 0x0600185D RID: 6237 RVA: 0x000AD878 File Offset: 0x000ACC78
		internal bool Boolean
		{
			get
			{
				this.ThrowIfNull();
				if (SqlBuffer.StorageType.Boolean == this._type)
				{
					return this._value._boolean;
				}
				return (bool)this.Value;
			}
			set
			{
				this._value._boolean = value;
				this._type = SqlBuffer.StorageType.Boolean;
				this._isNull = false;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x0600185E RID: 6238 RVA: 0x000AD8A0 File Offset: 0x000ACCA0
		// (set) Token: 0x0600185F RID: 6239 RVA: 0x000AD8D4 File Offset: 0x000ACCD4
		internal byte Byte
		{
			get
			{
				this.ThrowIfNull();
				if (SqlBuffer.StorageType.Byte == this._type)
				{
					return this._value._byte;
				}
				return (byte)this.Value;
			}
			set
			{
				this._value._byte = value;
				this._type = SqlBuffer.StorageType.Byte;
				this._isNull = false;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06001860 RID: 6240 RVA: 0x000AD8FC File Offset: 0x000ACCFC
		internal byte[] ByteArray
		{
			get
			{
				this.ThrowIfNull();
				return this.SqlBinary.Value;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06001861 RID: 6241 RVA: 0x000AD920 File Offset: 0x000ACD20
		internal DateTime DateTime
		{
			get
			{
				this.ThrowIfNull();
				if (SqlBuffer.StorageType.Date == this._type)
				{
					return DateTime.MinValue.AddDays((double)this._value._int32);
				}
				if (SqlBuffer.StorageType.DateTime2 == this._type)
				{
					return new DateTime(SqlBuffer.GetTicksFromDateTime2Info(this._value._dateTime2Info));
				}
				if (SqlBuffer.StorageType.DateTime == this._type)
				{
					return SqlDateTime.ToDateTime(this._value._dateTimeInfo.daypart, this._value._dateTimeInfo.timepart);
				}
				return (DateTime)this.Value;
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06001862 RID: 6242 RVA: 0x000AD9B4 File Offset: 0x000ACDB4
		internal decimal Decimal
		{
			get
			{
				this.ThrowIfNull();
				if (SqlBuffer.StorageType.Decimal == this._type)
				{
					if (this._value._numericInfo.data4 != 0 || this._value._numericInfo.scale > 28)
					{
						throw new OverflowException(SQLResource.ConversionOverflowMessage);
					}
					return new decimal(this._value._numericInfo.data1, this._value._numericInfo.data2, this._value._numericInfo.data3, !this._value._numericInfo.positive, this._value._numericInfo.scale);
				}
				else
				{
					if (SqlBuffer.StorageType.Money == this._type)
					{
						long num = this._value._int64;
						bool isNegative = false;
						if (num < 0L)
						{
							isNegative = true;
							num = -num;
						}
						return new decimal((int)(num & (long)((ulong)-1)), (int)(num >> 32), 0, isNegative, 4);
					}
					return (decimal)this.Value;
				}
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06001863 RID: 6243 RVA: 0x000ADAA0 File Offset: 0x000ACEA0
		// (set) Token: 0x06001864 RID: 6244 RVA: 0x000ADAD4 File Offset: 0x000ACED4
		internal double Double
		{
			get
			{
				this.ThrowIfNull();
				if (SqlBuffer.StorageType.Double == this._type)
				{
					return this._value._double;
				}
				return (double)this.Value;
			}
			set
			{
				this._value._double = value;
				this._type = SqlBuffer.StorageType.Double;
				this._isNull = false;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06001865 RID: 6245 RVA: 0x000ADAFC File Offset: 0x000ACEFC
		internal Guid Guid
		{
			get
			{
				this.ThrowIfNull();
				return this.SqlGuid.Value;
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06001866 RID: 6246 RVA: 0x000ADB20 File Offset: 0x000ACF20
		// (set) Token: 0x06001867 RID: 6247 RVA: 0x000ADB54 File Offset: 0x000ACF54
		internal short Int16
		{
			get
			{
				this.ThrowIfNull();
				if (SqlBuffer.StorageType.Int16 == this._type)
				{
					return this._value._int16;
				}
				return (short)this.Value;
			}
			set
			{
				this._value._int16 = value;
				this._type = SqlBuffer.StorageType.Int16;
				this._isNull = false;
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06001868 RID: 6248 RVA: 0x000ADB7C File Offset: 0x000ACF7C
		// (set) Token: 0x06001869 RID: 6249 RVA: 0x000ADBB0 File Offset: 0x000ACFB0
		internal int Int32
		{
			get
			{
				this.ThrowIfNull();
				if (SqlBuffer.StorageType.Int32 == this._type)
				{
					return this._value._int32;
				}
				return (int)this.Value;
			}
			set
			{
				this._value._int32 = value;
				this._type = SqlBuffer.StorageType.Int32;
				this._isNull = false;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x0600186A RID: 6250 RVA: 0x000ADBD8 File Offset: 0x000ACFD8
		// (set) Token: 0x0600186B RID: 6251 RVA: 0x000ADC0C File Offset: 0x000AD00C
		internal long Int64
		{
			get
			{
				this.ThrowIfNull();
				if (SqlBuffer.StorageType.Int64 == this._type)
				{
					return this._value._int64;
				}
				return (long)this.Value;
			}
			set
			{
				this._value._int64 = value;
				this._type = SqlBuffer.StorageType.Int64;
				this._isNull = false;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x0600186C RID: 6252 RVA: 0x000ADC34 File Offset: 0x000AD034
		// (set) Token: 0x0600186D RID: 6253 RVA: 0x000ADC68 File Offset: 0x000AD068
		internal float Single
		{
			get
			{
				this.ThrowIfNull();
				if (SqlBuffer.StorageType.Single == this._type)
				{
					return this._value._single;
				}
				return (float)this.Value;
			}
			set
			{
				this._value._single = value;
				this._type = SqlBuffer.StorageType.Single;
				this._isNull = false;
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x0600186E RID: 6254 RVA: 0x000ADC90 File Offset: 0x000AD090
		internal string String
		{
			get
			{
				this.ThrowIfNull();
				if (SqlBuffer.StorageType.String == this._type)
				{
					return (string)this._object;
				}
				if (SqlBuffer.StorageType.SqlCachedBuffer == this._type)
				{
					return ((SqlCachedBuffer)this._object).ToString();
				}
				return (string)this.Value;
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x0600186F RID: 6255 RVA: 0x000ADCE0 File Offset: 0x000AD0E0
		internal string KatmaiDateTimeString
		{
			get
			{
				this.ThrowIfNull();
				if (SqlBuffer.StorageType.Date == this._type)
				{
					return this.DateTime.ToString("yyyy-MM-dd", DateTimeFormatInfo.InvariantInfo);
				}
				if (SqlBuffer.StorageType.Time == this._type)
				{
					byte scale = this._value._timeInfo.scale;
					return new DateTime(this._value._timeInfo.ticks).ToString(SqlBuffer.__katmaiTimeFormatByScale[(int)scale], DateTimeFormatInfo.InvariantInfo);
				}
				if (SqlBuffer.StorageType.DateTime2 == this._type)
				{
					byte scale2 = this._value._dateTime2Info.timeInfo.scale;
					return this.DateTime.ToString(SqlBuffer.__katmaiDateTime2FormatByScale[(int)scale2], DateTimeFormatInfo.InvariantInfo);
				}
				if (SqlBuffer.StorageType.DateTimeOffset == this._type)
				{
					DateTimeOffset dateTimeOffset = this.DateTimeOffset;
					byte scale3 = this._value._dateTimeOffsetInfo.dateTime2Info.timeInfo.scale;
					return dateTimeOffset.ToString(SqlBuffer.__katmaiDateTimeOffsetFormatByScale[(int)scale3], DateTimeFormatInfo.InvariantInfo);
				}
				return (string)this.Value;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06001870 RID: 6256 RVA: 0x000ADDE4 File Offset: 0x000AD1E4
		internal SqlString KatmaiDateTimeSqlString
		{
			get
			{
				if (SqlBuffer.StorageType.Date != this._type && SqlBuffer.StorageType.Time != this._type && SqlBuffer.StorageType.DateTime2 != this._type && SqlBuffer.StorageType.DateTimeOffset != this._type)
				{
					return (SqlString)this.SqlValue;
				}
				if (this.IsNull)
				{
					return SqlString.Null;
				}
				return new SqlString(this.KatmaiDateTimeString);
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06001871 RID: 6257 RVA: 0x000ADE40 File Offset: 0x000AD240
		internal TimeSpan Time
		{
			get
			{
				this.ThrowIfNull();
				if (SqlBuffer.StorageType.Time == this._type)
				{
					return new TimeSpan(this._value._timeInfo.ticks);
				}
				return (TimeSpan)this.Value;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06001872 RID: 6258 RVA: 0x000ADE80 File Offset: 0x000AD280
		internal DateTimeOffset DateTimeOffset
		{
			get
			{
				this.ThrowIfNull();
				if (SqlBuffer.StorageType.DateTimeOffset == this._type)
				{
					TimeSpan offset = new TimeSpan(0, (int)this._value._dateTimeOffsetInfo.offset, 0);
					return new DateTimeOffset(SqlBuffer.GetTicksFromDateTime2Info(this._value._dateTimeOffsetInfo.dateTime2Info) + offset.Ticks, offset);
				}
				return (DateTimeOffset)this.Value;
			}
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x000ADEE8 File Offset: 0x000AD2E8
		private static long GetTicksFromDateTime2Info(SqlBuffer.DateTime2Info dateTime2Info)
		{
			return (long)dateTime2Info.date * 864000000000L + dateTime2Info.timeInfo.ticks;
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06001874 RID: 6260 RVA: 0x000ADF14 File Offset: 0x000AD314
		// (set) Token: 0x06001875 RID: 6261 RVA: 0x000ADF44 File Offset: 0x000AD344
		internal SqlBinary SqlBinary
		{
			get
			{
				if (SqlBuffer.StorageType.SqlBinary == this._type)
				{
					return (SqlBinary)this._object;
				}
				return (SqlBinary)this.SqlValue;
			}
			set
			{
				this._object = value;
				this._type = SqlBuffer.StorageType.SqlBinary;
				this._isNull = value.IsNull;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06001876 RID: 6262 RVA: 0x000ADF74 File Offset: 0x000AD374
		internal SqlBoolean SqlBoolean
		{
			get
			{
				if (SqlBuffer.StorageType.Boolean != this._type)
				{
					return (SqlBoolean)this.SqlValue;
				}
				if (this.IsNull)
				{
					return SqlBoolean.Null;
				}
				return new SqlBoolean(this._value._boolean);
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06001877 RID: 6263 RVA: 0x000ADFB4 File Offset: 0x000AD3B4
		internal SqlByte SqlByte
		{
			get
			{
				if (SqlBuffer.StorageType.Byte != this._type)
				{
					return (SqlByte)this.SqlValue;
				}
				if (this.IsNull)
				{
					return SqlByte.Null;
				}
				return new SqlByte(this._value._byte);
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06001878 RID: 6264 RVA: 0x000ADFF4 File Offset: 0x000AD3F4
		// (set) Token: 0x06001879 RID: 6265 RVA: 0x000AE030 File Offset: 0x000AD430
		internal SqlCachedBuffer SqlCachedBuffer
		{
			get
			{
				if (SqlBuffer.StorageType.SqlCachedBuffer != this._type)
				{
					return (SqlCachedBuffer)this.SqlValue;
				}
				if (this.IsNull)
				{
					return SqlCachedBuffer.Null;
				}
				return (SqlCachedBuffer)this._object;
			}
			set
			{
				this._object = value;
				this._type = SqlBuffer.StorageType.SqlCachedBuffer;
				this._isNull = value.IsNull;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x0600187A RID: 6266 RVA: 0x000AE058 File Offset: 0x000AD458
		// (set) Token: 0x0600187B RID: 6267 RVA: 0x000AE094 File Offset: 0x000AD494
		internal SqlXml SqlXml
		{
			get
			{
				if (SqlBuffer.StorageType.SqlXml != this._type)
				{
					return (SqlXml)this.SqlValue;
				}
				if (this.IsNull)
				{
					return SqlXml.Null;
				}
				return (SqlXml)this._object;
			}
			set
			{
				this._object = value;
				this._type = SqlBuffer.StorageType.SqlXml;
				this._isNull = value.IsNull;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x0600187C RID: 6268 RVA: 0x000AE0BC File Offset: 0x000AD4BC
		internal SqlDateTime SqlDateTime
		{
			get
			{
				if (SqlBuffer.StorageType.DateTime != this._type)
				{
					return (SqlDateTime)this.SqlValue;
				}
				if (this.IsNull)
				{
					return SqlDateTime.Null;
				}
				return new SqlDateTime(this._value._dateTimeInfo.daypart, this._value._dateTimeInfo.timepart);
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x0600187D RID: 6269 RVA: 0x000AE114 File Offset: 0x000AD514
		internal SqlDecimal SqlDecimal
		{
			get
			{
				if (SqlBuffer.StorageType.Decimal != this._type)
				{
					return (SqlDecimal)this.SqlValue;
				}
				if (this.IsNull)
				{
					return SqlDecimal.Null;
				}
				return new SqlDecimal(this._value._numericInfo.precision, this._value._numericInfo.scale, this._value._numericInfo.positive, this._value._numericInfo.data1, this._value._numericInfo.data2, this._value._numericInfo.data3, this._value._numericInfo.data4);
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x0600187E RID: 6270 RVA: 0x000AE1BC File Offset: 0x000AD5BC
		internal SqlDouble SqlDouble
		{
			get
			{
				if (SqlBuffer.StorageType.Double != this._type)
				{
					return (SqlDouble)this.SqlValue;
				}
				if (this.IsNull)
				{
					return SqlDouble.Null;
				}
				return new SqlDouble(this._value._double);
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x0600187F RID: 6271 RVA: 0x000AE1FC File Offset: 0x000AD5FC
		// (set) Token: 0x06001880 RID: 6272 RVA: 0x000AE22C File Offset: 0x000AD62C
		internal SqlGuid SqlGuid
		{
			get
			{
				if (SqlBuffer.StorageType.SqlGuid == this._type)
				{
					return (SqlGuid)this._object;
				}
				return (SqlGuid)this.SqlValue;
			}
			set
			{
				this._object = value;
				this._type = SqlBuffer.StorageType.SqlGuid;
				this._isNull = value.IsNull;
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06001881 RID: 6273 RVA: 0x000AE25C File Offset: 0x000AD65C
		internal SqlInt16 SqlInt16
		{
			get
			{
				if (SqlBuffer.StorageType.Int16 != this._type)
				{
					return (SqlInt16)this.SqlValue;
				}
				if (this.IsNull)
				{
					return SqlInt16.Null;
				}
				return new SqlInt16(this._value._int16);
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06001882 RID: 6274 RVA: 0x000AE29C File Offset: 0x000AD69C
		internal SqlInt32 SqlInt32
		{
			get
			{
				if (SqlBuffer.StorageType.Int32 != this._type)
				{
					return (SqlInt32)this.SqlValue;
				}
				if (this.IsNull)
				{
					return SqlInt32.Null;
				}
				return new SqlInt32(this._value._int32);
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06001883 RID: 6275 RVA: 0x000AE2DC File Offset: 0x000AD6DC
		internal SqlInt64 SqlInt64
		{
			get
			{
				if (SqlBuffer.StorageType.Int64 != this._type)
				{
					return (SqlInt64)this.SqlValue;
				}
				if (this.IsNull)
				{
					return SqlInt64.Null;
				}
				return new SqlInt64(this._value._int64);
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06001884 RID: 6276 RVA: 0x000AE31C File Offset: 0x000AD71C
		internal SqlMoney SqlMoney
		{
			get
			{
				if (SqlBuffer.StorageType.Money != this._type)
				{
					return (SqlMoney)this.SqlValue;
				}
				if (this.IsNull)
				{
					return SqlMoney.Null;
				}
				return new SqlMoney(this._value._int64, 1);
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06001885 RID: 6277 RVA: 0x000AE360 File Offset: 0x000AD760
		internal SqlSingle SqlSingle
		{
			get
			{
				if (SqlBuffer.StorageType.Single != this._type)
				{
					return (SqlSingle)this.SqlValue;
				}
				if (this.IsNull)
				{
					return SqlSingle.Null;
				}
				return new SqlSingle(this._value._single);
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06001886 RID: 6278 RVA: 0x000AE3A4 File Offset: 0x000AD7A4
		internal SqlString SqlString
		{
			get
			{
				if (SqlBuffer.StorageType.String == this._type)
				{
					if (this.IsNull)
					{
						return SqlString.Null;
					}
					return new SqlString((string)this._object);
				}
				else
				{
					if (SqlBuffer.StorageType.SqlCachedBuffer != this._type)
					{
						return (SqlString)this.SqlValue;
					}
					SqlCachedBuffer sqlCachedBuffer = (SqlCachedBuffer)this._object;
					if (sqlCachedBuffer.IsNull)
					{
						return SqlString.Null;
					}
					return sqlCachedBuffer.ToSqlString();
				}
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06001887 RID: 6279 RVA: 0x000AE410 File Offset: 0x000AD810
		internal object SqlValue
		{
			get
			{
				switch (this._type)
				{
				case SqlBuffer.StorageType.Empty:
					return DBNull.Value;
				case SqlBuffer.StorageType.Boolean:
					return this.SqlBoolean;
				case SqlBuffer.StorageType.Byte:
					return this.SqlByte;
				case SqlBuffer.StorageType.DateTime:
					return this.SqlDateTime;
				case SqlBuffer.StorageType.Decimal:
					return this.SqlDecimal;
				case SqlBuffer.StorageType.Double:
					return this.SqlDouble;
				case SqlBuffer.StorageType.Int16:
					return this.SqlInt16;
				case SqlBuffer.StorageType.Int32:
					return this.SqlInt32;
				case SqlBuffer.StorageType.Int64:
					return this.SqlInt64;
				case SqlBuffer.StorageType.Money:
					return this.SqlMoney;
				case SqlBuffer.StorageType.Single:
					return this.SqlSingle;
				case SqlBuffer.StorageType.String:
					return this.SqlString;
				case SqlBuffer.StorageType.SqlBinary:
				case SqlBuffer.StorageType.SqlGuid:
					return this._object;
				case SqlBuffer.StorageType.SqlCachedBuffer:
				{
					SqlCachedBuffer sqlCachedBuffer = (SqlCachedBuffer)this._object;
					if (sqlCachedBuffer.IsNull)
					{
						return SqlXml.Null;
					}
					return sqlCachedBuffer.ToSqlXml();
				}
				case SqlBuffer.StorageType.SqlXml:
					if (this._isNull)
					{
						return SqlXml.Null;
					}
					return (SqlXml)this._object;
				case SqlBuffer.StorageType.Date:
				case SqlBuffer.StorageType.DateTime2:
					if (this._isNull)
					{
						return DBNull.Value;
					}
					return this.DateTime;
				case SqlBuffer.StorageType.DateTimeOffset:
					if (this._isNull)
					{
						return DBNull.Value;
					}
					return this.DateTimeOffset;
				case SqlBuffer.StorageType.Time:
					if (this._isNull)
					{
						return DBNull.Value;
					}
					return this.Time;
				default:
					return null;
				}
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06001888 RID: 6280 RVA: 0x000AE59C File Offset: 0x000AD99C
		internal object Value
		{
			get
			{
				if (this.IsNull)
				{
					return DBNull.Value;
				}
				switch (this._type)
				{
				case SqlBuffer.StorageType.Empty:
					return DBNull.Value;
				case SqlBuffer.StorageType.Boolean:
					return this.Boolean;
				case SqlBuffer.StorageType.Byte:
					return this.Byte;
				case SqlBuffer.StorageType.DateTime:
					return this.DateTime;
				case SqlBuffer.StorageType.Decimal:
					return this.Decimal;
				case SqlBuffer.StorageType.Double:
					return this.Double;
				case SqlBuffer.StorageType.Int16:
					return this.Int16;
				case SqlBuffer.StorageType.Int32:
					return this.Int32;
				case SqlBuffer.StorageType.Int64:
					return this.Int64;
				case SqlBuffer.StorageType.Money:
					return this.Decimal;
				case SqlBuffer.StorageType.Single:
					return this.Single;
				case SqlBuffer.StorageType.String:
					return this.String;
				case SqlBuffer.StorageType.SqlBinary:
					return this.ByteArray;
				case SqlBuffer.StorageType.SqlCachedBuffer:
					return ((SqlCachedBuffer)this._object).ToString();
				case SqlBuffer.StorageType.SqlGuid:
					return this.Guid;
				case SqlBuffer.StorageType.SqlXml:
				{
					SqlXml sqlXml = (SqlXml)this._object;
					return sqlXml.Value;
				}
				case SqlBuffer.StorageType.Date:
					return this.DateTime;
				case SqlBuffer.StorageType.DateTime2:
					return this.DateTime;
				case SqlBuffer.StorageType.DateTimeOffset:
					return this.DateTimeOffset;
				case SqlBuffer.StorageType.Time:
					return this.Time;
				default:
					return null;
				}
			}
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x000AE708 File Offset: 0x000ADB08
		internal Type GetTypeFromStorageType(bool isSqlType)
		{
			if (isSqlType)
			{
				switch (this._type)
				{
				case SqlBuffer.StorageType.Empty:
					return null;
				case SqlBuffer.StorageType.Boolean:
					return typeof(SqlBoolean);
				case SqlBuffer.StorageType.Byte:
					return typeof(SqlByte);
				case SqlBuffer.StorageType.DateTime:
					return typeof(SqlDateTime);
				case SqlBuffer.StorageType.Decimal:
					return typeof(SqlDecimal);
				case SqlBuffer.StorageType.Double:
					return typeof(SqlDouble);
				case SqlBuffer.StorageType.Int16:
					return typeof(SqlInt16);
				case SqlBuffer.StorageType.Int32:
					return typeof(SqlInt32);
				case SqlBuffer.StorageType.Int64:
					return typeof(SqlInt64);
				case SqlBuffer.StorageType.Money:
					return typeof(SqlMoney);
				case SqlBuffer.StorageType.Single:
					return typeof(SqlSingle);
				case SqlBuffer.StorageType.String:
					return typeof(SqlString);
				case SqlBuffer.StorageType.SqlBinary:
					return typeof(object);
				case SqlBuffer.StorageType.SqlCachedBuffer:
					return typeof(SqlString);
				case SqlBuffer.StorageType.SqlGuid:
					return typeof(object);
				case SqlBuffer.StorageType.SqlXml:
					return typeof(SqlXml);
				}
			}
			else
			{
				switch (this._type)
				{
				case SqlBuffer.StorageType.Empty:
					return null;
				case SqlBuffer.StorageType.Boolean:
					return typeof(bool);
				case SqlBuffer.StorageType.Byte:
					return typeof(byte);
				case SqlBuffer.StorageType.DateTime:
					return typeof(DateTime);
				case SqlBuffer.StorageType.Decimal:
					return typeof(decimal);
				case SqlBuffer.StorageType.Double:
					return typeof(double);
				case SqlBuffer.StorageType.Int16:
					return typeof(short);
				case SqlBuffer.StorageType.Int32:
					return typeof(int);
				case SqlBuffer.StorageType.Int64:
					return typeof(long);
				case SqlBuffer.StorageType.Money:
					return typeof(decimal);
				case SqlBuffer.StorageType.Single:
					return typeof(float);
				case SqlBuffer.StorageType.String:
					return typeof(string);
				case SqlBuffer.StorageType.SqlBinary:
					return typeof(byte[]);
				case SqlBuffer.StorageType.SqlCachedBuffer:
					return typeof(string);
				case SqlBuffer.StorageType.SqlGuid:
					return typeof(Guid);
				case SqlBuffer.StorageType.SqlXml:
					return typeof(string);
				}
			}
			return null;
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x000AE910 File Offset: 0x000ADD10
		internal static SqlBuffer[] CreateBufferArray(int length)
		{
			SqlBuffer[] array = new SqlBuffer[length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new SqlBuffer();
			}
			return array;
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x000AE93C File Offset: 0x000ADD3C
		internal static SqlBuffer[] CloneBufferArray(SqlBuffer[] values)
		{
			SqlBuffer[] array = new SqlBuffer[values.Length];
			for (int i = 0; i < values.Length; i++)
			{
				array[i] = new SqlBuffer(values[i]);
			}
			return array;
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x000AE96C File Offset: 0x000ADD6C
		internal static void Clear(SqlBuffer[] values)
		{
			if (values != null)
			{
				for (int i = 0; i < values.Length; i++)
				{
					values[i].Clear();
				}
			}
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x000AE994 File Offset: 0x000ADD94
		internal void Clear()
		{
			this._isNull = false;
			this._type = SqlBuffer.StorageType.Empty;
			this._object = null;
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x000AE9B8 File Offset: 0x000ADDB8
		internal void SetToDateTime(int daypart, int timepart)
		{
			this._value._dateTimeInfo.daypart = daypart;
			this._value._dateTimeInfo.timepart = timepart;
			this._type = SqlBuffer.StorageType.DateTime;
			this._isNull = false;
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x000AE9F8 File Offset: 0x000ADDF8
		internal void SetToDecimal(byte precision, byte scale, bool positive, int[] bits)
		{
			this._value._numericInfo.precision = precision;
			this._value._numericInfo.scale = scale;
			this._value._numericInfo.positive = positive;
			this._value._numericInfo.data1 = bits[0];
			this._value._numericInfo.data2 = bits[1];
			this._value._numericInfo.data3 = bits[2];
			this._value._numericInfo.data4 = bits[3];
			this._type = SqlBuffer.StorageType.Decimal;
			this._isNull = false;
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x000AEA98 File Offset: 0x000ADE98
		internal void SetToMoney(long value)
		{
			this._value._int64 = value;
			this._type = SqlBuffer.StorageType.Money;
			this._isNull = false;
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x000AEAC0 File Offset: 0x000ADEC0
		internal void SetToNullOfType(SqlBuffer.StorageType storageType)
		{
			this._type = storageType;
			this._isNull = true;
			this._object = null;
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x000AEAE4 File Offset: 0x000ADEE4
		internal void SetToString(string value)
		{
			this._object = value;
			this._type = SqlBuffer.StorageType.String;
			this._isNull = false;
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x000AEB08 File Offset: 0x000ADF08
		internal void SetToDate(byte[] bytes)
		{
			this._type = SqlBuffer.StorageType.Date;
			this._value._int32 = SqlBuffer.GetDateFromByteArray(bytes, 0);
			this._isNull = false;
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x000AEB38 File Offset: 0x000ADF38
		internal void SetToDate(DateTime date)
		{
			this._type = SqlBuffer.StorageType.Date;
			this._value._int32 = date.Subtract(DateTime.MinValue).Days;
			this._isNull = false;
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x000AEB74 File Offset: 0x000ADF74
		internal void SetToTime(byte[] bytes, int length, byte scale, byte denormalizedScale)
		{
			this._type = SqlBuffer.StorageType.Time;
			SqlBuffer.FillInTimeInfo(ref this._value._timeInfo, bytes, length, scale, denormalizedScale);
			this._isNull = false;
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x000AEBA8 File Offset: 0x000ADFA8
		internal void SetToTime(TimeSpan timeSpan, byte scale)
		{
			this._type = SqlBuffer.StorageType.Time;
			this._value._timeInfo.ticks = timeSpan.Ticks;
			this._value._timeInfo.scale = scale;
			this._isNull = false;
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x000AEBEC File Offset: 0x000ADFEC
		internal void SetToDateTime2(byte[] bytes, int length, byte scale, byte denormalizedScale)
		{
			this._type = SqlBuffer.StorageType.DateTime2;
			SqlBuffer.FillInTimeInfo(ref this._value._dateTime2Info.timeInfo, bytes, length - 3, scale, denormalizedScale);
			this._value._dateTime2Info.date = SqlBuffer.GetDateFromByteArray(bytes, length - 3);
			this._isNull = false;
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x000AEC40 File Offset: 0x000AE040
		internal void SetToDateTime2(DateTime dateTime, byte scale)
		{
			this._type = SqlBuffer.StorageType.DateTime2;
			this._value._dateTime2Info.timeInfo.ticks = dateTime.TimeOfDay.Ticks;
			this._value._dateTime2Info.timeInfo.scale = scale;
			this._value._dateTime2Info.date = dateTime.Subtract(DateTime.MinValue).Days;
			this._isNull = false;
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x000AECBC File Offset: 0x000AE0BC
		internal void SetToDateTimeOffset(byte[] bytes, int length, byte scale, byte denormalizedScale)
		{
			this._type = SqlBuffer.StorageType.DateTimeOffset;
			SqlBuffer.FillInTimeInfo(ref this._value._dateTimeOffsetInfo.dateTime2Info.timeInfo, bytes, length - 5, scale, denormalizedScale);
			this._value._dateTimeOffsetInfo.dateTime2Info.date = SqlBuffer.GetDateFromByteArray(bytes, length - 5);
			this._value._dateTimeOffsetInfo.offset = (short)((int)bytes[length - 2] + ((int)bytes[length - 1] << 8));
			this._isNull = false;
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x000AED38 File Offset: 0x000AE138
		internal void SetToDateTimeOffset(DateTimeOffset dateTimeOffset, byte scale)
		{
			this._type = SqlBuffer.StorageType.DateTimeOffset;
			DateTime utcDateTime = dateTimeOffset.UtcDateTime;
			this._value._dateTimeOffsetInfo.dateTime2Info.timeInfo.ticks = utcDateTime.TimeOfDay.Ticks;
			this._value._dateTimeOffsetInfo.dateTime2Info.timeInfo.scale = scale;
			this._value._dateTimeOffsetInfo.dateTime2Info.date = utcDateTime.Subtract(DateTime.MinValue).Days;
			this._value._dateTimeOffsetInfo.offset = (short)dateTimeOffset.Offset.TotalMinutes;
			this._isNull = false;
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x000AEDEC File Offset: 0x000AE1EC
		private static void FillInTimeInfo(ref SqlBuffer.TimeInfo timeInfo, byte[] timeBytes, int length, byte scale, byte denormalizedScale)
		{
			long num = (long)((ulong)timeBytes[0] + ((ulong)timeBytes[1] << 8) + ((ulong)timeBytes[2] << 16));
			if (length > 3)
			{
				num += (long)((long)((ulong)timeBytes[3]) << 24);
			}
			if (length > 4)
			{
				num += (long)((long)((ulong)timeBytes[4]) << 32);
			}
			timeInfo.ticks = num * TdsEnums.TICKS_FROM_SCALE[(int)scale];
			timeInfo.scale = denormalizedScale;
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x000AEE40 File Offset: 0x000AE240
		private static int GetDateFromByteArray(byte[] buf, int offset)
		{
			return (int)buf[offset] + ((int)buf[offset + 1] << 8) + ((int)buf[offset + 2] << 16);
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x000AEE64 File Offset: 0x000AE264
		private void ThrowIfNull()
		{
			if (this.IsNull)
			{
				throw new SqlNullValueException();
			}
		}

		// Token: 0x04000EA9 RID: 3753
		private bool _isNull;

		// Token: 0x04000EAA RID: 3754
		private SqlBuffer.StorageType _type;

		// Token: 0x04000EAB RID: 3755
		private SqlBuffer.Storage _value;

		// Token: 0x04000EAC RID: 3756
		private object _object;

		// Token: 0x04000EAD RID: 3757
		private static string[] __katmaiDateTimeOffsetFormatByScale = new string[]
		{
			"yyyy-MM-dd HH:mm:ss zzz",
			"yyyy-MM-dd HH:mm:ss.f zzz",
			"yyyy-MM-dd HH:mm:ss.ff zzz",
			"yyyy-MM-dd HH:mm:ss.fff zzz",
			"yyyy-MM-dd HH:mm:ss.ffff zzz",
			"yyyy-MM-dd HH:mm:ss.fffff zzz",
			"yyyy-MM-dd HH:mm:ss.ffffff zzz",
			"yyyy-MM-dd HH:mm:ss.fffffff zzz"
		};

		// Token: 0x04000EAE RID: 3758
		private static string[] __katmaiDateTime2FormatByScale = new string[]
		{
			"yyyy-MM-dd HH:mm:ss",
			"yyyy-MM-dd HH:mm:ss.f",
			"yyyy-MM-dd HH:mm:ss.ff",
			"yyyy-MM-dd HH:mm:ss.fff",
			"yyyy-MM-dd HH:mm:ss.ffff",
			"yyyy-MM-dd HH:mm:ss.fffff",
			"yyyy-MM-dd HH:mm:ss.ffffff",
			"yyyy-MM-dd HH:mm:ss.fffffff"
		};

		// Token: 0x04000EAF RID: 3759
		private static string[] __katmaiTimeFormatByScale = new string[]
		{
			"HH:mm:ss",
			"HH:mm:ss.f",
			"HH:mm:ss.ff",
			"HH:mm:ss.fff",
			"HH:mm:ss.ffff",
			"HH:mm:ss.fffff",
			"HH:mm:ss.ffffff",
			"HH:mm:ss.fffffff"
		};

		// Token: 0x02000375 RID: 885
		internal enum StorageType
		{
			// Token: 0x04001F32 RID: 7986
			Empty,
			// Token: 0x04001F33 RID: 7987
			Boolean,
			// Token: 0x04001F34 RID: 7988
			Byte,
			// Token: 0x04001F35 RID: 7989
			DateTime,
			// Token: 0x04001F36 RID: 7990
			Decimal,
			// Token: 0x04001F37 RID: 7991
			Double,
			// Token: 0x04001F38 RID: 7992
			Int16,
			// Token: 0x04001F39 RID: 7993
			Int32,
			// Token: 0x04001F3A RID: 7994
			Int64,
			// Token: 0x04001F3B RID: 7995
			Money,
			// Token: 0x04001F3C RID: 7996
			Single,
			// Token: 0x04001F3D RID: 7997
			String,
			// Token: 0x04001F3E RID: 7998
			SqlBinary,
			// Token: 0x04001F3F RID: 7999
			SqlCachedBuffer,
			// Token: 0x04001F40 RID: 8000
			SqlGuid,
			// Token: 0x04001F41 RID: 8001
			SqlXml,
			// Token: 0x04001F42 RID: 8002
			Date,
			// Token: 0x04001F43 RID: 8003
			DateTime2,
			// Token: 0x04001F44 RID: 8004
			DateTimeOffset,
			// Token: 0x04001F45 RID: 8005
			Time
		}

		// Token: 0x02000376 RID: 886
		internal struct DateTimeInfo
		{
			// Token: 0x04001F46 RID: 8006
			internal int daypart;

			// Token: 0x04001F47 RID: 8007
			internal int timepart;
		}

		// Token: 0x02000377 RID: 887
		internal struct NumericInfo
		{
			// Token: 0x04001F48 RID: 8008
			internal int data1;

			// Token: 0x04001F49 RID: 8009
			internal int data2;

			// Token: 0x04001F4A RID: 8010
			internal int data3;

			// Token: 0x04001F4B RID: 8011
			internal int data4;

			// Token: 0x04001F4C RID: 8012
			internal byte precision;

			// Token: 0x04001F4D RID: 8013
			internal byte scale;

			// Token: 0x04001F4E RID: 8014
			internal bool positive;
		}

		// Token: 0x02000378 RID: 888
		internal struct TimeInfo
		{
			// Token: 0x04001F4F RID: 8015
			internal long ticks;

			// Token: 0x04001F50 RID: 8016
			internal byte scale;
		}

		// Token: 0x02000379 RID: 889
		internal struct DateTime2Info
		{
			// Token: 0x04001F51 RID: 8017
			internal int date;

			// Token: 0x04001F52 RID: 8018
			internal SqlBuffer.TimeInfo timeInfo;
		}

		// Token: 0x0200037A RID: 890
		internal struct DateTimeOffsetInfo
		{
			// Token: 0x04001F53 RID: 8019
			internal SqlBuffer.DateTime2Info dateTime2Info;

			// Token: 0x04001F54 RID: 8020
			internal short offset;
		}

		// Token: 0x0200037B RID: 891
		[StructLayout(LayoutKind.Explicit)]
		internal struct Storage
		{
			// Token: 0x04001F55 RID: 8021
			[FieldOffset(0)]
			internal bool _boolean;

			// Token: 0x04001F56 RID: 8022
			[FieldOffset(0)]
			internal byte _byte;

			// Token: 0x04001F57 RID: 8023
			[FieldOffset(0)]
			internal SqlBuffer.DateTimeInfo _dateTimeInfo;

			// Token: 0x04001F58 RID: 8024
			[FieldOffset(0)]
			internal double _double;

			// Token: 0x04001F59 RID: 8025
			[FieldOffset(0)]
			internal SqlBuffer.NumericInfo _numericInfo;

			// Token: 0x04001F5A RID: 8026
			[FieldOffset(0)]
			internal short _int16;

			// Token: 0x04001F5B RID: 8027
			[FieldOffset(0)]
			internal int _int32;

			// Token: 0x04001F5C RID: 8028
			[FieldOffset(0)]
			internal long _int64;

			// Token: 0x04001F5D RID: 8029
			[FieldOffset(0)]
			internal float _single;

			// Token: 0x04001F5E RID: 8030
			[FieldOffset(0)]
			internal SqlBuffer.TimeInfo _timeInfo;

			// Token: 0x04001F5F RID: 8031
			[FieldOffset(0)]
			internal SqlBuffer.DateTime2Info _dateTime2Info;

			// Token: 0x04001F60 RID: 8032
			[FieldOffset(0)]
			internal SqlBuffer.DateTimeOffsetInfo _dateTimeOffsetInfo;
		}
	}
}
