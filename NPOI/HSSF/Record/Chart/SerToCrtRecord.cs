using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000068 RID: 104
	public class SerToCrtRecord : StandardRecord
	{
		// Token: 0x06000233 RID: 563 RVA: 0x00009ED1 File Offset: 0x000080D1
		public SerToCrtRecord()
		{
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00009ED9 File Offset: 0x000080D9
		public SerToCrtRecord(RecordInputStream in1)
		{
			this.field_1_chartGroupIndex = in1.ReadShort();
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00009EF0 File Offset: 0x000080F0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SERTOCRT]\n");
			stringBuilder.Append("    .chartGroupIndex      = ").Append("0x").Append(HexDump.ToHex(this.ChartGroupIndex)).Append(" (").Append(this.ChartGroupIndex).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/SERTOCRT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00009F72 File Offset: 0x00008172
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_chartGroupIndex);
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000237 RID: 567 RVA: 0x00009F80 File Offset: 0x00008180
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000238 RID: 568 RVA: 0x00009F83 File Offset: 0x00008183
		public override short Sid
		{
			get
			{
				return 4165;
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00009F8C File Offset: 0x0000818C
		public override object Clone()
		{
			return new SerToCrtRecord
			{
				field_1_chartGroupIndex = this.field_1_chartGroupIndex
			};
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00009FAC File Offset: 0x000081AC
		// (set) Token: 0x0600023B RID: 571 RVA: 0x00009FB4 File Offset: 0x000081B4
		public short ChartGroupIndex
		{
			get
			{
				return this.field_1_chartGroupIndex;
			}
			set
			{
				this.field_1_chartGroupIndex = value;
			}
		}

		// Token: 0x04000195 RID: 405
		public const short sid = 4165;

		// Token: 0x04000196 RID: 406
		private short field_1_chartGroupIndex;
	}
}
