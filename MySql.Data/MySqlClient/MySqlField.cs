using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using MySql.Data.Common;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000032 RID: 50
	internal class MySqlField
	{
		// Token: 0x060002A3 RID: 675 RVA: 0x000102E5 File Offset: 0x0000F2E5
		public MySqlField(MySqlConnection connection)
		{
			this.connection = connection;
			this.connVersion = connection.driver.Version;
			this.maxLength = 1;
			this.binaryOk = true;
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x00010313 File Offset: 0x0000F313
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x0001031B File Offset: 0x0000F31B
		public int CharacterSetIndex
		{
			get
			{
				return this.charSetIndex;
			}
			set
			{
				this.charSetIndex = value;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x00010324 File Offset: 0x0000F324
		public MySqlDbType Type
		{
			get
			{
				return this.mySqlDbType;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0001032C File Offset: 0x0000F32C
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x00010334 File Offset: 0x0000F334
		public byte Precision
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

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0001033D File Offset: 0x0000F33D
		// (set) Token: 0x060002AA RID: 682 RVA: 0x00010345 File Offset: 0x0000F345
		public byte Scale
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

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0001034E File Offset: 0x0000F34E
		// (set) Token: 0x060002AC RID: 684 RVA: 0x00010356 File Offset: 0x0000F356
		public int MaxLength
		{
			get
			{
				return this.maxLength;
			}
			set
			{
				this.maxLength = value;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0001035F File Offset: 0x0000F35F
		public ColumnFlags Flags
		{
			get
			{
				return this.colFlags;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060002AE RID: 686 RVA: 0x00010367 File Offset: 0x0000F367
		public bool IsAutoIncrement
		{
			get
			{
				return (this.colFlags & ColumnFlags.AUTO_INCREMENT) > (ColumnFlags)0;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060002AF RID: 687 RVA: 0x00010378 File Offset: 0x0000F378
		public bool IsNumeric
		{
			get
			{
				return (this.colFlags & ColumnFlags.NUMBER) > (ColumnFlags)0;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x00010389 File Offset: 0x0000F389
		public bool AllowsNull
		{
			get
			{
				return (this.colFlags & ColumnFlags.NOT_NULL) == (ColumnFlags)0;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x00010396 File Offset: 0x0000F396
		public bool IsUnique
		{
			get
			{
				return (this.colFlags & ColumnFlags.UNIQUE_KEY) > (ColumnFlags)0;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x000103A3 File Offset: 0x0000F3A3
		public bool IsPrimaryKey
		{
			get
			{
				return (this.colFlags & ColumnFlags.PRIMARY_KEY) > (ColumnFlags)0;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x000103B0 File Offset: 0x0000F3B0
		public bool IsBlob
		{
			get
			{
				return (this.mySqlDbType >= MySqlDbType.TinyBlob && this.mySqlDbType <= MySqlDbType.Blob) || (this.mySqlDbType >= MySqlDbType.TinyText && this.mySqlDbType <= MySqlDbType.Text) || (this.colFlags & ColumnFlags.BLOB) > (ColumnFlags)0;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x000103FF File Offset: 0x0000F3FF
		public bool IsBinary
		{
			get
			{
				if (this.connVersion.isAtLeast(4, 1, 0))
				{
					return this.binaryOk && this.CharacterSetIndex == 63;
				}
				return this.binaryOk && (this.colFlags & ColumnFlags.BINARY) > (ColumnFlags)0;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0001043F File Offset: 0x0000F43F
		public bool IsUnsigned
		{
			get
			{
				return (this.colFlags & ColumnFlags.UNSIGNED) > (ColumnFlags)0;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0001044D File Offset: 0x0000F44D
		public bool IsTextField
		{
			get
			{
				return this.Type == MySqlDbType.VarString || this.Type == MySqlDbType.VarChar || (this.IsBlob && !this.IsBinary);
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0001047C File Offset: 0x0000F47C
		public void SetTypeAndFlags(MySqlDbType type, ColumnFlags flags)
		{
			this.colFlags = flags;
			this.mySqlDbType = type;
			if (this.IsUnsigned)
			{
				switch (type)
				{
				case MySqlDbType.Byte:
					this.mySqlDbType = MySqlDbType.UByte;
					return;
				case MySqlDbType.Int16:
					this.mySqlDbType = MySqlDbType.UInt16;
					return;
				case MySqlDbType.Int32:
					this.mySqlDbType = MySqlDbType.UInt32;
					return;
				case MySqlDbType.Int64:
					this.mySqlDbType = MySqlDbType.UInt64;
					return;
				case MySqlDbType.Int24:
					this.mySqlDbType = MySqlDbType.UInt24;
					return;
				}
			}
			if (this.IsBlob)
			{
				if (this.IsBinary && this.connection.Settings.TreatBlobsAsUTF8)
				{
					bool flag = false;
					Regex blobAsUTF8IncludeRegex = this.connection.Settings.BlobAsUTF8IncludeRegex;
					Regex blobAsUTF8ExcludeRegex = this.connection.Settings.BlobAsUTF8ExcludeRegex;
					if (blobAsUTF8IncludeRegex != null && blobAsUTF8IncludeRegex.IsMatch(this.ColumnName))
					{
						flag = true;
					}
					else if (blobAsUTF8IncludeRegex == null && blobAsUTF8ExcludeRegex != null && !blobAsUTF8ExcludeRegex.IsMatch(this.ColumnName))
					{
						flag = true;
					}
					if (flag)
					{
						this.binaryOk = false;
						this.Encoding = Encoding.GetEncoding("UTF-8");
						this.charSetIndex = -1;
						this.maxLength = 4;
					}
				}
				if (!this.IsBinary)
				{
					if (type == MySqlDbType.TinyBlob)
					{
						this.mySqlDbType = MySqlDbType.TinyText;
					}
					else if (type == MySqlDbType.MediumBlob)
					{
						this.mySqlDbType = MySqlDbType.MediumText;
					}
					else if (type == MySqlDbType.Blob)
					{
						this.mySqlDbType = MySqlDbType.Text;
					}
					else if (type == MySqlDbType.LongBlob)
					{
						this.mySqlDbType = MySqlDbType.LongText;
					}
				}
			}
			if (this.connection.Settings.RespectBinaryFlags)
			{
				this.CheckForExceptions();
			}
			if (!this.IsBinary)
			{
				return;
			}
			if (this.connection.Settings.RespectBinaryFlags)
			{
				if (type == MySqlDbType.String)
				{
					this.mySqlDbType = MySqlDbType.Binary;
					return;
				}
				if (type == MySqlDbType.VarChar || type == MySqlDbType.VarString)
				{
					this.mySqlDbType = MySqlDbType.VarBinary;
				}
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00010664 File Offset: 0x0000F664
		private void CheckForExceptions()
		{
			string text = string.Empty;
			if (this.OriginalColumnName != null)
			{
				text = this.OriginalColumnName.ToLower(CultureInfo.InvariantCulture);
			}
			if (text.StartsWith("char("))
			{
				this.binaryOk = false;
				return;
			}
			if (this.connection.IsExecutingBuggyQuery)
			{
				this.binaryOk = false;
			}
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x000106BC File Offset: 0x0000F6BC
		public IMySqlValue GetValueObject()
		{
			IMySqlValue mySqlValue = MySqlField.GetIMySqlValue(this.Type);
			if (mySqlValue is MySqlByte && this.ColumnLength == 1 && this.MaxLength == 1 && this.connection.Settings.TreatTinyAsBoolean)
			{
				MySqlByte mySqlByte = (MySqlByte)mySqlValue;
				mySqlByte.TreatAsBoolean = true;
				mySqlValue = mySqlByte;
			}
			return mySqlValue;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00010718 File Offset: 0x0000F718
		public static IMySqlValue GetIMySqlValue(MySqlDbType type)
		{
			if (type <= MySqlDbType.String)
			{
				switch (type)
				{
				case MySqlDbType.Decimal:
					break;
				case MySqlDbType.Byte:
					return default(MySqlByte);
				case MySqlDbType.Int16:
					return default(MySqlInt16);
				case MySqlDbType.Int32:
				case MySqlDbType.Int24:
				case MySqlDbType.Year:
					return new MySqlInt32(type, true);
				case MySqlDbType.Float:
					return default(MySqlSingle);
				case MySqlDbType.Double:
					return default(MySqlDouble);
				case (MySqlDbType)6:
				case MySqlDbType.VarString:
					goto IL_1C2;
				case MySqlDbType.Timestamp:
				case MySqlDbType.Date:
				case MySqlDbType.Datetime:
				case MySqlDbType.Newdate:
					return new MySqlDateTime(type, true);
				case MySqlDbType.Int64:
					return default(MySqlInt64);
				case MySqlDbType.Time:
					return default(MySqlTimeSpan);
				case MySqlDbType.Bit:
					return default(MySqlBit);
				default:
					switch (type)
					{
					case MySqlDbType.NewDecimal:
						break;
					case MySqlDbType.Enum:
					case MySqlDbType.Set:
					case MySqlDbType.VarChar:
					case MySqlDbType.String:
						goto IL_1C2;
					case MySqlDbType.TinyBlob:
					case MySqlDbType.MediumBlob:
					case MySqlDbType.LongBlob:
					case MySqlDbType.Blob:
						goto IL_1CF;
					default:
						goto IL_1DC;
					}
					break;
				}
				return default(MySqlDecimal);
			}
			switch (type)
			{
			case MySqlDbType.UByte:
				return default(MySqlUByte);
			case MySqlDbType.UInt16:
				return default(MySqlUInt16);
			case MySqlDbType.UInt32:
			case MySqlDbType.UInt24:
				return new MySqlUInt32(type, true);
			case (MySqlDbType)504:
			case (MySqlDbType)505:
			case (MySqlDbType)506:
			case (MySqlDbType)507:
				goto IL_1DC;
			case MySqlDbType.UInt64:
				return default(MySqlUInt64);
			default:
				switch (type)
				{
				case MySqlDbType.Binary:
				case MySqlDbType.VarBinary:
					goto IL_1CF;
				default:
					switch (type)
					{
					case MySqlDbType.TinyText:
					case MySqlDbType.MediumText:
					case MySqlDbType.LongText:
					case MySqlDbType.Text:
						break;
					default:
						goto IL_1DC;
					}
					break;
				}
				break;
			}
			IL_1C2:
			return new MySqlString(type, true);
			IL_1CF:
			return new MySqlBinary(type, true);
			IL_1DC:
			throw new MySqlException("Unknown data type");
		}

		// Token: 0x040001EB RID: 491
		public string CatalogName;

		// Token: 0x040001EC RID: 492
		public int ColumnLength;

		// Token: 0x040001ED RID: 493
		public string ColumnName;

		// Token: 0x040001EE RID: 494
		public string OriginalColumnName;

		// Token: 0x040001EF RID: 495
		public string TableName;

		// Token: 0x040001F0 RID: 496
		public string RealTableName;

		// Token: 0x040001F1 RID: 497
		public string DatabaseName;

		// Token: 0x040001F2 RID: 498
		public Encoding Encoding;

		// Token: 0x040001F3 RID: 499
		public int maxLength;

		// Token: 0x040001F4 RID: 500
		protected ColumnFlags colFlags;

		// Token: 0x040001F5 RID: 501
		protected int charSetIndex;

		// Token: 0x040001F6 RID: 502
		protected byte precision;

		// Token: 0x040001F7 RID: 503
		protected byte scale;

		// Token: 0x040001F8 RID: 504
		protected MySqlDbType mySqlDbType;

		// Token: 0x040001F9 RID: 505
		protected DBVersion connVersion;

		// Token: 0x040001FA RID: 506
		protected MySqlConnection connection;

		// Token: 0x040001FB RID: 507
		protected bool binaryOk;
	}
}
