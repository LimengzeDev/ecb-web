using System;
using System.Collections;
using System.IO;
using System.Text;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000189 RID: 393
	public class VariantSupport : Variant
	{
		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000E85 RID: 3717 RVA: 0x000259D6 File Offset: 0x00023BD6
		// (set) Token: 0x06000E86 RID: 3718 RVA: 0x000259DD File Offset: 0x00023BDD
		public static bool IsLogUnsupportedTypes
		{
			get
			{
				return VariantSupport.logUnsupportedTypes;
			}
			set
			{
				VariantSupport.logUnsupportedTypes = value;
			}
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x000259E8 File Offset: 0x00023BE8
		public static void WriteUnsupportedTypeMessage(UnsupportedVariantTypeException ex)
		{
			if (VariantSupport.IsLogUnsupportedTypes)
			{
				if (VariantSupport.unsupportedMessage == null)
				{
					VariantSupport.unsupportedMessage = new ArrayList();
				}
				long variantType = ex.VariantType;
				if (!VariantSupport.unsupportedMessage.Contains(variantType))
				{
					Console.Error.WriteLine(ex.Message);
					VariantSupport.unsupportedMessage.Add(variantType);
				}
			}
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x00025A48 File Offset: 0x00023C48
		public bool IsSupportedType(int variantType)
		{
			for (int i = 0; i < VariantSupport.SUPPORTED_TYPES.Length; i++)
			{
				if (variantType == VariantSupport.SUPPORTED_TYPES[i])
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x00025A74 File Offset: 0x00023C74
		public static object Read(byte[] src, int offset, int Length, long type, int codepage)
		{
			int num = Length - 4;
			long num2 = type;
			if (codepage == 1200 && type == 30L)
			{
				num2 = 31L;
			}
			int num3 = (int)num2;
			if (num3 <= 20)
			{
				switch (num3)
				{
				case 0:
					return null;
				case 1:
				case 4:
					break;
				case 2:
					return LittleEndian.GetShort(src, offset);
				case 3:
					return LittleEndian.GetInt(src, offset);
				case 5:
					return LittleEndian.GetDouble(src, offset);
				default:
					if (num3 != 11)
					{
						if (num3 == 20)
						{
							return LittleEndian.GetLong(src, offset);
						}
					}
					else
					{
						long num4 = (long)((ulong)LittleEndian.GetUInt(src, offset));
						if (num4 != 0L)
						{
							return true;
						}
						return false;
					}
					break;
				}
			}
			else
			{
				switch (num3)
				{
				case 30:
				{
					int num5 = offset + 4;
					long num6 = (long)num5 + (long)((ulong)LittleEndian.GetUInt(src, offset)) - 1L;
					int num7 = offset + 4;
					while (src[(int)num6] == 0 && (long)num5 <= num6)
					{
						num6 -= 1L;
					}
					int count = (int)(num6 - (long)num5 + 1L);
					return (codepage != -1) ? Encoding.GetEncoding(codepage).GetString(src, num5, count) : Encoding.UTF8.GetString(src, num5, count);
				}
				case 31:
				{
					int num8 = offset + 4;
					long num9 = (long)num8 + (long)((ulong)LittleEndian.GetUInt(src, offset)) - 1L;
					long num10 = num9 - (long)num8;
					int num7 = offset + 4;
					StringBuilder stringBuilder = new StringBuilder((int)(num9 - (long)num8));
					int num11 = 0;
					while ((long)num11 <= num10)
					{
						int num12 = num7 + num11 * 2;
						int num13 = num12 + 1;
						int num14 = (int)src[num13] << 8;
						int num15 = (int)(src[num12] & byte.MaxValue);
						char value = (char)(num14 | num15);
						stringBuilder.Append(value);
						num11++;
					}
					while (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] == '\0')
					{
						stringBuilder.Length--;
					}
					return stringBuilder.ToString();
				}
				default:
					if (num3 != 64)
					{
						if (num3 == 71)
						{
							byte[] array = new byte[num];
							for (int i = 0; i < num; i++)
							{
								array[i] = src[offset + i];
							}
							return array;
						}
					}
					else
					{
						int @int = LittleEndian.GetInt(src, offset);
						int num7 = offset + 4;
						int int2 = LittleEndian.GetInt(src, num7);
						if (@int == 0 && int2 == 0)
						{
							return null;
						}
						return Util.FiletimeToDate(int2, @int);
					}
					break;
				}
			}
			byte[] array2 = new byte[num];
			for (int j = 0; j < num; j++)
			{
				array2[j] = src[offset + j];
			}
			throw new ReadingNotSupportedException(type, array2);
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x00025D18 File Offset: 0x00023F18
		public static int Write(Stream out1, long type, object value, int codepage)
		{
			int num = 0;
			int num2 = (int)type;
			if (num2 <= 20)
			{
				switch (num2)
				{
				case 0:
					TypeWriter.WriteUIntToStream(out1, 0U);
					return 4;
				case 1:
				case 4:
					break;
				case 2:
				{
					short n;
					try
					{
						n = Convert.ToInt16(value);
					}
					catch (OverflowException)
					{
						n = (short)((int)value);
					}
					TypeWriter.WriteToStream(out1, n);
					return 2;
				}
				case 3:
					if (!(value is int))
					{
						throw new Exception("Could not cast an object To int: " + value.GetType().Name + ", " + value.ToString());
					}
					return num + TypeWriter.WriteToStream(out1, (int)value);
				case 5:
					return num + TypeWriter.WriteToStream(out1, (double)value);
				default:
					if (num2 == 11)
					{
						int n2;
						if ((bool)value)
						{
							n2 = 1;
						}
						else
						{
							n2 = 0;
						}
						return TypeWriter.WriteUIntToStream(out1, (uint)n2);
					}
					if (num2 == 20)
					{
						TypeWriter.WriteToStream(out1, Convert.ToInt64(value));
						return 8;
					}
					break;
				}
			}
			else
			{
				switch (num2)
				{
				case 30:
				{
					if (codepage == 0)
					{
						throw new ArgumentOutOfRangeException("codepage");
					}
					byte[] array = (codepage == -1) ? Encoding.UTF8.GetBytes((string)value) : Encoding.GetEncoding(codepage).GetBytes((string)value);
					num = TypeWriter.WriteUIntToStream(out1, (uint)(array.Length + 1));
					byte[] array2 = new byte[array.Length + 1];
					Array.Copy(array, 0, array2, 0, array.Length);
					array2[array2.Length - 1] = 0;
					out1.Write(array2, 0, array2.Length);
					return num + array2.Length;
				}
				case 31:
				{
					int n3 = ((string)value).Length + 1;
					num += TypeWriter.WriteUIntToStream(out1, (uint)n3);
					char[] array3 = Util.Pad4((string)value);
					for (int i = 0; i < array3.Length; i++)
					{
						int num3 = (int)((array3[i] & '＀') >> 8);
						int num4 = (int)(array3[i] & 'ÿ');
						byte value2 = (byte)num3;
						byte value3 = (byte)num4;
						out1.WriteByte(value3);
						out1.WriteByte(value2);
						num += 2;
					}
					out1.WriteByte(0);
					out1.WriteByte(0);
					return num + 2;
				}
				default:
					if (num2 == 64)
					{
						long num5;
						if (value != null)
						{
							num5 = Util.DateToFileTime((DateTime)value);
						}
						else
						{
							num5 = 0L;
						}
						int num6 = (int)(num5 >> 32 & (long)((ulong)-1));
						int num7 = (int)(num5 & (long)((ulong)-1));
						num += TypeWriter.WriteUIntToStream(out1, (uint)((ulong)-1 & (ulong)((long)num7)));
						return num + TypeWriter.WriteUIntToStream(out1, (uint)((ulong)-1 & (ulong)((long)num6)));
					}
					if (num2 == 71)
					{
						byte[] array4 = (byte[])value;
						out1.Write(array4, 0, array4.Length);
						return array4.Length;
					}
					break;
				}
			}
			if (!(value is byte[]))
			{
				throw new WritingNotSupportedException(type, value);
			}
			byte[] array5 = (byte[])value;
			out1.Write(array5, 0, array5.Length);
			num = array5.Length;
			VariantSupport.WriteUnsupportedTypeMessage(new WritingNotSupportedException(type, value));
			return num;
		}

		// Token: 0x040005CC RID: 1484
		private static bool logUnsupportedTypes = false;

		// Token: 0x040005CD RID: 1485
		protected static IList unsupportedMessage;

		// Token: 0x040005CE RID: 1486
		public static int[] SUPPORTED_TYPES = new int[]
		{
			0,
			2,
			3,
			20,
			5,
			64,
			30,
			31,
			71,
			11
		};
	}
}
