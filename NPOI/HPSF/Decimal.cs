using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000012 RID: 18
	public class Decimal
	{
		// Token: 0x06000065 RID: 101 RVA: 0x00003434 File Offset: 0x00001634
		public Decimal(byte[] data, int startOffset)
		{
			this.field_1_wReserved = LittleEndian.GetShort(data, startOffset);
			int num = startOffset + 2;
			this.field_2_scale = data[num];
			num++;
			this.field_3_sign = data[num];
			num++;
			this.field_4_hi32 = LittleEndian.GetInt(data, num);
			num += 4;
			this.field_5_lo64 = LittleEndian.GetLong(data, num);
			num += 8;
		}

		// Token: 0x04000035 RID: 53
		public const int SIZE = 16;

		// Token: 0x04000036 RID: 54
		private short field_1_wReserved;

		// Token: 0x04000037 RID: 55
		private byte field_2_scale;

		// Token: 0x04000038 RID: 56
		private byte field_3_sign;

		// Token: 0x04000039 RID: 57
		private int field_4_hi32;

		// Token: 0x0400003A RID: 58
		private long field_5_lo64;
	}
}
