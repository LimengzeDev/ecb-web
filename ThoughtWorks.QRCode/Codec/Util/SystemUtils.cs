using System;
using System.IO;
using System.Text;

namespace ThoughtWorks.QRCode.Codec.Util
{
	// Token: 0x02000004 RID: 4
	public class SystemUtils
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002768 File Offset: 0x00001768
		public static int ReadInput(Stream sourceStream, sbyte[] target, int start, int count)
		{
			int result;
			if (target.Length == 0)
			{
				result = 0;
			}
			else
			{
				byte[] array = new byte[target.Length];
				int num = sourceStream.Read(array, start, count);
				if (num == 0)
				{
					result = -1;
				}
				else
				{
					for (int i = start; i < start + num; i++)
					{
						target[i] = (sbyte)array[i];
					}
					result = num;
				}
			}
			return result;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000027D0 File Offset: 0x000017D0
		public static int ReadInput(TextReader sourceTextReader, short[] target, int start, int count)
		{
			int result;
			if (target.Length == 0)
			{
				result = 0;
			}
			else
			{
				char[] array = new char[target.Length];
				int num = sourceTextReader.Read(array, start, count);
				if (num == 0)
				{
					result = -1;
				}
				else
				{
					for (int i = start; i < start + num; i++)
					{
						target[i] = (short)array[i];
					}
					result = num;
				}
			}
			return result;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002835 File Offset: 0x00001835
		public static void WriteStackTrace(Exception throwable, TextWriter stream)
		{
			stream.Write(throwable.StackTrace);
			stream.Flush();
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000284C File Offset: 0x0000184C
		public static int URShift(int number, int bits)
		{
			int result;
			if (number >= 0)
			{
				result = number >> bits;
			}
			else
			{
				result = (number >> bits) + (2 << ~bits);
			}
			return result;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002880 File Offset: 0x00001880
		public static int URShift(int number, long bits)
		{
			return SystemUtils.URShift(number, (int)bits);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000289C File Offset: 0x0000189C
		public static long URShift(long number, int bits)
		{
			long result;
			if (number >= 0L)
			{
				result = number >> bits;
			}
			else
			{
				result = (number >> bits) + (2L << ~bits);
			}
			return result;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000028D0 File Offset: 0x000018D0
		public static long URShift(long number, long bits)
		{
			return SystemUtils.URShift(number, (int)bits);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000028EC File Offset: 0x000018EC
		public static byte[] ToByteArray(sbyte[] sbyteArray)
		{
			byte[] array = null;
			if (sbyteArray != null)
			{
				array = new byte[sbyteArray.Length];
				for (int i = 0; i < sbyteArray.Length; i++)
				{
					array[i] = (byte)sbyteArray[i];
				}
			}
			return array;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002930 File Offset: 0x00001930
		public static byte[] ToByteArray(string sourceString)
		{
			return Encoding.UTF8.GetBytes(sourceString);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002950 File Offset: 0x00001950
		public static byte[] ToByteArray(object[] tempObjectArray)
		{
			byte[] array = null;
			if (tempObjectArray != null)
			{
				array = new byte[tempObjectArray.Length];
				for (int i = 0; i < tempObjectArray.Length; i++)
				{
					array[i] = (byte)tempObjectArray[i];
				}
			}
			return array;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002998 File Offset: 0x00001998
		public static sbyte[] ToSByteArray(byte[] byteArray)
		{
			sbyte[] array = null;
			if (byteArray != null)
			{
				array = new sbyte[byteArray.Length];
				for (int i = 0; i < byteArray.Length; i++)
				{
					array[i] = (sbyte)byteArray[i];
				}
			}
			return array;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000029DC File Offset: 0x000019DC
		public static char[] ToCharArray(sbyte[] sByteArray)
		{
			return Encoding.UTF8.GetChars(SystemUtils.ToByteArray(sByteArray));
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002A00 File Offset: 0x00001A00
		public static char[] ToCharArray(byte[] byteArray)
		{
			return Encoding.UTF8.GetChars(byteArray);
		}
	}
}
