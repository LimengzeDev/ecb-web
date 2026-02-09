using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.AutoFilter
{
	// Token: 0x02000185 RID: 389
	public class FilterModeRecord : StandardRecord
	{
		// Token: 0x06000E66 RID: 3686 RVA: 0x0002507D File Offset: 0x0002327D
		public FilterModeRecord()
		{
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x00025085 File Offset: 0x00023285
		public FilterModeRecord(RecordInputStream in1)
		{
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x0002508D File Offset: 0x0002328D
		public override short Sid
		{
			get
			{
				return 155;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x00025094 File Offset: 0x00023294
		protected override int DataSize
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x00025097 File Offset: 0x00023297
		public override void Serialize(LittleEndianOutput out1)
		{
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x0002509C File Offset: 0x0002329C
		public override object Clone()
		{
			return new FilterModeRecord();
		}

		// Token: 0x0400058D RID: 1421
		public const short sid = 155;
	}
}
