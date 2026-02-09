using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002AB RID: 683
	public class SaveRecalcRecord : StandardRecord
	{
		// Token: 0x060019C6 RID: 6598 RVA: 0x0005B0B7 File Offset: 0x000592B7
		public SaveRecalcRecord()
		{
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x0005B0BF File Offset: 0x000592BF
		public SaveRecalcRecord(RecordInputStream in1)
		{
			this.field_1_recalc = in1.ReadShort();
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x060019C8 RID: 6600 RVA: 0x0005B0D3 File Offset: 0x000592D3
		// (set) Token: 0x060019C9 RID: 6601 RVA: 0x0005B0DE File Offset: 0x000592DE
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

		// Token: 0x060019CA RID: 6602 RVA: 0x0005B0F0 File Offset: 0x000592F0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SAVERECALC]\n");
			stringBuilder.Append("    .recalc         = ").Append(this.Recalc).Append("\n");
			stringBuilder.Append("[/SAVERECALC]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060019CB RID: 6603 RVA: 0x0005B142 File Offset: 0x00059342
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_recalc);
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x060019CC RID: 6604 RVA: 0x0005B150 File Offset: 0x00059350
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x060019CD RID: 6605 RVA: 0x0005B153 File Offset: 0x00059353
		public override short Sid
		{
			get
			{
				return 95;
			}
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x0005B158 File Offset: 0x00059358
		public override object Clone()
		{
			return new SaveRecalcRecord
			{
				field_1_recalc = this.field_1_recalc
			};
		}

		// Token: 0x04000EEC RID: 3820
		public const short sid = 95;

		// Token: 0x04000EED RID: 3821
		private short field_1_recalc;
	}
}
