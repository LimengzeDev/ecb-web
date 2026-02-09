using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000116 RID: 278
	public class BottomMarginRecord : Record, Margin
	{
		// Token: 0x060009A9 RID: 2473 RVA: 0x000168B9 File Offset: 0x00014AB9
		public BottomMarginRecord()
		{
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x000168C1 File Offset: 0x00014AC1
		public BottomMarginRecord(RecordInputStream in1)
		{
			this.field_1_margin = in1.ReadDouble();
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x000168D8 File Offset: 0x00014AD8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[BottomMargin]\n");
			stringBuilder.Append("    .margin               = ").Append(" (").Append(this.Margin).Append(" )\n");
			stringBuilder.Append("[/BottomMargin]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00016934 File Offset: 0x00014B34
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 41);
			LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
			LittleEndian.PutDouble(data, 4 + offset, this.field_1_margin);
			return this.RecordSize;
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x00016966 File Offset: 0x00014B66
		public override int RecordSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x0001696A File Offset: 0x00014B6A
		public override short Sid
		{
			get
			{
				return 41;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x060009AF RID: 2479 RVA: 0x0001696E File Offset: 0x00014B6E
		// (set) Token: 0x060009B0 RID: 2480 RVA: 0x00016976 File Offset: 0x00014B76
		public double Margin
		{
			get
			{
				return this.field_1_margin;
			}
			set
			{
				this.field_1_margin = value;
			}
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x00016980 File Offset: 0x00014B80
		public override object Clone()
		{
			return new BottomMarginRecord
			{
				field_1_margin = this.field_1_margin
			};
		}

		// Token: 0x040003ED RID: 1005
		public const short sid = 41;

		// Token: 0x040003EE RID: 1006
		private double field_1_margin;
	}
}
