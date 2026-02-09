using System;
using System.Collections;
using System.Text;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000140 RID: 320
	public class Property
	{
		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x00024412 File Offset: 0x00022612
		// (set) Token: 0x060008E5 RID: 2277 RVA: 0x0002441A File Offset: 0x0002261A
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

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060008E6 RID: 2278 RVA: 0x00024423 File Offset: 0x00022623
		// (set) Token: 0x060008E7 RID: 2279 RVA: 0x0002442B File Offset: 0x0002262B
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

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x00024434 File Offset: 0x00022634
		// (set) Token: 0x060008E9 RID: 2281 RVA: 0x0002443C File Offset: 0x0002263C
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

		// Token: 0x060008EA RID: 2282 RVA: 0x00024445 File Offset: 0x00022645
		public Property(long id, long type, object value)
		{
			this.id = id;
			this.type = type;
			this.value = value;
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00024464 File Offset: 0x00022664
		public Property(long id, byte[] src, long offset, int Length, int codepage)
		{
			this.id = id;
			if (id == 0L)
			{
				this.value = this.ReadDictionary(src, offset, Length, codepage);
				return;
			}
			int num = (int)offset;
			this.type = LittleEndian.GetUInt(src, num);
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

		// Token: 0x060008EC RID: 2284 RVA: 0x000244EC File Offset: 0x000226EC
		protected Property()
		{
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x000244F4 File Offset: 0x000226F4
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
			long @uint = LittleEndian.GetUInt(src, num);
			num += 4;
			Hashtable hashtable = new Hashtable((int)@uint, 1f);
			try
			{
				int num2 = 0;
				while ((long)num2 < @uint)
				{
					long uint2 = LittleEndian.GetUInt(src, num);
					num += 4;
					long num3 = LittleEndian.GetUInt(src, num);
					num += 4;
					StringBuilder stringBuilder = new StringBuilder();
					if (codepage != -1)
					{
						if (codepage != 1200)
						{
							stringBuilder.Append(Encoding.GetEncoding(codepage).GetString(src, num, (int)num3));
						}
						else
						{
							int num4 = (int)(num3 * 2L);
							byte[] array = new byte[num4];
							for (int i = 0; i < num4; i++)
							{
								array[i] = src[num + i];
							}
							stringBuilder.Append(Encoding.GetEncoding(codepage).GetString(array, 0, num4 - 2));
						}
					}
					else
					{
						stringBuilder.Append(Encoding.UTF8.GetString(src, num, (int)num3));
					}
					while (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] == '\0')
					{
						stringBuilder.Length--;
					}
					if (codepage == 1200)
					{
						if (num3 % 2L == 1L)
						{
							num3 += 1L;
						}
						num += (int)(num3 + num3);
					}
					else
					{
						num += (int)num3;
					}
					hashtable[uint2] = stringBuilder.ToString();
					num2++;
				}
			}
			catch (Exception exception)
			{
				POILogger logger = POILogFactory.GetLogger(typeof(Property));
				logger.Log(5, "The property Set's dictionary Contains bogus data. All dictionary entries starting with the one with ID " + this.id + " will be ignored.", exception);
			}
			return hashtable;
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060008EE RID: 2286 RVA: 0x000246F8 File Offset: 0x000228F8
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

		// Token: 0x060008EF RID: 2287 RVA: 0x0002477C File Offset: 0x0002297C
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

		// Token: 0x060008F0 RID: 2288 RVA: 0x00024845 File Offset: 0x00022A45
		private bool TypesAreEqual(long t1, long t2)
		{
			return t1 == t2 || (t1 == 30L && t2 == 31L) || (t2 == 30L && t1 == 31L);
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x00024868 File Offset: 0x00022A68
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

		// Token: 0x060008F2 RID: 2290 RVA: 0x000248A8 File Offset: 0x00022AA8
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
			if (obj is string)
			{
				stringBuilder.Append(obj.ToString());
				string text = obj.ToString();
				int length = text.Length;
				byte[] array = new byte[length * 2];
				for (int i = 0; i < length; i++)
				{
					char c = text[i];
					byte b = (byte)((c & '＀') >> 8);
					byte b2 = (byte)(c & 'ÿ');
					array[i * 2] = b;
					array[i * 2 + 1] = b2;
				}
				stringBuilder.Append(" [");
				if (array.Length > 0)
				{
					string text2 = HexDump.Dump(array, 0L, 0);
					stringBuilder.Append(text2);
				}
				stringBuilder.Append("]");
			}
			else if (obj is byte[])
			{
				byte[] array2 = (byte[])obj;
				if (array2.Length > 0)
				{
					string text3 = HexDump.Dump(array2, 0L, 0);
					stringBuilder.Append(text3);
				}
			}
			else
			{
				stringBuilder.Append(obj.ToString());
			}
			stringBuilder.Append(']');
			return stringBuilder.ToString();
		}

		// Token: 0x040006DE RID: 1758
		protected long id;

		// Token: 0x040006DF RID: 1759
		protected long type;

		// Token: 0x040006E0 RID: 1760
		protected object value;
	}
}
