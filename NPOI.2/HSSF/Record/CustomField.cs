using System;
using System.Text;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000221 RID: 545
	public interface CustomField : ICloneable
	{
		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x060013AA RID: 5034
		int Size { get; }

		// Token: 0x060013AB RID: 5035
		int FillField(RecordInputStream in1);

		// Token: 0x060013AC RID: 5036
		void ToString(StringBuilder str);

		// Token: 0x060013AD RID: 5037
		int SerializeField(int offset, byte[] data);
	}
}
