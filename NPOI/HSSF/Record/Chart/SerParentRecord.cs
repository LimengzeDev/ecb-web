using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000067 RID: 103
	public class SerParentRecord : RowDataRecord
	{
		// Token: 0x0600022F RID: 559 RVA: 0x00009EB0 File Offset: 0x000080B0
		public SerParentRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000230 RID: 560 RVA: 0x00009EB9 File Offset: 0x000080B9
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00009EC1 File Offset: 0x000080C1
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000232 RID: 562 RVA: 0x00009ECA File Offset: 0x000080CA
		public override short Sid
		{
			get
			{
				return 4170;
			}
		}

		// Token: 0x04000194 RID: 404
		public const short sid = 4170;
	}
}
