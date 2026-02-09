using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000208 RID: 520
	public class SaveRecalcRecord : Record
	{
		// Token: 0x060012B4 RID: 4788 RVA: 0x00030715 File Offset: 0x0002E915
		public SaveRecalcRecord()
		{
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x0003071D File Offset: 0x0002E91D
		public SaveRecalcRecord(RecordInputStream in1)
		{
			this.field_1_recalc = in1.ReadShort();
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x060012B6 RID: 4790 RVA: 0x00030731 File Offset: 0x0002E931
		// (set) Token: 0x060012B7 RID: 4791 RVA: 0x0003073C File Offset: 0x0002E93C
		public bool Recalc
		{
			get
			{
				return this.field_1_recalc == 1;
			}
			set
			{
				this.field_1_recalc = (value ? 1 : 0);
			}
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x0003074C File Offset: 0x0002E94C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SAVERECALC]\n");
			stringBuilder.Append("    .recalc         = ").Append(this.Recalc).Append("\n");
			stringBuilder.Append("[/SAVERECALC]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x0003079E File Offset: 0x0002E99E
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 95);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.field_1_recalc);
			return this.RecordSize;
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x060012BA RID: 4794 RVA: 0x000307C8 File Offset: 0x0002E9C8
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x060012BB RID: 4795 RVA: 0x000307CB File Offset: 0x0002E9CB
		public override short Sid
		{
			get
			{
				return 95;
			}
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x000307D0 File Offset: 0x0002E9D0
		public override object Clone()
		{
			return new SaveRecalcRecord
			{
				field_1_recalc = this.field_1_recalc
			};
		}

		// Token: 0x04000857 RID: 2135
		public const short sid = 95;

		// Token: 0x04000858 RID: 2136
		private short field_1_recalc;
	}
}
