using System;
using System.IO;

namespace NPOI.HPSF
{
	// Token: 0x02000141 RID: 321
	public class MutableProperty : Property
	{
		// Token: 0x060008F3 RID: 2291 RVA: 0x00024A11 File Offset: 0x00022C11
		public MutableProperty()
		{
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x00024A19 File Offset: 0x00022C19
		public MutableProperty(Property p)
		{
			this.ID = p.ID;
			this.Type = p.Type;
			this.Value = p.Value;
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x00024A48 File Offset: 0x00022C48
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
