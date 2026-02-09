using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001E3 RID: 483
	public class PlotAreaRecord : StandardRecord
	{
		// Token: 0x06001120 RID: 4384 RVA: 0x0003F9CF File Offset: 0x0003DBCF
		public PlotAreaRecord()
		{
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0003F9D7 File Offset: 0x0003DBD7
		public PlotAreaRecord(RecordInputStream in1)
		{
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x0003F9E0 File Offset: 0x0003DBE0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PLOTAREA]\n");
			stringBuilder.Append("[/PLOTAREA]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x0003FA11 File Offset: 0x0003DC11
		public override void Serialize(ILittleEndianOutput out1)
		{
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001124 RID: 4388 RVA: 0x0003FA13 File Offset: 0x0003DC13
		protected override int DataSize
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001125 RID: 4389 RVA: 0x0003FA16 File Offset: 0x0003DC16
		public override short Sid
		{
			get
			{
				return 4149;
			}
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x0003FA20 File Offset: 0x0003DC20
		public override object Clone()
		{
			return new PlotAreaRecord();
		}

		// Token: 0x040009ED RID: 2541
		public const short sid = 4149;
	}
}
