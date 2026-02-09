using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000251 RID: 593
	public class DVALRecord : StandardRecord
	{
		// Token: 0x06001552 RID: 5458 RVA: 0x0004D424 File Offset: 0x0004B624
		public DVALRecord()
		{
			this.field_cbo_id = -1;
			this.field_5_dv_no = 0;
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x0004D43C File Offset: 0x0004B63C
		public DVALRecord(RecordInputStream in1)
		{
			this.field_1_options = in1.ReadShort();
			this.field_2_horiz_pos = in1.ReadInt();
			this.field_3_vert_pos = in1.ReadInt();
			this.field_cbo_id = in1.ReadInt();
			this.field_5_dv_no = in1.ReadInt();
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001554 RID: 5460 RVA: 0x0004D48B File Offset: 0x0004B68B
		// (set) Token: 0x06001555 RID: 5461 RVA: 0x0004D493 File Offset: 0x0004B693
		public short Options
		{
			get
			{
				return this.field_1_options;
			}
			set
			{
				this.field_1_options = value;
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001556 RID: 5462 RVA: 0x0004D49C File Offset: 0x0004B69C
		// (set) Token: 0x06001557 RID: 5463 RVA: 0x0004D4A4 File Offset: 0x0004B6A4
		public int HorizontalPos
		{
			get
			{
				return this.field_2_horiz_pos;
			}
			set
			{
				this.field_2_horiz_pos = value;
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001558 RID: 5464 RVA: 0x0004D4AD File Offset: 0x0004B6AD
		// (set) Token: 0x06001559 RID: 5465 RVA: 0x0004D4B5 File Offset: 0x0004B6B5
		public int VerticalPos
		{
			get
			{
				return this.field_3_vert_pos;
			}
			set
			{
				this.field_3_vert_pos = value;
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x0600155A RID: 5466 RVA: 0x0004D4BE File Offset: 0x0004B6BE
		// (set) Token: 0x0600155B RID: 5467 RVA: 0x0004D4C6 File Offset: 0x0004B6C6
		public int ObjectID
		{
			get
			{
				return this.field_cbo_id;
			}
			set
			{
				this.field_cbo_id = value;
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x0600155C RID: 5468 RVA: 0x0004D4CF File Offset: 0x0004B6CF
		// (set) Token: 0x0600155D RID: 5469 RVA: 0x0004D4D7 File Offset: 0x0004B6D7
		public int DVRecNo
		{
			get
			{
				return this.field_5_dv_no;
			}
			set
			{
				this.field_5_dv_no = value;
			}
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x0004D4E0 File Offset: 0x0004B6E0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DVAL]\n");
			stringBuilder.Append("    .options      = ").Append(this.Options).Append('\n');
			stringBuilder.Append("    .horizPos     = ").Append(this.HorizontalPos).Append('\n');
			stringBuilder.Append("    .vertPos      = ").Append(this.VerticalPos).Append('\n');
			stringBuilder.Append("    .comboObjectID   = ").Append(StringUtil.ToHexString(this.ObjectID)).Append("\n");
			stringBuilder.Append("    .DVRecordsNumber = ").Append(StringUtil.ToHexString(this.DVRecNo)).Append("\n");
			stringBuilder.Append("[/DVAL]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x0004D5B7 File Offset: 0x0004B7B7
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.Options);
			out1.WriteInt(this.HorizontalPos);
			out1.WriteInt(this.VerticalPos);
			out1.WriteInt(this.ObjectID);
			out1.WriteInt(this.DVRecNo);
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001560 RID: 5472 RVA: 0x0004D5F5 File Offset: 0x0004B7F5
		protected override int DataSize
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001561 RID: 5473 RVA: 0x0004D5F9 File Offset: 0x0004B7F9
		public override short Sid
		{
			get
			{
				return 434;
			}
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x0004D600 File Offset: 0x0004B800
		public override object Clone()
		{
			return new DVALRecord
			{
				field_1_options = this.field_1_options,
				field_2_horiz_pos = this.field_2_horiz_pos,
				field_3_vert_pos = this.field_3_vert_pos,
				field_cbo_id = this.field_cbo_id,
				field_5_dv_no = this.field_5_dv_no
			};
		}

		// Token: 0x04000BD6 RID: 3030
		public const short sid = 434;

		// Token: 0x04000BD7 RID: 3031
		private short field_1_options;

		// Token: 0x04000BD8 RID: 3032
		private int field_2_horiz_pos;

		// Token: 0x04000BD9 RID: 3033
		private int field_3_vert_pos;

		// Token: 0x04000BDA RID: 3034
		private int field_cbo_id;

		// Token: 0x04000BDB RID: 3035
		private int field_5_dv_no;
	}
}
