using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000162 RID: 354
	public class VariantSupport : Variant
	{
		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x000283B2 File Offset: 0x000265B2
		// (set) Token: 0x06000A4F RID: 2639 RVA: 0x000283B9 File Offset: 0x000265B9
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

		// Token: 0x06000A50 RID: 2640 RVA: 0x000283C4 File Offset: 0x000265C4
		public static void WriteUnsupportedTypeMessage(UnsupportedVariantTypeException ex)
		{
			if (VariantSupport.IsLogUnsupportedTypes)
			{
				if (VariantSupport.unsupportedMessage == null)
				{
					VariantSupport.unsupportedMessage = new List<long>();
				}
				long variantType = ex.VariantType;
				if (!VariantSupport.unsupportedMessage.Contains(variantType))
				{
					Console.Error.WriteLine(ex.Message);
					VariantSupport.unsupportedMessage.Add(variantType);
				}
			}
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x00028418 File Offset: 0x00026618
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

		// Token: 0x06000A52 RID: 2642 RVA: 0x00028444 File Offset: 0x00026644
		public static object Read(byte[] src, int offset, int length, long type, int codepage)
		{
			TypedPropertyValue typedPropertyValue = new TypedPropertyValue((int)type, null);
			int num;
			try
			{
				num = typedPropertyValue.ReadValue(src, offset);
			}
			catch (InvalidOperationException)
			{
				int num2 = Math.Min(length, src.Length - offset);
				byte[] array = new byte[num2];
				Array.Copy(src, offset, array, 0, num2);
				throw new ReadingNotSupportedException(type, array);
			}
			int num3 = (int)type;
			if (num3 <= 20)
			{
				switch (num3)
				{
				case 0:
				case 3:
				case 5:
					break;
				case 1:
				case 4:
					goto IL_135;
				case 2:
					return (short)typedPropertyValue.Value;
				default:
					if (num3 == 11)
					{
						VariantBool variantBool = (VariantBool)typedPropertyValue.Value;
						return variantBool.Value;
					}
					if (num3 != 20)
					{
						goto IL_135;
					}
					break;
				}
				return typedPropertyValue.Value;
			}
			switch (num3)
			{
			case 30:
			{
				CodePageString codePageString = (CodePageString)typedPropertyValue.Value;
				return codePageString.GetJavaValue(codepage);
			}
			case 31:
			{
				UnicodeString unicodeString = (UnicodeString)typedPropertyValue.Value;
				return unicodeString.ToJavaString();
			}
			default:
				if (num3 == 64)
				{
					Filetime filetime = (Filetime)typedPropertyValue.Value;
					return Util.FiletimeToDate((int)filetime.High, (int)filetime.Low);
				}
				if (num3 == 71)
				{
					ClipboardData clipboardData = (ClipboardData)typedPropertyValue.Value;
					return clipboardData.ToByteArray();
				}
				break;
			}
			IL_135:
			byte[] array2 = new byte[num];
			Array.Copy(src, offset, array2, 0, num);
			throw new ReadingNotSupportedException(type, array2);
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x000285B4 File Offset: 0x000267B4
		public static string CodepageToEncoding(int codepage)
		{
			return CodePageUtil.CodepageToEncoding(codepage);
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x000285BC File Offset: 0x000267BC
		public static int Write(Stream out1, long type, object value, int codepage)
		{
			int num = 0;
			int num2 = (int)type;
			if (num2 <= 20)
			{
				switch (num2)
				{
				case 0:
					num += TypeWriter.WriteUIntToStream(out1, 0U);
					break;
				case 1:
				case 4:
					goto IL_249;
				case 2:
				{
					short n;
					try
					{
						n = Convert.ToInt16(value, CultureInfo.InvariantCulture);
					}
					catch (OverflowException)
					{
						n = (short)((int)value);
					}
					num += TypeWriter.WriteToStream(out1, n);
					break;
				}
				case 3:
					if (!(value is int))
					{
						throw new Exception("Could not cast an object To int: " + value.GetType().Name + ", " + value.ToString());
					}
					num += TypeWriter.WriteToStream(out1, (int)value);
					break;
				case 5:
					num += TypeWriter.WriteToStream(out1, (double)value);
					break;
				default:
					if (num2 != 11)
					{
						if (num2 != 20)
						{
							goto IL_249;
						}
						num += TypeWriter.WriteToStream(out1, Convert.ToInt64(value, CultureInfo.CurrentCulture));
					}
					else
					{
						if ((bool)value)
						{
							out1.WriteByte(byte.MaxValue);
							out1.WriteByte(byte.MaxValue);
						}
						else
						{
							out1.WriteByte(0);
							out1.WriteByte(0);
						}
						num += 2;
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
					CodePageString codePageString = new CodePageString((string)value, codepage);
					num += codePageString.Write(out1);
					break;
				}
				case 31:
				{
					int n2 = ((string)value).Length + 1;
					num += TypeWriter.WriteUIntToStream(out1, (uint)n2);
					char[] array = ((string)value).ToCharArray();
					for (int i = 0; i < array.Length; i++)
					{
						int num3 = (int)((array[i] & '＀') >> 8);
						int num4 = (int)(array[i] & 'ÿ');
						byte value2 = (byte)num3;
						byte value3 = (byte)num4;
						out1.WriteByte(value3);
						out1.WriteByte(value2);
						num += 2;
					}
					out1.WriteByte(0);
					out1.WriteByte(0);
					num += 2;
					break;
				}
				default:
					if (num2 != 64)
					{
						if (num2 != 71)
						{
							goto IL_249;
						}
						byte[] array2 = (byte[])value;
						out1.Write(array2, 0, array2.Length);
						num = array2.Length;
					}
					else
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
						int high = (int)(num5 >> 32 & (long)((ulong)-1));
						int low = (int)(num5 & (long)((ulong)-1));
						Filetime filetime = new Filetime(low, high);
						num += filetime.Write(out1);
					}
					break;
				}
			}
			IL_28C:
			while ((num & 3) != 0)
			{
				out1.WriteByte(0);
				num++;
			}
			return num;
			IL_249:
			if (value is byte[])
			{
				byte[] array3 = (byte[])value;
				out1.Write(array3, 0, array3.Length);
				num = array3.Length;
				VariantSupport.WriteUnsupportedTypeMessage(new WritingNotSupportedException(type, value));
				goto IL_28C;
			}
			throw new WritingNotSupportedException(type, value);
		}

		// Token: 0x04000744 RID: 1860
		private static bool logUnsupportedTypes = false;

		// Token: 0x04000745 RID: 1861
		protected static List<long> unsupportedMessage;

		// Token: 0x04000746 RID: 1862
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
