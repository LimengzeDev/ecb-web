using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.AutoFilter
{
	// Token: 0x020000E4 RID: 228
	public class FilterModeRecord : StandardRecord
	{
		// Token: 0x0600055A RID: 1370 RVA: 0x00013AB9 File Offset: 0x00011CB9
		public FilterModeRecord()
		{
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00013AC1 File Offset: 0x00011CC1
		public FilterModeRecord(RecordInputStream in1)
		{
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x00013AC9 File Offset: 0x00011CC9
		public override short Sid
		{
			get
			{
				return 155;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00013AD0 File Offset: 0x00011CD0
		protected override int DataSize
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00013AD3 File Offset: 0x00011CD3
		public override void Serialize(ILittleEndianOutput out1)
		{
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00013AD8 File Offset: 0x00011CD8
		public override object Clone()
		{
			return new FilterModeRecord();
		}

		// Token: 0x040003C4 RID: 964
		public const short sid = 155;
	}
}
