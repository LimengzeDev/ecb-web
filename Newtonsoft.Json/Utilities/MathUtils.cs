using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000D6 RID: 214
	internal class MathUtils
	{
		// Token: 0x060009DE RID: 2526 RVA: 0x00024665 File Offset: 0x00022865
		public static int IntLength(int i)
		{
			if (i < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (i == 0)
			{
				return 1;
			}
			return (int)Math.Floor(Math.Log10((double)i)) + 1;
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00024685 File Offset: 0x00022885
		public static char IntToHex(int n)
		{
			if (n <= 9)
			{
				return (char)(n + 48);
			}
			return (char)(n - 10 + 97);
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0002469A File Offset: 0x0002289A
		public static int? Min(int? val1, int? val2)
		{
			if (val1 == null)
			{
				return val2;
			}
			if (val2 == null)
			{
				return val1;
			}
			return new int?(Math.Min(val1.Value, val2.Value));
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x000246CA File Offset: 0x000228CA
		public static int? Max(int? val1, int? val2)
		{
			if (val1 == null)
			{
				return val2;
			}
			if (val2 == null)
			{
				return val1;
			}
			return new int?(Math.Max(val1.Value, val2.Value));
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x000246FA File Offset: 0x000228FA
		public static double? Max(double? val1, double? val2)
		{
			if (val1 == null)
			{
				return val2;
			}
			if (val2 == null)
			{
				return val1;
			}
			return new double?(Math.Max(val1.Value, val2.Value));
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0002472C File Offset: 0x0002292C
		public static bool ApproxEquals(double d1, double d2)
		{
			if (d1 == d2)
			{
				return true;
			}
			double num = (Math.Abs(d1) + Math.Abs(d2) + 10.0) * 2.220446049250313E-16;
			double num2 = d1 - d2;
			return -num < num2 && num > num2;
		}
	}
}
