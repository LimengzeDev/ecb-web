using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003EA RID: 1002
	public class RightMarginRecord : Record, Margin
	{
		// Token: 0x06002435 RID: 9269 RVA: 0x0006CA11 File Offset: 0x0006AC11
		public RightMarginRecord()
		{
		}

		// Token: 0x06002436 RID: 9270 RVA: 0x0006CA19 File Offset: 0x0006AC19
		public RightMarginRecord(RecordInputStream in1)
		{
			this.field_1_margin = in1.ReadDouble();
		}

		// Token: 0x06002437 RID: 9271 RVA: 0x0006CA30 File Offset: 0x0006AC30
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[RightMargin]\n");
			stringBuilder.Append("    .margin               = ").Append(" (").Append(this.Margin).Append(" )\n");
			stringBuilder.Append("[/RightMargin]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x0006CA8C File Offset: 0x0006AC8C
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 39);
			LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
			LittleEndian.PutDouble(data, 4 + offset, this.field_1_margin);
			return this.RecordSize;
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x06002439 RID: 9273 RVA: 0x0006CABE File Offset: 0x0006ACBE
		public override int RecordSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x0600243A RID: 9274 RVA: 0x0006CAC2 File Offset: 0x0006ACC2
		public override short Sid
		{
			get
			{
				return 39;
			}
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x0600243B RID: 9275 RVA: 0x0006CAC6 File Offset: 0x0006ACC6
		// (set) Token: 0x0600243C RID: 9276 RVA: 0x0006CACE File Offset: 0x0006ACCE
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

		// Token: 0x0600243D RID: 9277 RVA: 0x0006CAD8 File Offset: 0x0006ACD8
		public override object Clone()
		{
			return new RightMarginRecord
			{
				field_1_margin = this.field_1_margin
			};
		}

		// Token: 0x04001117 RID: 4375
		public const short sid = 39;

		// Token: 0x04001118 RID: 4376
		private double field_1_margin;
	}
}
