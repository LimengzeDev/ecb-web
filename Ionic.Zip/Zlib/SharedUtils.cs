using System;
using System.IO;
using System.Text;

namespace Ionic.Zlib
{
	// Token: 0x02000050 RID: 80
	internal class SharedUtils
	{
		// Token: 0x060003E4 RID: 996 RVA: 0x0001C018 File Offset: 0x0001A218
		public static int URShift(int number, int bits)
		{
			return (int)((uint)number >> bits);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0001C038 File Offset: 0x0001A238
		public static int ReadInput(TextReader sourceTextReader, byte[] target, int start, int count)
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
						target[i] = (byte)array[i];
					}
					result = num;
				}
			}
			return result;
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0001C0B4 File Offset: 0x0001A2B4
		internal static byte[] ToByteArray(string sourceString)
		{
			return Encoding.UTF8.GetBytes(sourceString);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0001C0D8 File Offset: 0x0001A2D8
		internal static char[] ToCharArray(byte[] byteArray)
		{
			return Encoding.UTF8.GetChars(byteArray);
		}
	}
}
