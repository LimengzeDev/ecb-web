using System;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200006F RID: 111
	public class ContinueFrt12Record : RowDataRecord
	{
		// Token: 0x06000275 RID: 629 RVA: 0x0000A6C3 File Offset: 0x000088C3
		public ContinueFrt12Record(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000A6CC File Offset: 0x000088CC
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000A6D4 File Offset: 0x000088D4
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000A6DD File Offset: 0x000088DD
		public override short Sid
		{
			get
			{
				return 2175;
			}
		}

		// Token: 0x040001AE RID: 430
		public const short sid = 2175;
	}
}
