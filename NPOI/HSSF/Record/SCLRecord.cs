using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002AD RID: 685
	public class SCLRecord : StandardRecord
	{
		// Token: 0x060019D8 RID: 6616 RVA: 0x0005B240 File Offset: 0x00059440
		public SCLRecord()
		{
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x0005B248 File Offset: 0x00059448
		public SCLRecord(RecordInputStream in1)
		{
			this.field_1_numerator = in1.ReadShort();
			this.field_2_denominator = in1.ReadShort();
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x0005B268 File Offset: 0x00059468
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SCL]\n");
			stringBuilder.Append("    .numerator            = ").Append("0x").Append(HexDump.ToHex(this.Numerator)).Append(" (").Append(this.Numerator).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .denominator          = ").Append("0x").Append(HexDump.ToHex(this.Denominator)).Append(" (").Append(this.Denominator).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/SCL]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x0005B33B File Offset: 0x0005953B
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_numerator);
			out1.WriteShort((int)this.field_2_denominator);
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x060019DC RID: 6620 RVA: 0x0005B355 File Offset: 0x00059555
		protected override int DataSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x060019DD RID: 6621 RVA: 0x0005B358 File Offset: 0x00059558
		public override short Sid
		{
			get
			{
				return 160;
			}
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x0005B360 File Offset: 0x00059560
		public override object Clone()
		{
			return new SCLRecord
			{
				field_1_numerator = this.field_1_numerator,
				field_2_denominator = this.field_2_denominator
			};
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x060019DF RID: 6623 RVA: 0x0005B38C File Offset: 0x0005958C
		// (set) Token: 0x060019E0 RID: 6624 RVA: 0x0005B394 File Offset: 0x00059594
		public short Numerator
		{
			get
			{
				return this.field_1_numerator;
			}
			set
			{
				this.field_1_numerator = value;
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x060019E1 RID: 6625 RVA: 0x0005B39D File Offset: 0x0005959D
		// (set) Token: 0x060019E2 RID: 6626 RVA: 0x0005B3A5 File Offset: 0x000595A5
		public short Denominator
		{
			get
			{
				return this.field_2_denominator;
			}
			set
			{
				this.field_2_denominator = value;
			}
		}

		// Token: 0x04000EF0 RID: 3824
		public const short sid = 160;

		// Token: 0x04000EF1 RID: 3825
		private short field_1_numerator;

		// Token: 0x04000EF2 RID: 3826
		private short field_2_denominator;
	}
}
