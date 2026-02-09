using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001CE RID: 462
	public class BeginRecord : StandardRecord
	{
		// Token: 0x06001028 RID: 4136 RVA: 0x0003CD57 File Offset: 0x0003AF57
		public BeginRecord()
		{
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x0003CD5F File Offset: 0x0003AF5F
		public BeginRecord(RecordInputStream in1)
		{
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x0003CD68 File Offset: 0x0003AF68
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[BEGIN]\n");
			stringBuilder.Append("[/BEGIN]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x0003CD99 File Offset: 0x0003AF99
		public override void Serialize(ILittleEndianOutput out1)
		{
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600102C RID: 4140 RVA: 0x0003CD9B File Offset: 0x0003AF9B
		protected override int DataSize
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x0003CD9E File Offset: 0x0003AF9E
		public override short Sid
		{
			get
			{
				return 4147;
			}
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x0003CDA8 File Offset: 0x0003AFA8
		public override object Clone()
		{
			return new BeginRecord();
		}

		// Token: 0x0400095E RID: 2398
		public const short sid = 4147;

		// Token: 0x0400095F RID: 2399
		public static BeginRecord instance = new BeginRecord();
	}
}
