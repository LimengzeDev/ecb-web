using System;
using System.Collections;
using System.Text;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x0200004D RID: 77
	public class Property
	{
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000261 RID: 609 RVA: 0x00006C85 File Offset: 0x00004E85
		// (set) Token: 0x06000262 RID: 610 RVA: 0x00006C8D File Offset: 0x00004E8D
		public virtual long ID
		{
			get
			{
				return this.id;
			}
			set
			{
				this.id = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000263 RID: 611 RVA: 0x00006C96 File Offset: 0x00004E96
		// (set) Token: 0x06000264 RID: 612 RVA: 0x00006C9E File Offset: 0x00004E9E
		public virtual long Type
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000265 RID: 613 RVA: 0x00006CA7 File Offset: 0x00004EA7
		// (set) Token: 0x06000266 RID: 614 RVA: 0x00006CAF File Offset: 0x00004EAF
		public virtual object Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00006CB8 File Offset: 0x00004EB8
		public Property(long id, long type, object value)
		{
			this.id = id;
			this.type = type;
			this.value = value;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00006CD8 File Offset: 0x00004ED8
		public Property(long id, byte[] src, long offset, int Length, int codepage)
		{
			this.id = id;
			if (id == 0L)
			{
				this.value = this.ReadDictionary(src, offset, Length, codepage);
				return;
			}
			int num = (int)offset;
			this.type = (long)((ulong)LittleEndian.GetUInt(src, num));
			num += 4;
			try
			{
				this.value = VariantSupport.Read(src, num, Length, (long)((int)this.type), codepage);
			}
			catch (UnsupportedVariantTypeException ex)
			{
				VariantSupport.WriteUnsupportedTypeMessage(ex);
				this.value = ex.Value;
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00006D60 File Offset: 0x00004F60
		protected Property()
		{
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00006D68 File Offset: 0x00004F68
		protected IDictionary ReadDictionary(byte[] src, long offset, int Length, int codepage)
		{
			if (offset < 0L || offset > (long)src.Length)
			{
				throw new HPSFRuntimeException(string.Concat(new object[]
				{
					"Illegal offset ",
					offset,
					" while HPSF stream Contains ",
					Length,
					" bytes."
				}));
			}
			int num = (int)offset;
			long num2 = (long)((ulong)LittleEndian.GetUInt(src, num));
			num += 4;
			Hashtable hashtable = new Hashtable((int)num2, 1f);
			try
			{
				int num3 = 0;
				while ((long)num3 < num2)
				{
					long num4 = (long)((ulong)LittleEndian.GetUInt(src, num));
					num += 4;
					long num5 = (long)((ulong)LittleEndian.GetUInt(src, num));
					num += 4;
					StringBuilder stringBuilder = new StringBuilder();
					if (codepage != -1)
					{
						if (codepage != 1200)
						{
							stringBuilder.Append(Encoding.GetEncoding(codepage).GetString(src, num, (int)num5));
						}
						else
						{
							int num6 = (int)(num5 * 2L);
							byte[] array = new byte[num6];
							for (int i = 0; i < num6; i += 2)
							{
								array[i] = src[num + i + 1];
								array[i + 1] = src[num + i];
							}
							stringBuilder.Append(Encoding.GetEncoding(codepage).GetString(array, 0, num6));
						}
					}
					else
					{
						stringBuilder.Append(Encoding.UTF8.GetString(src, num, (int)num5));
					}
					while (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] == '\0')
					{
						stringBuilder.Length--;
					}
					if (codepage == 1200)
					{
						if (num5 % 2L == 1L)
						{
							num5 += 1L;
						}
						num += (int)(num5 + num5);
					}
					else
					{
						num += (int)num5;
					}
					hashtable[num4] = stringBuilder.ToString();
					num3++;
				}
			}
			catch (Exception exception)
			{
				POILogger logger = POILogFactory.GetLogger(typeof(Property));
				logger.Log(POILogger.WARN, "The property Set's dictionary Contains bogus data. All dictionary entries starting with the one with ID " + this.id + " will be ignored.", exception);
			}
			return hashtable;
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00006F80 File Offset: 0x00005180
		public int Count
		{
			get
			{
				int num = Variant.GetVariantLength(this.type);
				if (num >= 0)
				{
					return num;
				}
				if (num == -2)
				{
					throw new WritingNotSupportedException(this.type, null);
				}
				int num2 = 4;
				int num3 = (int)this.type;
				if (num3 != 0)
				{
					if (num3 != 30)
					{
						throw new WritingNotSupportedException(this.type, this.value);
					}
					int num4 = ((string)this.value).Length + 1;
					int num5 = num4 % num2;
					if (num5 > 0)
					{
						num4 += num2 - num5;
					}
					num += num4;
				}
				return num;
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00007004 File Offset: 0x00005204
		public override bool Equals(object o)
		{
			if (!(o is Property))
			{
				return false;
			}
			Property property = (Property)o;
			object obj = property.Value;
			long num = property.ID;
			if (this.id != num || (this.id != 0L && !this.TypesAreEqual(this.type, property.Type)))
			{
				return false;
			}
			if (this.value == null && obj == null)
			{
				return true;
			}
			if (this.value == null || obj == null)
			{
				return false;
			}
			Type type = this.value.GetType();
			Type type2 = obj.GetType();
			if (!type.IsAssignableFrom(type2) && !type2.IsAssignableFrom(type))
			{
				return false;
			}
			if (this.value is byte[])
			{
				return Arrays.Equals((byte[])this.value, (byte[])obj);
			}
			return this.value.Equals(obj);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x000070CD File Offset: 0x000052CD
		private bool TypesAreEqual(long t1, long t2)
		{
			return t1 == t2 || (t1 == 30L && t2 == 31L) || (t2 == 30L && t1 == 31L);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x000070F0 File Offset: 0x000052F0
		public override int GetHashCode()
		{
			long num = 0L;
			num += this.id;
			num += this.type;
			if (this.value != null)
			{
				num += (long)this.value.GetHashCode();
			}
			return (int)(num & (long)((ulong)-1));
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00007130 File Offset: 0x00005330
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append('[');
			stringBuilder.Append("id: ");
			stringBuilder.Append(this.ID);
			stringBuilder.Append(", type: ");
			stringBuilder.Append(base.GetType());
			object obj = this.Value;
			stringBuilder.Append(", value: ");
			stringBuilder.Append(obj.ToString());
			if (obj is string)
			{
				string text = (string)obj;
				int length = text.Length;
				if (length > 0)
				{
					byte[] array = new byte[length * 2];
					for (int i = 0; i < length; i++)
					{
						char c = text[i];
						byte b = (byte)((c & '＀') >> 8);
						byte b2 = (byte)(c & 'ÿ');
						array[i * 2] = b;
						array[i * 2 + 1] = b2;
					}
					string text2 = HexDump.Dump(array, 0L, 0);
					stringBuilder.Append(" [");
					stringBuilder.Append(text2);
					stringBuilder.Append("]");
				}
			}
			stringBuilder.Append(']');
			return stringBuilder.ToString();
		}

		// Token: 0x0400012B RID: 299
		protected long id;

		// Token: 0x0400012C RID: 300
		protected long type;

		// Token: 0x0400012D RID: 301
		protected object value;
	}
}
