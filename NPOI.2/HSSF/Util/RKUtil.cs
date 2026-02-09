using System;

namespace NPOI.HSSF.Util
{
	// Token: 0x02000235 RID: 565
	public class RKUtil
	{
		// Token: 0x060014A7 RID: 5287 RVA: 0x00037A94 File Offset: 0x00035C94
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
