using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200030D RID: 781
	public class NumberFormatIndexRecord : StandardRecord
	{
		// Token: 0x06001CD0 RID: 7376 RVA: 0x00052383 File Offset: 0x00050583
		public NumberFormatIndexRecord()
		{
		}

		// Token: 0x06001CD1 RID: 7377 RVA: 0x0005238B File Offset: 0x0005058B
		public NumberFormatIndexRecord(RecordInputStream in1)
		{
			this.field_1_formatIndex = in1.ReadShort();
		}

		// Token: 0x06001CD2 RID: 7378 RVA: 0x000523A0 File Offset: 0x000505A0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[IFMT]\n");
			stringBuilder.Append("    .formatIndex          = ").Append("0x").Append(HexDump.ToHex(this.FormatIndex)).Append(" (").Append(this.FormatIndex).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/IFMT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001CD3 RID: 7379 RVA: 0x00052422 File Offset: 0x00050622
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_formatIndex);
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06001CD4 RID: 7380 RVA: 0x00052430 File Offset: 0x00050630
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06001CD5 RID: 7381 RVA: 0x00052433 File Offset: 0x00050633
		public override short Sid
		{
			get
			{
				return 4174;
			}
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x0005243C File Offset: 0x0005063C
		public override object Clone()
		{
			return new NumberFormatIndexRecord
			{
				field_1_formatIndex = this.field_1_formatIndex
			};
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06001CD7 RID: 7383 RVA: 0x0005245C File Offset: 0x0005065C
		// (set) Token: 0x06001CD8 RID: 7384 RVA: 0x00052464 File Offset: 0x00050664
		public short FormatIndex
		{
			get
			{
				return this.field_1_formatIndex;
			}
			set
			{
				this.field_1_formatIndex = value;
			}
		}

		// Token: 0x04000D9F RID: 3487
		public const short sid = 4174;

		// Token: 0x04000DA0 RID: 3488
		private short field_1_formatIndex;
	}
}
