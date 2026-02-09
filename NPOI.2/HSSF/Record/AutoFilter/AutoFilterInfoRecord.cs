using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.AutoFilter
{
	// Token: 0x02000276 RID: 630
	public class AutoFilterInfoRecord : StandardRecord
	{
		// Token: 0x060016CB RID: 5835 RVA: 0x0003DB0D File Offset: 0x0003BD0D
		public AutoFilterInfoRecord()
		{
		}

		// Token: 0x060016CC RID: 5836 RVA: 0x0003DB15 File Offset: 0x0003BD15
		public AutoFilterInfoRecord(RecordInputStream in1)
		{
			this.field_1_cEntries = in1.ReadShort();
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x060016CD RID: 5837 RVA: 0x0003DB29 File Offset: 0x0003BD29
		public override short Sid
		{
			get
			{
				return 157;
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x060016CE RID: 5838 RVA: 0x0003DB30 File Offset: 0x0003BD30
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x060016CF RID: 5839 RVA: 0x0003DB33 File Offset: 0x0003BD33
		// (set) Token: 0x060016D0 RID: 5840 RVA: 0x0003DB3B File Offset: 0x0003BD3B
		public short NumberOfFilterColumns
		{
			get
			{
				return this.field_1_cEntries;
			}
			set
			{
				this.field_1_cEntries = value;
			}
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x0003DB44 File Offset: 0x0003BD44
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_cEntries);
		}

		// Token: 0x060016D2 RID: 5842 RVA: 0x0003DB54 File Offset: 0x0003BD54
		public override object Clone()
		{
			return new AutoFilterInfoRecord
			{
				field_1_cEntries = this.field_1_cEntries
			};
		}

		// Token: 0x04000A0C RID: 2572
		public const short sid = 157;

		// Token: 0x04000A0D RID: 2573
		private short field_1_cEntries;
	}
}
