using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200020E RID: 526
	public class LeftMarginRecord : Record, Margin
	{
		// Token: 0x060012E5 RID: 4837 RVA: 0x000312F3 File Offset: 0x0002F4F3
		public LeftMarginRecord()
		{
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x000312FB File Offset: 0x0002F4FB
		public LeftMarginRecord(RecordInputStream in1)
		{
			this.field_1_margin = in1.ReadDouble();
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x00031310 File Offset: 0x0002F510
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[LeftMargin]\n");
			stringBuilder.Append("    .margin               = ").Append(" (").Append(this.Margin).Append(" )\n");
			stringBuilder.Append("[/LeftMargin]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x0003136C File Offset: 0x0002F56C
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 38);
			LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
			LittleEndian.PutDouble(data, 4 + offset, this.field_1_margin);
			return this.RecordSize;
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x060012E9 RID: 4841 RVA: 0x0003139E File Offset: 0x0002F59E
		public override int RecordSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x060012EA RID: 4842 RVA: 0x000313A2 File Offset: 0x0002F5A2
		public override short Sid
		{
			get
			{
				return 38;
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x060012EB RID: 4843 RVA: 0x000313A6 File Offset: 0x0002F5A6
		// (set) Token: 0x060012EC RID: 4844 RVA: 0x000313AE File Offset: 0x0002F5AE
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

		// Token: 0x060012ED RID: 4845 RVA: 0x000313B8 File Offset: 0x0002F5B8
		public override object Clone()
		{
			return new LeftMarginRecord
			{
				field_1_margin = this.field_1_margin
			};
		}

		// Token: 0x04000867 RID: 2151
		public const short sid = 38;

		// Token: 0x04000868 RID: 2152
		private double field_1_margin;
	}
}
