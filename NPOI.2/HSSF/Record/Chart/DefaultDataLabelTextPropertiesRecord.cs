using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020000D4 RID: 212
	public class DefaultDataLabelTextPropertiesRecord : StandardRecord
	{
		// Token: 0x060006E1 RID: 1761 RVA: 0x0000FF8A File Offset: 0x0000E18A
		public DefaultDataLabelTextPropertiesRecord()
		{
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0000FF92 File Offset: 0x0000E192
		public DefaultDataLabelTextPropertiesRecord(RecordInputStream in1)
		{
			this.field_1_categoryDataType = in1.ReadShort();
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0000FFA8 File Offset: 0x0000E1A8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DEFAULTTEXT]\n");
			stringBuilder.Append("    .categoryDataType     = ").Append("0x").Append(HexDump.ToHex((short)this.CategoryDataType)).Append(" (").Append(this.CategoryDataType).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/DEFAULTTEXT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0001002F File Offset: 0x0000E22F
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_categoryDataType);
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x0001003D File Offset: 0x0000E23D
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x00010040 File Offset: 0x0000E240
		public override short Sid
		{
			get
			{
				return 4132;
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00010048 File Offset: 0x0000E248
		public override object Clone()
		{
			return new DefaultDataLabelTextPropertiesRecord
			{
				field_1_categoryDataType = this.field_1_categoryDataType
			};
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x00010068 File Offset: 0x0000E268
		// (set) Token: 0x060006E9 RID: 1769 RVA: 0x00010070 File Offset: 0x0000E270
		public CategoryDataType CategoryDataType
		{
			get
			{
				return (CategoryDataType)this.field_1_categoryDataType;
			}
			set
			{
				this.field_1_categoryDataType = (short)value;
			}
		}

		// Token: 0x04000315 RID: 789
		public const short sid = 4132;

		// Token: 0x04000316 RID: 790
		private short field_1_categoryDataType;
	}
}
