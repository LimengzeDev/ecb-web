using System;
using System.Collections;

namespace NPOI.HPSF
{
	// Token: 0x02000160 RID: 352
	public class Util
	{
		// Token: 0x06000A3D RID: 2621 RVA: 0x00027B54 File Offset: 0x00025D54
		public static void Copy(byte[] src, int srcOffSet, int Length, byte[] dst, int dstOffSet)
		{
			for (int i = 0; i < Length; i++)
			{
				dst[dstOffSet + i] = src[srcOffSet + i];
			}
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00027B78 File Offset: 0x00025D78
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

		// Token: 0x06000A3F RID: 2623 RVA: 0x00027BDC File Offset: 0x00025DDC
		public static byte[] Copy(byte[] src, int offset, int Length)
		{
			byte[] array = new byte[Length];
			Util.Copy(src, offset, Length, array, 0);
			return array;
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x00027BFC File Offset: 0x00025DFC
		public static DateTime FiletimeToDate(int high, int low)
		{
			long filetime = (long)high << 32 | ((long)low & (long)((ulong)-1));
			return Util.FiletimeToDate(filetime);
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00027C1B File Offset: 0x00025E1B
		public static DateTime FiletimeToDate(long filetime)
		{
			return DateTime.FromFileTime(filetime);
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00027C23 File Offset: 0x00025E23
		public static long DateToFileTime(DateTime dateTime)
		{
			return dateTime.ToFileTime();
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00027C2C File Offset: 0x00025E2C
		public static bool AreEqual(IList c1, IList c2)
		{
			return Util.internalEquals(c1, c2);
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00027C38 File Offset: 0x00025E38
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

		// Token: 0x06000A45 RID: 2629 RVA: 0x00027C90 File Offset: 0x00025E90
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

		// Token: 0x06000A46 RID: 2630 RVA: 0x00027CC8 File Offset: 0x00025EC8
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

		// Token: 0x06000A47 RID: 2631 RVA: 0x00027CFE File Offset: 0x00025EFE
		public static char[] Pad4(string s)
		{
			return Util.Pad4(s.ToCharArray());
		}

		// Token: 0x0400070B RID: 1803
		public static readonly long EPOCH_DIFF = new DateTime(1970, 1, 1).Ticks;
	}
}
