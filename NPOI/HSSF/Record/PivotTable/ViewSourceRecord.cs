using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.PivotTable
{
	// Token: 0x02000294 RID: 660
	public class ViewSourceRecord : StandardRecord
	{
		// Token: 0x060018AD RID: 6317 RVA: 0x0005796F File Offset: 0x00055B6F
		public ViewSourceRecord(RecordInputStream in1)
		{
			this.vs = (int)in1.ReadShort();
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x00057983 File Offset: 0x00055B83
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.vs);
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x060018AF RID: 6319 RVA: 0x00057991 File Offset: 0x00055B91
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060018B0 RID: 6320 RVA: 0x00057994 File Offset: 0x00055B94
		public override short Sid
		{
			get
			{
				return 227;
			}
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x0005799C File Offset: 0x00055B9C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SXVS]\n");
			stringBuilder.Append("    .vs      =").Append(HexDump.ShortToHex(this.vs)).Append('\n');
			stringBuilder.Append("[/SXVS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000E81 RID: 3713
		public const short sid = 227;

		// Token: 0x04000E82 RID: 3714
		private int vs;
	}
}
