using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200024B RID: 587
	public class DimensionsRecord : StandardRecord
	{
		// Token: 0x06001519 RID: 5401 RVA: 0x0004CE0A File Offset: 0x0004B00A
		public DimensionsRecord()
		{
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x0004CE14 File Offset: 0x0004B014
		public DimensionsRecord(RecordInputStream in1)
		{
			this.field_1_first_row = in1.ReadInt();
			this.field_2_last_row = in1.ReadInt();
			this.field_3_first_col = (int)in1.ReadShort();
			this.field_4_last_col = (int)in1.ReadShort();
			this.field_5_zero = in1.ReadShort();
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x0600151B RID: 5403 RVA: 0x0004CE63 File Offset: 0x0004B063
		// (set) Token: 0x0600151C RID: 5404 RVA: 0x0004CE6B File Offset: 0x0004B06B
		public int FirstRow
		{
			get
			{
				return this.field_1_first_row;
			}
			set
			{
				this.field_1_first_row = value;
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x0600151D RID: 5405 RVA: 0x0004CE74 File Offset: 0x0004B074
		// (set) Token: 0x0600151E RID: 5406 RVA: 0x0004CE7C File Offset: 0x0004B07C
		public int LastRow
		{
			get
			{
				return this.field_2_last_row;
			}
			set
			{
				this.field_2_last_row = value;
			}
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x0600151F RID: 5407 RVA: 0x0004CE85 File Offset: 0x0004B085
		// (set) Token: 0x06001520 RID: 5408 RVA: 0x0004CE8D File Offset: 0x0004B08D
		public int FirstCol
		{
			get
			{
				return this.field_3_first_col;
			}
			set
			{
				this.field_3_first_col = value;
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06001521 RID: 5409 RVA: 0x0004CE96 File Offset: 0x0004B096
		// (set) Token: 0x06001522 RID: 5410 RVA: 0x0004CE9E File Offset: 0x0004B09E
		public int LastCol
		{
			get
			{
				return this.field_4_last_col;
			}
			set
			{
				this.field_4_last_col = value;
			}
		}

		// Token: 0x06001523 RID: 5411 RVA: 0x0004CEA8 File Offset: 0x0004B0A8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DIMENSIONS]\n");
			stringBuilder.Append("    .firstrow       = ").Append(StringUtil.ToHexString(this.FirstRow)).Append("\n");
			stringBuilder.Append("    .lastrow        = ").Append(StringUtil.ToHexString(this.LastRow)).Append("\n");
			stringBuilder.Append("    .firstcol       = ").Append(StringUtil.ToHexString(this.FirstCol)).Append("\n");
			stringBuilder.Append("    .lastcol        = ").Append(StringUtil.ToHexString(this.LastCol)).Append("\n");
			stringBuilder.Append("    .zero           = ").Append(StringUtil.ToHexString(this.field_5_zero)).Append("\n");
			stringBuilder.Append("[/DIMENSIONS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001524 RID: 5412 RVA: 0x0004CF97 File Offset: 0x0004B197
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(this.FirstRow);
			out1.WriteInt(this.LastRow);
			out1.WriteShort(this.FirstCol);
			out1.WriteShort(this.LastCol);
			out1.WriteShort(0);
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06001525 RID: 5413 RVA: 0x0004CFD0 File Offset: 0x0004B1D0
		protected override int DataSize
		{
			get
			{
				return 14;
			}
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06001526 RID: 5414 RVA: 0x0004CFD4 File Offset: 0x0004B1D4
		public override short Sid
		{
			get
			{
				return 512;
			}
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x0004CFDC File Offset: 0x0004B1DC
		public override object Clone()
		{
			return new DimensionsRecord
			{
				field_1_first_row = this.field_1_first_row,
				field_2_last_row = this.field_2_last_row,
				field_3_first_col = this.field_3_first_col,
				field_4_last_col = this.field_4_last_col,
				field_5_zero = this.field_5_zero
			};
		}

		// Token: 0x04000BC4 RID: 3012
		public const short sid = 512;

		// Token: 0x04000BC5 RID: 3013
		private int field_1_first_row;

		// Token: 0x04000BC6 RID: 3014
		private int field_2_last_row;

		// Token: 0x04000BC7 RID: 3015
		private int field_3_first_col;

		// Token: 0x04000BC8 RID: 3016
		private int field_4_last_col;

		// Token: 0x04000BC9 RID: 3017
		private short field_5_zero;
	}
}
