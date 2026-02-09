using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000018 RID: 24
	public class TypedPropertyValue
	{
		// Token: 0x06000084 RID: 132 RVA: 0x000038A5 File Offset: 0x00001AA5
		public TypedPropertyValue()
		{
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000038AD File Offset: 0x00001AAD
		public TypedPropertyValue(byte[] data, int startOffset)
		{
			this.Read(data, startOffset);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000038BE File Offset: 0x00001ABE
		public TypedPropertyValue(int type, object value)
		{
			this._type = type;
			this._value = value;
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000087 RID: 135 RVA: 0x000038D4 File Offset: 0x00001AD4
		public object Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000038DC File Offset: 0x00001ADC
		public int Read(byte[] data, int startOffset)
		{
			this._type = (int)LittleEndian.GetShort(data, startOffset);
			int num = startOffset + 2;
			short @short = LittleEndian.GetShort(data, num);
			num += 2;
			if (@short != 0)
			{
				TypedPropertyValue.logger.Log(5, string.Concat(new object[]
				{
					"TypedPropertyValue padding at offset ",
					num,
					" MUST be 0, but it's value is ",
					@short
				}));
			}
			num += this.ReadValue(data, num);
			return num - startOffset;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00003954 File Offset: 0x00001B54
		public int ReadValue(byte[] data, int offset)
		{
			int type = this._type;
			if (type <= 4127)
			{
				switch (type)
				{
				case 0:
				case 1:
					this._value = null;
					return 0;
				case 2:
					this._value = LittleEndian.GetShort(data, offset);
					return 4;
				case 3:
					this._value = LittleEndian.GetInt(data, offset);
					return 4;
				case 4:
					this._value = LittleEndian.GetShort(data, offset);
					return 4;
				case 5:
					this._value = LittleEndian.GetDouble(data, offset);
					return 8;
				case 6:
					this._value = new Currency(data, offset);
					return 8;
				case 7:
					this._value = new Date(data, offset);
					return 8;
				case 8:
					this._value = new CodePageString(data, offset);
					return ((CodePageString)this._value).Size;
				case 9:
				case 12:
				case 13:
				case 15:
				case 24:
				case 25:
				case 26:
				case 27:
				case 28:
				case 29:
					goto IL_474;
				case 10:
					this._value = LittleEndian.GetUInt(data, offset);
					return 4;
				case 11:
					this._value = new VariantBool(data, offset);
					return 2;
				case 14:
					this._value = new Decimal(data, offset);
					return 16;
				case 16:
					this._value = data[offset];
					return 1;
				case 17:
					this._value = LittleEndian.GetUByte(data, offset);
					return 2;
				case 18:
					this._value = LittleEndian.GetUShort(data, offset);
					return 4;
				case 19:
					this._value = LittleEndian.GetUInt(data, offset);
					return 4;
				case 20:
					this._value = LittleEndian.GetLong(data, offset);
					return 8;
				case 21:
					this._value = LittleEndian.GetByteArray(data, offset, 8);
					return 8;
				case 22:
					this._value = LittleEndian.GetInt(data, offset);
					return 4;
				case 23:
					this._value = LittleEndian.GetUInt(data, offset);
					return 4;
				case 30:
					this._value = new CodePageString(data, offset);
					return ((CodePageString)this._value).Size;
				case 31:
					this._value = new UnicodeString(data, offset);
					return ((UnicodeString)this._value).Size;
				default:
					switch (type)
					{
					case 64:
						this._value = new Filetime(data, offset);
						return 8;
					case 65:
						this._value = new Blob(data, offset);
						return ((Blob)this._value).Size;
					case 66:
					case 67:
					case 68:
					case 69:
						this._value = new IndirectPropertyName(data, offset);
						return ((IndirectPropertyName)this._value).Size;
					case 70:
						this._value = new Blob(data, offset);
						return ((Blob)this._value).Size;
					case 71:
						this._value = new ClipboardData(data, offset);
						return ((ClipboardData)this._value).Size;
					case 72:
						this._value = new GUID(data, offset);
						return 16;
					case 73:
						this._value = new VersionedStream(data, offset);
						return ((VersionedStream)this._value).Size;
					default:
						switch (type)
						{
						case 4098:
						case 4099:
						case 4100:
						case 4101:
						case 4102:
						case 4103:
						case 4104:
						case 4106:
						case 4107:
						case 4108:
						case 4112:
						case 4113:
						case 4114:
						case 4115:
						case 4116:
						case 4117:
						case 4126:
						case 4127:
							break;
						case 4105:
						case 4109:
						case 4110:
						case 4111:
						case 4118:
						case 4119:
						case 4120:
						case 4121:
						case 4122:
						case 4123:
						case 4124:
						case 4125:
							goto IL_474;
						default:
							goto IL_474;
						}
						break;
					}
					break;
				}
			}
			else if (type != 4160)
			{
				switch (type)
				{
				case 4167:
				case 4168:
					break;
				default:
					switch (type)
					{
					case 8194:
					case 8195:
					case 8196:
					case 8197:
					case 8198:
					case 8199:
					case 8200:
					case 8202:
					case 8203:
					case 8204:
					case 8206:
					case 8208:
					case 8209:
					case 8210:
					case 8211:
					case 8214:
					case 8215:
						this._value = new Array();
						return ((Array)this._value).Read(data, offset);
					case 8201:
					case 8205:
					case 8207:
					case 8212:
					case 8213:
						goto IL_474;
					default:
						goto IL_474;
					}
					break;
				}
			}
			this._value = new Vector((short)(this._type & 4095));
			return ((Vector)this._value).Read(data, offset);
			IL_474:
			throw new InvalidOperationException("Unknown (possibly, incorrect) TypedPropertyValue type: " + this._type);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003DF0 File Offset: 0x00001FF0
		internal int ReadValuePadded(byte[] data, int offset)
		{
			int num = this.ReadValue(data, offset);
			if ((num & 3) != 0)
			{
				return num + (4 - (num & 3));
			}
			return num;
		}

		// Token: 0x04000048 RID: 72
		private static POILogger logger = POILogFactory.GetLogger(typeof(TypedPropertyValue));

		// Token: 0x04000049 RID: 73
		private int _type;

		// Token: 0x0400004A RID: 74
		private object _value;
	}
}
