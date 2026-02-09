using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200004C RID: 76
	public class BopPopRecord : RowDataRecord
	{
		// Token: 0x0600017B RID: 379 RVA: 0x00008B8E File Offset: 0x00006D8E
		public BopPopRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00008B97 File Offset: 0x00006D97
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00008B9F File Offset: 0x00006D9F
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00008BA8 File Offset: 0x00006DA8
		public override short Sid
		{
			get
			{
				return 4193;
			}
		}

		// Token: 0x0400014E RID: 334
		public const short sid = 4193;
	}
}
