using System;
using System.IO;

namespace NPOI.HPSF
{
	// Token: 0x0200004E RID: 78
	public class MutableProperty : Property
	{
		// Token: 0x06000270 RID: 624 RVA: 0x00007259 File Offset: 0x00005459
		public MutableProperty()
		{
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00007261 File Offset: 0x00005461
		public MutableProperty(Property p)
		{
			this.ID = p.ID;
			this.Type = p.Type;
			this.Value = p.Value;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00007290 File Offset: 0x00005490
		public int Write(Stream out1, int codepage)
		{
			int num = 0;
			long num2 = this.Type;
			if (codepage == 1200 && num2 == 30L)
			{
				num2 = 31L;
			}
			num += TypeWriter.WriteUIntToStream(out1, (uint)num2);
			return num + VariantSupport.Write(out1, num2, this.Value, codepage);
		}
	}
}
