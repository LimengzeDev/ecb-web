using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000069 RID: 105
	public class ShapePropsStreamRecord : RowDataRecord
	{
		// Token: 0x0600023C RID: 572 RVA: 0x00009FBD File Offset: 0x000081BD
		public ShapePropsStreamRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600023D RID: 573 RVA: 0x00009FC6 File Offset: 0x000081C6
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00009FCE File Offset: 0x000081CE
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600023F RID: 575 RVA: 0x00009FD7 File Offset: 0x000081D7
		public override short Sid
		{
			get
			{
				return 2212;
			}
		}

		// Token: 0x04000197 RID: 407
		public const short sid = 2212;
	}
}
