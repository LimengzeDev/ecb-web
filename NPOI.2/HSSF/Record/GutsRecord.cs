using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000210 RID: 528
	public class GutsRecord : Record
	{
		// Token: 0x060012F8 RID: 4856 RVA: 0x0003146F File Offset: 0x0002F66F
		public GutsRecord()
		{
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x00031477 File Offset: 0x0002F677
		public GutsRecord(RecordInputStream in1)
		{
			this.field_1_left_row_gutter = in1.ReadShort();
			this.field_2_top_col_gutter = in1.ReadShort();
			this.field_3_row_level_max = in1.ReadShort();
			this.field_4_col_level_max = in1.ReadShort();
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x060012FA RID: 4858 RVA: 0x000314AF File Offset: 0x0002F6AF
		// (set) Token: 0x060012FB RID: 4859 RVA: 0x000314B7 File Offset: 0x0002F6B7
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

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x060012FC RID: 4860 RVA: 0x000314C0 File Offset: 0x0002F6C0
		// (set) Token: 0x060012FD RID: 4861 RVA: 0x000314C8 File Offset: 0x0002F6C8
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

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x060012FE RID: 4862 RVA: 0x000314D1 File Offset: 0x0002F6D1
		// (set) Token: 0x060012FF RID: 4863 RVA: 0x000314D9 File Offset: 0x0002F6D9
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

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06001300 RID: 4864 RVA: 0x000314E2 File Offset: 0x0002F6E2
		// (set) Token: 0x06001301 RID: 4865 RVA: 0x000314EA File Offset: 0x0002F6EA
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

		// Token: 0x06001302 RID: 4866 RVA: 0x000314F4 File Offset: 0x0002F6F4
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

		// Token: 0x06001303 RID: 4867 RVA: 0x000315C0 File Offset: 0x0002F7C0
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 128);
			LittleEndian.PutShort(data, 2 + offset, 8);
			LittleEndian.PutShort(data, 4 + offset, this.LeftRowGutter);
			LittleEndian.PutShort(data, 6 + offset, this.TopColGutter);
			LittleEndian.PutShort(data, 8 + offset, this.RowLevelMax);
			LittleEndian.PutShort(data, 10 + offset, this.ColLevelMax);
			return this.RecordSize;
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06001304 RID: 4868 RVA: 0x00031626 File Offset: 0x0002F826
		public override int RecordSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06001305 RID: 4869 RVA: 0x0003162A File Offset: 0x0002F82A
		public override short Sid
		{
			get
			{
				return 128;
			}
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x00031634 File Offset: 0x0002F834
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

		// Token: 0x0400086B RID: 2155
		public const short sid = 128;

		// Token: 0x0400086C RID: 2156
		private short field_1_left_row_gutter;

		// Token: 0x0400086D RID: 2157
		private short field_2_top_col_gutter;

		// Token: 0x0400086E RID: 2158
		private short field_3_row_level_max;

		// Token: 0x0400086F RID: 2159
		private short field_4_col_level_max;
	}
}
