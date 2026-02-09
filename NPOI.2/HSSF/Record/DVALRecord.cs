using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003A8 RID: 936
	public class DVALRecord : Record
	{
		// Token: 0x060021E4 RID: 8676 RVA: 0x00063110 File Offset: 0x00061310
		public DVALRecord()
		{
			this.field_cbo_id = -1;
			this.field_5_dv_no = 0;
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x00063128 File Offset: 0x00061328
		public DVALRecord(RecordInputStream in1)
		{
			this.field_1_options = in1.ReadShort();
			this.field_2_horiz_pos = in1.ReadInt();
			this.field_3_vert_pos = in1.ReadInt();
			this.field_cbo_id = in1.ReadInt();
			this.field_5_dv_no = in1.ReadInt();
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x00063177 File Offset: 0x00061377
		public void SetOptions(short field_1_options)
		{
			this.field_1_options = field_1_options;
		}

		// Token: 0x060021E7 RID: 8679 RVA: 0x00063180 File Offset: 0x00061380
		public void SetHorizontalPos(int field_2_horiz_pos)
		{
			this.field_2_horiz_pos = field_2_horiz_pos;
		}

		// Token: 0x060021E8 RID: 8680 RVA: 0x00063189 File Offset: 0x00061389
		public void SetVerticalPos(int field_3_vert_pos)
		{
			this.field_3_vert_pos = field_3_vert_pos;
		}

		// Token: 0x060021E9 RID: 8681 RVA: 0x00063192 File Offset: 0x00061392
		public void SetObjectID(int cboID)
		{
			this.field_cbo_id = cboID;
		}

		// Token: 0x060021EA RID: 8682 RVA: 0x0006319B File Offset: 0x0006139B
		public void SetDVRecNo(int dvNo)
		{
			this.field_5_dv_no = dvNo;
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x060021EB RID: 8683 RVA: 0x000631A4 File Offset: 0x000613A4
		public short Options
		{
			get
			{
				return this.field_1_options;
			}
		}

		// Token: 0x060021EC RID: 8684 RVA: 0x000631AC File Offset: 0x000613AC
		public int GetHorizontalPos()
		{
			return this.field_2_horiz_pos;
		}

		// Token: 0x060021ED RID: 8685 RVA: 0x000631B4 File Offset: 0x000613B4
		public int GetVerticalPos()
		{
			return this.field_3_vert_pos;
		}

		// Token: 0x060021EE RID: 8686 RVA: 0x000631BC File Offset: 0x000613BC
		public int GetObjectID()
		{
			return this.field_cbo_id;
		}

		// Token: 0x060021EF RID: 8687 RVA: 0x000631C4 File Offset: 0x000613C4
		public int GetDVRecNo()
		{
			return this.field_5_dv_no;
		}

		// Token: 0x060021F0 RID: 8688 RVA: 0x000631CC File Offset: 0x000613CC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DVAL]\n");
			stringBuilder.Append("    .options      = ").Append(this.Options).Append('\n');
			stringBuilder.Append("    .horizPos     = ").Append(this.GetHorizontalPos()).Append('\n');
			stringBuilder.Append("    .vertPos      = ").Append(this.GetVerticalPos()).Append('\n');
			stringBuilder.Append("    .comboObjectID   = ").Append(StringUtil.ToHexString(this.GetObjectID())).Append("\n");
			stringBuilder.Append("    .DVRecordsNumber = ").Append(StringUtil.ToHexString(this.GetDVRecNo())).Append("\n");
			stringBuilder.Append("[/DVAL]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060021F1 RID: 8689 RVA: 0x000632A4 File Offset: 0x000614A4
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, this.Sid);
			LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
			LittleEndian.PutShort(data, 4 + offset, this.Options);
			LittleEndian.PutInt(data, 6 + offset, this.GetHorizontalPos());
			LittleEndian.PutInt(data, 10 + offset, this.GetVerticalPos());
			LittleEndian.PutInt(data, 14 + offset, this.GetObjectID());
			LittleEndian.PutInt(data, 18 + offset, this.GetDVRecNo());
			return this.RecordSize;
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x060021F2 RID: 8690 RVA: 0x00063324 File Offset: 0x00061524
		public override int RecordSize
		{
			get
			{
				return 22;
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x060021F3 RID: 8691 RVA: 0x00063328 File Offset: 0x00061528
		public override short Sid
		{
			get
			{
				return 434;
			}
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x00063330 File Offset: 0x00061530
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

		// Token: 0x0400100B RID: 4107
		public const short sid = 434;

		// Token: 0x0400100C RID: 4108
		private short field_1_options;

		// Token: 0x0400100D RID: 4109
		private int field_2_horiz_pos;

		// Token: 0x0400100E RID: 4110
		private int field_3_vert_pos;

		// Token: 0x0400100F RID: 4111
		private int field_cbo_id;

		// Token: 0x04001010 RID: 4112
		private int field_5_dv_no;
	}
}
