using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000022 RID: 34
	[TypeConverter(typeof(MySqlParameterConverter))]
	public sealed class MySqlParameter : DbParameter, IDbDataParameter, IDataParameter, ICloneable
	{
		// Token: 0x06000146 RID: 326 RVA: 0x00008D8B File Offset: 0x00007D8B
		public MySqlParameter()
		{
			this.inferType = true;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00008DAC File Offset: 0x00007DAC
		public MySqlParameter(string parameterName, object value) : this()
		{
			this.ParameterName = parameterName;
			this.Value = value;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00008DC2 File Offset: 0x00007DC2
		public MySqlParameter(string parameterName, MySqlDbType dbType) : this(parameterName, null)
		{
			this.MySqlDbType = dbType;
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00008DD3 File Offset: 0x00007DD3
		public MySqlParameter(string parameterName, MySqlDbType dbType, int size) : this(parameterName, dbType)
		{
			this.size = size;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00008DE4 File Offset: 0x00007DE4
		public MySqlParameter(string parameterName, MySqlDbType dbType, int size, string sourceColumn) : this(parameterName, dbType)
		{
			this.size = size;
			this.direction = ParameterDirection.Input;
			this.sourceColumn = sourceColumn;
			this.sourceVersion = DataRowVersion.Current;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00008E0F File Offset: 0x00007E0F
		internal MySqlParameter(string name, MySqlDbType type, ParameterDirection dir, string col, DataRowVersion ver, object val) : this(name, type)
		{
			this.direction = dir;
			this.sourceColumn = col;
			this.sourceVersion = ver;
			this.Value = val;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00008E38 File Offset: 0x00007E38
		public MySqlParameter(string parameterName, MySqlDbType dbType, int size, ParameterDirection direction, bool isNullable, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, object value) : this(parameterName, dbType, size, sourceColumn)
		{
			this.direction = direction;
			this.sourceVersion = sourceVersion;
			this.Value = value;
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00008E5D File Offset: 0x00007E5D
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00008E65 File Offset: 0x00007E65
		internal MySqlParameterCollection Collection
		{
			get
			{
				return this.collection;
			}
			set
			{
				this.collection = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00008E6E File Offset: 0x00007E6E
		internal bool TypeHasBeenSet
		{
			get
			{
				return !this.inferType;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00008E79 File Offset: 0x00007E79
		// (set) Token: 0x06000151 RID: 337 RVA: 0x00008E81 File Offset: 0x00007E81
		public override DbType DbType
		{
			get
			{
				return this.dbType;
			}
			set
			{
				this.SetDbType(value);
				this.inferType = false;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00008E91 File Offset: 0x00007E91
		// (set) Token: 0x06000153 RID: 339 RVA: 0x00008E99 File Offset: 0x00007E99
		[Category("Data")]
		public override ParameterDirection Direction
		{
			get
			{
				return this.direction;
			}
			set
			{
				this.direction = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00008EA2 File Offset: 0x00007EA2
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00008EAA File Offset: 0x00007EAA
		[Browsable(false)]
		public override bool IsNullable
		{
			get
			{
				return this.isNullable;
			}
			set
			{
				this.isNullable = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00008EB3 File Offset: 0x00007EB3
		// (set) Token: 0x06000157 RID: 343 RVA: 0x00008EBB File Offset: 0x00007EBB
		[Category("Data")]
		[DbProviderSpecificTypeProperty(true)]
		public MySqlDbType MySqlDbType
		{
			get
			{
				return this.mySqlDbType;
			}
			set
			{
				this.SetMySqlDbType(value);
				this.inferType = false;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00008ECB File Offset: 0x00007ECB
		// (set) Token: 0x06000159 RID: 345 RVA: 0x00008ED3 File Offset: 0x00007ED3
		[Category("Misc")]
		public override string ParameterName
		{
			get
			{
				return this.paramName;
			}
			set
			{
				if (this.collection != null)
				{
					this.collection.ParameterNameChanged(this, this.paramName, value);
				}
				this.paramName = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00008EF7 File Offset: 0x00007EF7
		// (set) Token: 0x0600015B RID: 347 RVA: 0x00008EFF File Offset: 0x00007EFF
		[Category("Data")]
		public new byte Precision
		{
			get
			{
				return this.precision;
			}
			set
			{
				this.precision = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600015C RID: 348 RVA: 0x00008F08 File Offset: 0x00007F08
		// (set) Token: 0x0600015D RID: 349 RVA: 0x00008F10 File Offset: 0x00007F10
		[Category("Data")]
		public new byte Scale
		{
			get
			{
				return this.scale;
			}
			set
			{
				this.scale = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00008F19 File Offset: 0x00007F19
		// (set) Token: 0x0600015F RID: 351 RVA: 0x00008F21 File Offset: 0x00007F21
		[Category("Data")]
		public override int Size
		{
			get
			{
				return this.size;
			}
			set
			{
				this.size = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00008F2A File Offset: 0x00007F2A
		// (set) Token: 0x06000161 RID: 353 RVA: 0x00008F32 File Offset: 0x00007F32
		[Category("Data")]
		public override string SourceColumn
		{
			get
			{
				return this.sourceColumn;
			}
			set
			{
				this.sourceColumn = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00008F3B File Offset: 0x00007F3B
		// (set) Token: 0x06000163 RID: 355 RVA: 0x00008F43 File Offset: 0x00007F43
		[Category("Data")]
		public override DataRowVersion SourceVersion
		{
			get
			{
				return this.sourceVersion;
			}
			set
			{
				this.sourceVersion = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00008F4C File Offset: 0x00007F4C
		// (set) Token: 0x06000165 RID: 357 RVA: 0x00008F54 File Offset: 0x00007F54
		[Category("Data")]
		[TypeConverter(typeof(StringConverter))]
		public override object Value
		{
			get
			{
				return this.paramValue;
			}
			set
			{
				this.paramValue = value;
				if (value is byte[])
				{
					this.size = (value as byte[]).Length;
				}
				else if (value is string)
				{
					this.size = (value as string).Length;
				}
				if (this.inferType)
				{
					this.SetTypeFromValue();
				}
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00008FA7 File Offset: 0x00007FA7
		public override string ToString()
		{
			return this.paramName;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00008FB0 File Offset: 0x00007FB0
		internal int GetPSType()
		{
			MySqlDbType mySqlDbType = this.mySqlDbType;
			if (mySqlDbType != MySqlDbType.Bit)
			{
				switch (mySqlDbType)
				{
				case MySqlDbType.UByte:
					return 32769;
				case MySqlDbType.UInt16:
					return 32770;
				case MySqlDbType.UInt32:
					return 32771;
				case MySqlDbType.UInt64:
					return 32776;
				case MySqlDbType.UInt24:
					return 32771;
				}
				return (int)this.mySqlDbType;
			}
			return 32776;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00009028 File Offset: 0x00008028
		internal void Serialize(MySqlStream stream, bool binary)
		{
			IMySqlValue imySqlValue = MySqlField.GetIMySqlValue(this.mySqlDbType);
			if (!binary && (this.paramValue == null || this.paramValue == DBNull.Value))
			{
				stream.WriteStringNoNull("NULL");
				return;
			}
			imySqlValue.WriteValue(stream, binary, this.paramValue, this.size);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000907C File Offset: 0x0000807C
		private void SetMySqlDbType(MySqlDbType mysql_dbtype)
		{
			this.mySqlDbType = mysql_dbtype;
			MySqlDbType mySqlDbType = this.mySqlDbType;
			switch (mySqlDbType)
			{
			case MySqlDbType.Decimal:
				this.dbType = DbType.Decimal;
				return;
			case MySqlDbType.Byte:
				this.dbType = DbType.SByte;
				return;
			case MySqlDbType.Int16:
				this.dbType = DbType.Int16;
				return;
			case MySqlDbType.Int32:
			case MySqlDbType.Int24:
				this.dbType = DbType.Int32;
				return;
			case MySqlDbType.Float:
				this.dbType = DbType.Single;
				return;
			case MySqlDbType.Double:
				this.dbType = DbType.Double;
				return;
			case (MySqlDbType)6:
			case MySqlDbType.VarString:
				break;
			case MySqlDbType.Timestamp:
			case MySqlDbType.Datetime:
				this.dbType = DbType.DateTime;
				return;
			case MySqlDbType.Int64:
				this.dbType = DbType.Int64;
				return;
			case MySqlDbType.Date:
			case MySqlDbType.Year:
			case MySqlDbType.Newdate:
				this.dbType = DbType.Date;
				return;
			case MySqlDbType.Time:
				this.dbType = DbType.Time;
				return;
			case MySqlDbType.Bit:
				this.dbType = DbType.UInt64;
				return;
			default:
				switch (mySqlDbType)
				{
				case MySqlDbType.Enum:
				case MySqlDbType.Set:
				case MySqlDbType.VarChar:
					this.dbType = DbType.String;
					return;
				case MySqlDbType.TinyBlob:
				case MySqlDbType.MediumBlob:
				case MySqlDbType.LongBlob:
				case MySqlDbType.Blob:
					this.dbType = DbType.Object;
					return;
				case MySqlDbType.String:
					this.dbType = DbType.StringFixedLength;
					break;
				default:
					switch (mySqlDbType)
					{
					case MySqlDbType.UByte:
						this.dbType = DbType.Byte;
						return;
					case MySqlDbType.UInt16:
						this.dbType = DbType.UInt16;
						return;
					case MySqlDbType.UInt32:
					case MySqlDbType.UInt24:
						this.dbType = DbType.UInt32;
						return;
					case (MySqlDbType)504:
					case (MySqlDbType)505:
					case (MySqlDbType)506:
					case (MySqlDbType)507:
						break;
					case MySqlDbType.UInt64:
						this.dbType = DbType.UInt64;
						return;
					default:
						return;
					}
					break;
				}
				break;
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000091DC File Offset: 0x000081DC
		private void SetDbType(DbType db_type)
		{
			this.dbType = db_type;
			switch (this.dbType)
			{
			case DbType.AnsiString:
			case DbType.Guid:
			case DbType.String:
				this.mySqlDbType = MySqlDbType.VarChar;
				return;
			case DbType.Byte:
			case DbType.Boolean:
				this.mySqlDbType = MySqlDbType.UByte;
				return;
			case DbType.Currency:
			case DbType.Decimal:
				this.mySqlDbType = MySqlDbType.Decimal;
				return;
			case DbType.Date:
				this.mySqlDbType = MySqlDbType.Date;
				return;
			case DbType.DateTime:
				this.mySqlDbType = MySqlDbType.Datetime;
				return;
			case DbType.Double:
				this.mySqlDbType = MySqlDbType.Double;
				return;
			case DbType.Int16:
				this.mySqlDbType = MySqlDbType.Int16;
				return;
			case DbType.Int32:
				this.mySqlDbType = MySqlDbType.Int32;
				return;
			case DbType.Int64:
				this.mySqlDbType = MySqlDbType.Int64;
				return;
			case DbType.SByte:
				this.mySqlDbType = MySqlDbType.Byte;
				return;
			case DbType.Single:
				this.mySqlDbType = MySqlDbType.Float;
				return;
			case DbType.Time:
				this.mySqlDbType = MySqlDbType.Time;
				return;
			case DbType.UInt16:
				this.mySqlDbType = MySqlDbType.UInt16;
				return;
			case DbType.UInt32:
				this.mySqlDbType = MySqlDbType.UInt32;
				return;
			case DbType.UInt64:
				this.mySqlDbType = MySqlDbType.UInt64;
				return;
			case DbType.AnsiStringFixedLength:
			case DbType.StringFixedLength:
				this.mySqlDbType = MySqlDbType.String;
				return;
			}
			this.mySqlDbType = MySqlDbType.Blob;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00009308 File Offset: 0x00008308
		private void SetTypeFromValue()
		{
			if (this.paramValue == null || this.paramValue == DBNull.Value)
			{
				return;
			}
			if (this.paramValue is Guid)
			{
				this.DbType = DbType.String;
				return;
			}
			if (this.paramValue is TimeSpan)
			{
				this.DbType = DbType.Time;
				return;
			}
			if (this.paramValue is bool)
			{
				this.DbType = DbType.Byte;
				return;
			}
			switch (Type.GetTypeCode(this.paramValue.GetType()))
			{
			case TypeCode.SByte:
				this.DbType = DbType.SByte;
				return;
			case TypeCode.Byte:
				this.DbType = DbType.Byte;
				return;
			case TypeCode.Int16:
				this.DbType = DbType.Int16;
				return;
			case TypeCode.UInt16:
				this.DbType = DbType.UInt16;
				return;
			case TypeCode.Int32:
				this.DbType = DbType.Int32;
				return;
			case TypeCode.UInt32:
				this.DbType = DbType.UInt32;
				return;
			case TypeCode.Int64:
				this.DbType = DbType.Int64;
				return;
			case TypeCode.UInt64:
				this.DbType = DbType.UInt64;
				return;
			case TypeCode.Single:
				this.DbType = DbType.Single;
				return;
			case TypeCode.Double:
				this.DbType = DbType.Double;
				return;
			case TypeCode.Decimal:
				this.DbType = DbType.Decimal;
				return;
			case TypeCode.DateTime:
				this.DbType = DbType.DateTime;
				return;
			case TypeCode.String:
				this.DbType = DbType.String;
				return;
			}
			this.DbType = DbType.Object;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000944C File Offset: 0x0000844C
		object ICloneable.Clone()
		{
			return new MySqlParameter(this.paramName, this.mySqlDbType, this.direction, this.sourceColumn, this.sourceVersion, this.paramValue);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00009484 File Offset: 0x00008484
		public override void ResetDbType()
		{
			this.inferType = true;
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600016E RID: 366 RVA: 0x0000948D File Offset: 0x0000848D
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00009495 File Offset: 0x00008495
		public override bool SourceColumnNullMapping
		{
			get
			{
				return this.sourceColumnNullMapping;
			}
			set
			{
				this.sourceColumnNullMapping = value;
			}
		}

		// Token: 0x04000164 RID: 356
		private const int UNSIGNED_MASK = 32768;

		// Token: 0x04000165 RID: 357
		private object paramValue;

		// Token: 0x04000166 RID: 358
		private ParameterDirection direction = ParameterDirection.Input;

		// Token: 0x04000167 RID: 359
		private bool isNullable;

		// Token: 0x04000168 RID: 360
		private string paramName;

		// Token: 0x04000169 RID: 361
		private string sourceColumn;

		// Token: 0x0400016A RID: 362
		private DataRowVersion sourceVersion = DataRowVersion.Current;

		// Token: 0x0400016B RID: 363
		private int size;

		// Token: 0x0400016C RID: 364
		private byte precision;

		// Token: 0x0400016D RID: 365
		private byte scale;

		// Token: 0x0400016E RID: 366
		private MySqlDbType mySqlDbType;

		// Token: 0x0400016F RID: 367
		private DbType dbType;

		// Token: 0x04000170 RID: 368
		private bool inferType;

		// Token: 0x04000171 RID: 369
		private bool sourceColumnNullMapping;

		// Token: 0x04000172 RID: 370
		private MySqlParameterCollection collection;
	}
}
