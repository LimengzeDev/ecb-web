using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000066 RID: 102
	public class SerFmtRecord : RowDataRecord
	{
		// Token: 0x0600022B RID: 555 RVA: 0x00009E8F File Offset: 0x0000808F
		public SerFmtRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600022C RID: 556 RVA: 0x00009E98 File Offset: 0x00008098
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00009EA0 File Offset: 0x000080A0
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00009EA9 File Offset: 0x000080A9
		public override short Sid
		{
			get
			{
				return 4189;
			}
		}

		// Token: 0x04000193 RID: 403
		public const short sid = 4189;
	}
}
