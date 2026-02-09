using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000097 RID: 151
	public class DimensionsRecord : StandardRecord
	{
		// Token: 0x06000471 RID: 1137 RVA: 0x0000B270 File Offset: 0x00009470
		public DimensionsRecord()
		{
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0000B278 File Offset: 0x00009478
		public DimensionsRecord(RecordInputStream in1)
		{
			this.field_1_first_row = in1.ReadInt();
			this.field_2_last_row = in1.ReadInt();
			this.field_3_first_col = (int)in1.ReadShort();
			this.field_4_last_col = (int)in1.ReadShort();
			this.field_5_zero = in1.ReadShort();
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x0000B2C7 File Offset: 0x000094C7
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x0000B2CF File Offset: 0x000094CF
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

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x0000B2D8 File Offset: 0x000094D8
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x0000B2E0 File Offset: 0x000094E0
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

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0000B2E9 File Offset: 0x000094E9
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x0000B2F1 File Offset: 0x000094F1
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

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x0000B2FA File Offset: 0x000094FA
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x0000B302 File Offset: 0x00009502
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

		// Token: 0x0600047B RID: 1147 RVA: 0x0000B30C File Offset: 0x0000950C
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

		// Token: 0x0600047C RID: 1148 RVA: 0x0000B3FB File Offset: 0x000095FB
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteInt(this.FirstRow);
			out1.WriteInt(this.LastRow);
			out1.WriteShort(this.FirstCol);
			out1.WriteShort(this.LastCol);
			out1.WriteShort(0);
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x0000B434 File Offset: 0x00009634
		protected override int DataSize
		{
			get
			{
				return 14;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x0000B438 File Offset: 0x00009638
		public override short Sid
		{
			get
			{
				return 512;
			}
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0000B440 File Offset: 0x00009640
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

		// Token: 0x040001FC RID: 508
		public const short sid = 512;

		// Token: 0x040001FD RID: 509
		private int field_1_first_row;

		// Token: 0x040001FE RID: 510
		private int field_2_last_row;

		// Token: 0x040001FF RID: 511
		private int field_3_first_col;

		// Token: 0x04000200 RID: 512
		private int field_4_last_col;

		// Token: 0x04000201 RID: 513
		private short field_5_zero;
	}
}
