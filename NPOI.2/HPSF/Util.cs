using System;
using System.Collections;

namespace NPOI.HPSF
{
	// Token: 0x020001BD RID: 445
	public class Util
	{
		// Token: 0x060010F8 RID: 4344 RVA: 0x0002D388 File Offset: 0x0002B588
		public static void Copy(byte[] src, int srcOffSet, int Length, byte[] dst, int dstOffSet)
		{
			for (int i = 0; i < Length; i++)
			{
				dst[dstOffSet + i] = src[srcOffSet + i];
			}
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x0002D3AC File Offset: 0x0002B5AC
		public static byte[] Cat(byte[][] byteArrays)
		{
			int num = 0;
			for (int i = 0; i < byteArrays.Length; i++)
			{
				num += byteArrays[i].Length;
			}
			byte[] array = new byte[num];
			int num2 = 0;
			for (int j = 0; j < byteArrays.Length; j++)
			{
				for (int k = 0; k < byteArrays[j].Length; k++)
				{
					array[num2++] = byteArrays[j][k];
				}
			}
			return array;
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x0002D410 File Offset: 0x0002B610
		public static byte[] Copy(byte[] src, int offset, int Length)
		{
			byte[] array = new byte[Length];
			Util.Copy(src, offset, Length, array, 0);
			return array;
		}

		// Token: 0x060010FB RID: 4347 RVA: 0x0002D430 File Offset: 0x0002B630
		public static DateTime FiletimeToDate(int high, int low)
		{
			long filetime = (long)high << 32 | ((long)low & (long)((ulong)-1));
			return Util.FiletimeToDate(filetime);
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x0002D44F File Offset: 0x0002B64F
		public static DateTime FiletimeToDate(long filetime)
		{
			return DateTime.FromFileTime(filetime);
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x0002D457 File Offset: 0x0002B657
		public static long DateToFileTime(DateTime dateTime)
		{
			return dateTime.ToFileTime();
		}

		// Token: 0x060010FE RID: 4350 RVA: 0x0002D460 File Offset: 0x0002B660
		public static bool AreEqual(IList c1, IList c2)
		{
			return Util.internalEquals(c1, c2);
		}

		// Token: 0x060010FF RID: 4351 RVA: 0x0002D46C File Offset: 0x0002B66C
		private static bool internalEquals(IList c1, IList c2)
		{
			foreach (object obj in c1)
			{
				bool flag = false;
				IEnumerator enumerator2 = c2.GetEnumerator();
				while (!flag && enumerator2.MoveNext())
				{
					object obj2 = enumerator2.Current;
					if (obj.Equals(obj2))
					{
						flag = true;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x0002D4C4 File Offset: 0x0002B6C4
		public static byte[] Pad4(byte[] ba)
		{
			int num = 4;
			int num2 = ba.Length % num;
			byte[] array;
			if (num2 == 0)
			{
				array = ba;
			}
			else
			{
				num2 = num - num2;
				array = new byte[ba.Length + num2];
				Array.Copy(ba, array, ba.Length);
			}
			return array;
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x0002D4FC File Offset: 0x0002B6FC
		public static char[] Pad4(char[] ca)
		{
			int num = 4;
			int num2 = ca.Length % num;
			char[] array;
			if (num2 == 0)
			{
				array = ca;
			}
			else
			{
				num2 = num - num2;
				array = new char[ca.Length + num2];
				Array.Copy(ca, array, ca.Length);
			}
			return array;
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x0002D532 File Offset: 0x0002B732
		public static char[] Pad4(string s)
		{
			return Util.Pad4(s.ToCharArray());
		}

		// Token: 0x04000761 RID: 1889
		public static long EPOCH_DIFF = new DateTime(1970, 1, 1).Ticks;
	}
}
