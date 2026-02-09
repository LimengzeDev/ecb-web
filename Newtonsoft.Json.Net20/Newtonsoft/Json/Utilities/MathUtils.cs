using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000086 RID: 134
	internal class MathUtils
	{
		// Token: 0x06000651 RID: 1617 RVA: 0x00019C54 File Offset: 0x00017E54
		public static int HexToInt(char h)
		{
			if (h >= '0' && h <= '9')
			{
				return (int)(h - '0');
			}
			if (h >= 'a' && h <= 'f')
			{
				return (int)(h - 'a' + '\n');
			}
			if (h >= 'A' && h <= 'F')
			{
				return (int)(h - 'A' + '\n');
			}
			return -1;
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00019CAC File Offset: 0x00017EAC
		public static char IntToHex(int n)
		{
			if (n <= 9)
			{
				return (char)(n + 48);
			}
			return (char)(n - 10 + 97);
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00019CC4 File Offset: 0x00017EC4
		public static int GetDecimalPlaces(double value)
		{
			int num = 10;
			double num2 = Math.Pow(0.1, (double)num);
			if (value == 0.0)
			{
				return 0;
			}
			int num3 = 0;
			while (value - Math.Floor(value) > num2 && num3 < num)
			{
				value *= 10.0;
				num3++;
			}
			return num3;
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00019D28 File Offset: 0x00017F28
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

		// Token: 0x06000655 RID: 1621 RVA: 0x00019D60 File Offset: 0x00017F60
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

		// Token: 0x06000656 RID: 1622 RVA: 0x00019D98 File Offset: 0x00017F98
		public static double? Min(double? val1, double? val2)
		{
			if (val1 == null)
			{
				return val2;
			}
			if (val2 == null)
			{
				return val1;
			}
			return new double?(Math.Min(val1.Value, val2.Value));
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00019DD0 File Offset: 0x00017FD0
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
	}
}
