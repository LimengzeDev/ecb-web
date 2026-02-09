using System;
using System.Text;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020003AA RID: 938
	public class EndRecord : StandardRecord
	{
		// Token: 0x06002201 RID: 8705 RVA: 0x0006364F File Offset: 0x0006184F
		public EndRecord()
		{
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x00063657 File Offset: 0x00061857
		public EndRecord(RecordInputStream in1)
		{
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x00063660 File Offset: 0x00061860
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[END]\n");
			stringBuilder.Append("[/END]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x00063691 File Offset: 0x00061891
		public override void Serialize(LittleEndianOutput out1)
		{
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06002205 RID: 8709 RVA: 0x00063693 File Offset: 0x00061893
		protected override int DataSize
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06002206 RID: 8710 RVA: 0x00063696 File Offset: 0x00061896
		public override short Sid
		{
			get
			{
				return 4148;
			}
		}

		// Token: 0x04001016 RID: 4118
		public const short sid = 4148;
	}
}
