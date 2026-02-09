using System;
using System.Text;

namespace ThoughtWorks.QRCode.Codec.Util
{
	// Token: 0x02000022 RID: 34
	public class QRCodeUtility
	{
		// Token: 0x060001EB RID: 491 RVA: 0x0000EF90 File Offset: 0x0000DF90
		public static int sqrt(int val)
		{
			int num = 0;
			int num2 = 32768;
			int num3 = 15;
			do
			{
				int num4;
				if (val >= (num4 = (num << 1) + num2 << (num3-- & 31)))
				{
					num += num2;
					val -= num4;
				}
			}
			while ((num2 >>= 1) > 0);
			return num;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000EFE4 File Offset: 0x0000DFE4
		public static bool IsUniCode(string value)
		{
			byte[] characters = QRCodeUtility.AsciiStringToByteArray(value);
			byte[] characters2 = QRCodeUtility.UnicodeStringToByteArray(value);
			string a = QRCodeUtility.FromASCIIByteArray(characters);
			string b = QRCodeUtility.FromUnicodeByteArray(characters2);
			return a != b;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000F02C File Offset: 0x0000E02C
		public static bool IsUnicode(byte[] byteData)
		{
			string str = QRCodeUtility.FromASCIIByteArray(byteData);
			string str2 = QRCodeUtility.FromUnicodeByteArray(byteData);
			byte[] array = QRCodeUtility.AsciiStringToByteArray(str);
			byte[] array2 = QRCodeUtility.UnicodeStringToByteArray(str2);
			return array[0] != array2[0];
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000F070 File Offset: 0x0000E070
		public static string FromASCIIByteArray(byte[] characters)
		{
			ASCIIEncoding asciiencoding = new ASCIIEncoding();
			return asciiencoding.GetString(characters);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000F094 File Offset: 0x0000E094
		public static string FromUnicodeByteArray(byte[] characters)
		{
			Encoding encoding = Encoding.GetEncoding("gb2312");
			return encoding.GetString(characters);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000F0BC File Offset: 0x0000E0BC
		public static byte[] AsciiStringToByteArray(string str)
		{
			ASCIIEncoding asciiencoding = new ASCIIEncoding();
			return asciiencoding.GetBytes(str);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000F0DC File Offset: 0x0000E0DC
		public static byte[] UnicodeStringToByteArray(string str)
		{
			Encoding encoding = Encoding.GetEncoding("gb2312");
			return encoding.GetBytes(str);
		}
	}
}
