using System;

namespace NPOI.HSSF.Util
{
	// Token: 0x020003C1 RID: 961
	public class RKUtil
	{
		// Token: 0x06002680 RID: 9856 RVA: 0x0007B07C File Offset: 0x0007927C
		public static double DecodeNumber(int number)
		{
			long num = (long)number;
			num >>= 2;
			double num2;
			if ((number & 2) == 2)
			{
				num2 = (double)num;
			}
			else
			{
				num2 = BitConverter.Int64BitsToDouble(num << 34);
			}
			if ((number & 1) == 1)
			{
				num2 /= 100.0;
			}
			return num2;
		}
	}
}
