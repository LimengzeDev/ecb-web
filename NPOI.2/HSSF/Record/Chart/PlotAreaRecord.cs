using System;
using System.Text;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000040 RID: 64
	public class PlotAreaRecord : StandardRecord
	{
		// Token: 0x06000229 RID: 553 RVA: 0x00006512 File Offset: 0x00004712
		public PlotAreaRecord()
		{
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000651A File Offset: 0x0000471A
		public PlotAreaRecord(RecordInputStream in1)
		{
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00006524 File Offset: 0x00004724
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PLOTAREA]\n");
			stringBuilder.Append("[/PLOTAREA]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00006555 File Offset: 0x00004755
		public override void Serialize(LittleEndianOutput out1)
		{
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600022D RID: 557 RVA: 0x00006557 File Offset: 0x00004757
		protected override int DataSize
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000655A File Offset: 0x0000475A
		public override short Sid
		{
			get
			{
				return 4149;
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00006564 File Offset: 0x00004764
		public override object Clone()
		{
			return new PlotAreaRecord();
		}

		// Token: 0x04000102 RID: 258
		public const short sid = 4149;
	}
}
