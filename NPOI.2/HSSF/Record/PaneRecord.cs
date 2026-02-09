using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002F5 RID: 757
	public class PaneRecord : Record
	{
		// Token: 0x06001C0B RID: 7179 RVA: 0x0004FFE0 File Offset: 0x0004E1E0
		public PaneRecord()
		{
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x0004FFE8 File Offset: 0x0004E1E8
		public PaneRecord(RecordInputStream in1)
		{
			this.field_1_x = in1.ReadShort();
			this.field_2_y = in1.ReadShort();
			this.field_3_topRow = in1.ReadShort();
			this.field_4_leftColumn = in1.ReadShort();
			this.field_5_activePane = in1.ReadShort();
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x00050038 File Offset: 0x0004E238
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PANE]\n");
			stringBuilder.Append("    .x                    = ").Append("0x").Append(HexDump.ToHex(this.X)).Append(" (").Append(this.X).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .y                    = ").Append("0x").Append(HexDump.ToHex(this.Y)).Append(" (").Append(this.Y).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .topRow               = ").Append("0x").Append(HexDump.ToHex(this.TopRow)).Append(" (").Append(this.TopRow).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .leftColumn           = ").Append("0x").Append(HexDump.ToHex(this.LeftColumn)).Append(" (").Append(this.LeftColumn).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .activePane           = ").Append("0x").Append(HexDump.ToHex(this.ActivePane)).Append(" (").Append(this.ActivePane).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/PANE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x00050200 File Offset: 0x0004E400
		public override int Serialize(int offset, byte[] data)
		{
			int num = 0;
			LittleEndian.PutShort(data, offset, 65);
			LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
			LittleEndian.PutShort(data, 4 + offset + num, this.field_1_x);
			LittleEndian.PutShort(data, 6 + offset + num, this.field_2_y);
			LittleEndian.PutShort(data, 8 + offset + num, this.field_3_topRow);
			LittleEndian.PutShort(data, 10 + offset + num, this.field_4_leftColumn);
			LittleEndian.PutShort(data, 12 + offset + num, this.field_5_activePane);
			return this.RecordSize;
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06001C0F RID: 7183 RVA: 0x00050287 File Offset: 0x0004E487
		public override int RecordSize
		{
			get
			{
				return 14;
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06001C10 RID: 7184 RVA: 0x0005028B File Offset: 0x0004E48B
		public override short Sid
		{
			get
			{
				return 65;
			}
		}

		// Token: 0x06001C11 RID: 7185 RVA: 0x00050290 File Offset: 0x0004E490
		public override object Clone()
		{
			return new PaneRecord
			{
				field_1_x = this.field_1_x,
				field_2_y = this.field_2_y,
				field_3_topRow = this.field_3_topRow,
				field_4_leftColumn = this.field_4_leftColumn,
				field_5_activePane = this.field_5_activePane
			};
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06001C12 RID: 7186 RVA: 0x000502E0 File Offset: 0x0004E4E0
		// (set) Token: 0x06001C13 RID: 7187 RVA: 0x000502E8 File Offset: 0x0004E4E8
		public short X
		{
			get
			{
				return this.field_1_x;
			}
			set
			{
				this.field_1_x = value;
			}
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06001C14 RID: 7188 RVA: 0x000502F1 File Offset: 0x0004E4F1
		// (set) Token: 0x06001C15 RID: 7189 RVA: 0x000502F9 File Offset: 0x0004E4F9
		public short Y
		{
			get
			{
				return this.field_2_y;
			}
			set
			{
				this.field_2_y = value;
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06001C16 RID: 7190 RVA: 0x00050302 File Offset: 0x0004E502
		// (set) Token: 0x06001C17 RID: 7191 RVA: 0x0005030A File Offset: 0x0004E50A
		public short TopRow
		{
			get
			{
				return this.field_3_topRow;
			}
			set
			{
				this.field_3_topRow = value;
			}
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06001C18 RID: 7192 RVA: 0x00050313 File Offset: 0x0004E513
		// (set) Token: 0x06001C19 RID: 7193 RVA: 0x0005031B File Offset: 0x0004E51B
		public short LeftColumn
		{
			get
			{
				return this.field_4_leftColumn;
			}
			set
			{
				this.field_4_leftColumn = value;
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06001C1A RID: 7194 RVA: 0x00050324 File Offset: 0x0004E524
		// (set) Token: 0x06001C1B RID: 7195 RVA: 0x0005032C File Offset: 0x0004E52C
		public short ActivePane
		{
			get
			{
				return this.field_5_activePane;
			}
			set
			{
				this.field_5_activePane = value;
			}
		}

		// Token: 0x04000D4E RID: 3406
		public const short sid = 65;

		// Token: 0x04000D4F RID: 3407
		private short field_1_x;

		// Token: 0x04000D50 RID: 3408
		private short field_2_y;

		// Token: 0x04000D51 RID: 3409
		private short field_3_topRow;

		// Token: 0x04000D52 RID: 3410
		private short field_4_leftColumn;

		// Token: 0x04000D53 RID: 3411
		private short field_5_activePane;

		// Token: 0x04000D54 RID: 3412
		public static short ACTIVE_PANE_LOWER_RIGHT = 0;

		// Token: 0x04000D55 RID: 3413
		public static short ACTIVE_PANE_UPPER_RIGHT = 1;

		// Token: 0x04000D56 RID: 3414
		public static short ACTIVE_PANE_LOWER_LEFT = 2;

		// Token: 0x04000D57 RID: 3415
		public static short ACTIVE_PANE_UPER_LEFT = 3;

		// Token: 0x04000D58 RID: 3416
		public static short ACTIVE_PANE_UPPER_LEFT = 3;
	}
}
