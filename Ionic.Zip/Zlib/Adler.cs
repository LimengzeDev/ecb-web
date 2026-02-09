using System;

namespace Ionic.Zlib
{
	// Token: 0x02000053 RID: 83
	internal sealed class Adler
	{
		// Token: 0x060003EC RID: 1004 RVA: 0x0001C23C File Offset: 0x0001A43C
		internal static uint Adler32(uint adler, byte[] buf, int index, int len)
		{
			uint result;
			if (buf == null)
			{
				result = 1U;
			}
			else
			{
				int num = (int)(adler & 65535U);
				int num2 = (int)(adler >> 16 & 65535U);
				while (len > 0)
				{
					int i = (len < Adler.NMAX) ? len : Adler.NMAX;
					len -= i;
					while (i >= 16)
					{
						num += (int)buf[index++];
						num2 += num;
						num += (int)buf[index++];
						num2 += num;
						num += (int)buf[index++];
						num2 += num;
						num += (int)buf[index++];
						num2 += num;
						num += (int)buf[index++];
						num2 += num;
						num += (int)buf[index++];
						num2 += num;
						num += (int)buf[index++];
						num2 += num;
						num += (int)buf[index++];
						num2 += num;
						num += (int)buf[index++];
						num2 += num;
						num += (int)buf[index++];
						num2 += num;
						num += (int)buf[index++];
						num2 += num;
						num += (int)buf[index++];
						num2 += num;
						num += (int)buf[index++];
						num2 += num;
						num += (int)buf[index++];
						num2 += num;
						num += (int)buf[index++];
						num2 += num;
						num += (int)buf[index++];
						num2 += num;
						i -= 16;
					}
					if (i != 0)
					{
						do
						{
							num += (int)buf[index++];
							num2 += num;
						}
						while (--i != 0);
					}
					num %= Adler.BASE;
					num2 %= Adler.BASE;
				}
				result = (uint)(num2 << 16 | num);
			}
			return result;
		}

		// Token: 0x040002A0 RID: 672
		private static readonly int BASE = 65521;

		// Token: 0x040002A1 RID: 673
		private static readonly int NMAX = 5552;
	}
}
