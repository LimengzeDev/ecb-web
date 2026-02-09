using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200004B RID: 75
	public class BopPopCustomRecord : RowDataRecord
	{
		// Token: 0x06000177 RID: 375 RVA: 0x00008B6D File Offset: 0x00006D6D
		public BopPopCustomRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00008B76 File Offset: 0x00006D76
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00008B7E File Offset: 0x00006D7E
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00008B87 File Offset: 0x00006D87
		public override short Sid
		{
			get
			{
				return 4199;
			}
		}

		// Token: 0x0400014D RID: 333
		public const short sid = 4199;
	}
}
