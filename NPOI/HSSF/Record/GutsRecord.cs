using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200026A RID: 618
	public class GutsRecord : StandardRecord
	{
		// Token: 0x06001702 RID: 5890 RVA: 0x00052214 File Offset: 0x00050414
		public GutsRecord()
		{
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x0005221C File Offset: 0x0005041C
		public GutsRecord(RecordInputStream in1)
		{
			this.field_1_left_row_gutter = in1.ReadShort();
			this.field_2_top_col_gutter = in1.ReadShort();
			this.field_3_row_level_max = in1.ReadShort();
			this.field_4_col_level_max = in1.ReadShort();
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06001704 RID: 5892 RVA: 0x00052254 File Offset: 0x00050454
		// (set) Token: 0x06001705 RID: 5893 RVA: 0x0005225C File Offset: 0x0005045C
		public short LeftRowGutter
		{
			get
			{
				return this.field_1_left_row_gutter;
			}
			set
			{
				this.field_1_left_row_gutter = value;
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06001706 RID: 5894 RVA: 0x00052265 File Offset: 0x00050465
		// (set) Token: 0x06001707 RID: 5895 RVA: 0x0005226D File Offset: 0x0005046D
		public short TopColGutter
		{
			get
			{
				return this.field_2_top_col_gutter;
			}
			set
			{
				this.field_2_top_col_gutter = value;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06001708 RID: 5896 RVA: 0x00052276 File Offset: 0x00050476
		// (set) Token: 0x06001709 RID: 5897 RVA: 0x0005227E File Offset: 0x0005047E
		public short RowLevelMax
		{
			get
			{
				return this.field_3_row_level_max;
			}
			set
			{
				this.field_3_row_level_max = value;
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x0600170A RID: 5898 RVA: 0x00052287 File Offset: 0x00050487
		// (set) Token: 0x0600170B RID: 5899 RVA: 0x0005228F File Offset: 0x0005048F
		public short ColLevelMax
		{
			get
			{
				return this.field_4_col_level_max;
			}
			set
			{
				this.field_4_col_level_max = value;
			}
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x00052298 File Offset: 0x00050498
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[GUTS]\n");
			stringBuilder.Append("    .leftgutter     = ").Append(StringUtil.ToHexString(this.LeftRowGutter)).Append("\n");
			stringBuilder.Append("    .topgutter      = ").Append(StringUtil.ToHexString(this.TopColGutter)).Append("\n");
			stringBuilder.Append("    .rowlevelmax    = ").Append(StringUtil.ToHexString(this.RowLevelMax)).Append("\n");
			stringBuilder.Append("    .collevelmax    = ").Append(StringUtil.ToHexString(this.ColLevelMax)).Append("\n");
			stringBuilder.Append("[/GUTS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x00052361 File Offset: 0x00050561
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.LeftRowGutter);
			out1.WriteShort((int)this.TopColGutter);
			out1.WriteShort((int)this.RowLevelMax);
			out1.WriteShort((int)this.ColLevelMax);
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x0600170E RID: 5902 RVA: 0x00052393 File Offset: 0x00050593
		protected override int DataSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x0600170F RID: 5903 RVA: 0x00052396 File Offset: 0x00050596
		public override short Sid
		{
			get
			{
				return 128;
			}
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x000523A0 File Offset: 0x000505A0
		public override object Clone()
		{
			return new GutsRecord
			{
				field_1_left_row_gutter = this.field_1_left_row_gutter,
				field_2_top_col_gutter = this.field_2_top_col_gutter,
				field_3_row_level_max = this.field_3_row_level_max,
				field_4_col_level_max = this.field_4_col_level_max
			};
		}

		// Token: 0x04000D8B RID: 3467
		public const short sid = 128;

		// Token: 0x04000D8C RID: 3468
		private short field_1_left_row_gutter;

		// Token: 0x04000D8D RID: 3469
		private short field_2_top_col_gutter;

		// Token: 0x04000D8E RID: 3470
		private short field_3_row_level_max;

		// Token: 0x04000D8F RID: 3471
		private short field_4_col_level_max;
	}
}
