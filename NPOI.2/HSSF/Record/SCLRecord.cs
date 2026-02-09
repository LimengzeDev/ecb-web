using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000297 RID: 663
	public class SCLRecord : StandardRecord
	{
		// Token: 0x060017D9 RID: 6105 RVA: 0x00043098 File Offset: 0x00041298
		public SCLRecord()
		{
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x000430A0 File Offset: 0x000412A0
		public SCLRecord(RecordInputStream in1)
		{
			this.field_1_numerator = in1.ReadShort();
			this.field_2_denominator = in1.ReadShort();
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x000430C0 File Offset: 0x000412C0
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

		// Token: 0x060017DC RID: 6108 RVA: 0x00043193 File Offset: 0x00041393
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_numerator);
			out1.WriteShort((int)this.field_2_denominator);
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x060017DD RID: 6109 RVA: 0x000431AD File Offset: 0x000413AD
		protected override int DataSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x060017DE RID: 6110 RVA: 0x000431B0 File Offset: 0x000413B0
		public override short Sid
		{
			get
			{
				return 160;
			}
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x000431B8 File Offset: 0x000413B8
		public override object Clone()
		{
			return new SCLRecord
			{
				field_1_numerator = this.field_1_numerator,
				field_2_denominator = this.field_2_denominator
			};
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x060017E0 RID: 6112 RVA: 0x000431E4 File Offset: 0x000413E4
		// (set) Token: 0x060017E1 RID: 6113 RVA: 0x000431EC File Offset: 0x000413EC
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

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x060017E2 RID: 6114 RVA: 0x000431F5 File Offset: 0x000413F5
		// (set) Token: 0x060017E3 RID: 6115 RVA: 0x000431FD File Offset: 0x000413FD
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

		// Token: 0x04000B65 RID: 2917
		public const short sid = 160;

		// Token: 0x04000B66 RID: 2918
		private short field_1_numerator;

		// Token: 0x04000B67 RID: 2919
		private short field_2_denominator;
	}
}
