using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;

namespace zlib
{
	// Token: 0x02000005 RID: 5
	internal class SupportClass
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002D1B File Offset: 0x00001D1B
		public static long Identity(long literal)
		{
			return literal;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002D1E File Offset: 0x00001D1E
		public static ulong Identity(ulong literal)
		{
			return literal;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002D21 File Offset: 0x00001D21
		public static float Identity(float literal)
		{
			return literal;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002D24 File Offset: 0x00001D24
		public static double Identity(double literal)
		{
			return literal;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002D27 File Offset: 0x00001D27
		public static int URShift(int number, int bits)
		{
			if (number >= 0)
			{
				return number >> bits;
			}
			return (number >> bits) + (2 << ~bits);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002D42 File Offset: 0x00001D42
		public static int URShift(int number, long bits)
		{
			return SupportClass.URShift(number, (int)bits);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002D4C File Offset: 0x00001D4C
		public static long URShift(long number, int bits)
		{
			if (number >= 0L)
			{
				return number >> bits;
			}
			return (number >> bits) + (2L << ~bits);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002D69 File Offset: 0x00001D69
		public static long URShift(long number, long bits)
		{
			return SupportClass.URShift(number, (int)bits);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002D74 File Offset: 0x00001D74
		public static int ReadInput(Stream sourceStream, byte[] target, int start, int count)
		{
			if (target.Length == 0)
			{
				return 0;
			}
			byte[] array = new byte[target.Length];
			int num = sourceStream.Read(array, start, count);
			if (num == 0)
			{
				return -1;
			}
			for (int i = start; i < start + num; i++)
			{
				target[i] = array[i];
			}
			return num;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002DB8 File Offset: 0x00001DB8
		public static int ReadInput(TextReader sourceTextReader, byte[] target, int start, int count)
		{
			if (target.Length == 0)
			{
				return 0;
			}
			char[] array = new char[target.Length];
			int num = sourceTextReader.Read(array, start, count);
			if (num == 0)
			{
				return -1;
			}
			for (int i = start; i < start + num; i++)
			{
				target[i] = (byte)array[i];
			}
			return num;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002DFA File Offset: 0x00001DFA
		public static byte[] ToByteArray(string sourceString)
		{
			return Encoding.UTF8.GetBytes(sourceString);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002E07 File Offset: 0x00001E07
		public static char[] ToCharArray(byte[] byteArray)
		{
			return Encoding.UTF8.GetChars(byteArray);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002E14 File Offset: 0x00001E14
		public static void Serialize(Stream stream, object objectToSend)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(stream, objectToSend);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002E30 File Offset: 0x00001E30
		public static void Serialize(BinaryWriter binaryWriter, object objectToSend)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(binaryWriter.BaseStream, objectToSend);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002E50 File Offset: 0x00001E50
		public static object Deserialize(BinaryReader binaryReader)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			return binaryFormatter.Deserialize(binaryReader.BaseStream);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002E6F File Offset: 0x00001E6F
		public static void WriteStackTrace(Exception throwable, TextWriter stream)
		{
			stream.Write(throwable.StackTrace);
			stream.Flush();
		}
	}
}
