using System;
using System.Text;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000245 RID: 581
	[Obsolete("Not found in poi,is it useful?")]
	public interface CustomField : ICloneable
	{
		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x060014E2 RID: 5346
		int Size { get; }

		// Token: 0x060014E3 RID: 5347
		int FillField(RecordInputStream in1);

		// Token: 0x060014E4 RID: 5348
		void ToString(StringBuilder str);

		// Token: 0x060014E5 RID: 5349
		int SerializeField(int offset, byte[] data);
	}
}
