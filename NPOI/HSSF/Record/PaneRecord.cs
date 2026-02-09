using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000289 RID: 649
	public class PaneRecord : StandardRecord
	{
		// Token: 0x0600186A RID: 6250 RVA: 0x00056619 File Offset: 0x00054819
		public PaneRecord()
		{
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x00056624 File Offset: 0x00054824
		public PaneRecord(RecordInputStream in1)
		{
			this.field_1_x = in1.ReadShort();
			this.field_2_y = in1.ReadShort();
			this.field_3_topRow = in1.ReadShort();
			this.field_4_leftColumn = in1.ReadShort();
			this.field_5_activePane = in1.ReadShort();
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x00056674 File Offset: 0x00054874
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

		// Token: 0x0600186D RID: 6253 RVA: 0x0005683A File Offset: 0x00054A3A
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_x);
			out1.WriteShort((int)this.field_2_y);
			out1.WriteShort((int)this.field_3_topRow);
			out1.WriteShort((int)this.field_4_leftColumn);
			out1.WriteShort((int)this.field_5_activePane);
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x0600186E RID: 6254 RVA: 0x00056878 File Offset: 0x00054A78
		protected override int DataSize
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x0600186F RID: 6255 RVA: 0x0005687C File Offset: 0x00054A7C
		public override short Sid
		{
			get
			{
				return 65;
			}
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x00056880 File Offset: 0x00054A80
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

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06001871 RID: 6257 RVA: 0x000568D0 File Offset: 0x00054AD0
		// (set) Token: 0x06001872 RID: 6258 RVA: 0x000568D8 File Offset: 0x00054AD8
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

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06001873 RID: 6259 RVA: 0x000568E1 File Offset: 0x00054AE1
		// (set) Token: 0x06001874 RID: 6260 RVA: 0x000568E9 File Offset: 0x00054AE9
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

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06001875 RID: 6261 RVA: 0x000568F2 File Offset: 0x00054AF2
		// (set) Token: 0x06001876 RID: 6262 RVA: 0x000568FA File Offset: 0x00054AFA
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

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06001877 RID: 6263 RVA: 0x00056903 File Offset: 0x00054B03
		// (set) Token: 0x06001878 RID: 6264 RVA: 0x0005690B File Offset: 0x00054B0B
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

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06001879 RID: 6265 RVA: 0x00056914 File Offset: 0x00054B14
		// (set) Token: 0x0600187A RID: 6266 RVA: 0x0005691C File Offset: 0x00054B1C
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

		// Token: 0x04000E34 RID: 3636
		public const short sid = 65;

		// Token: 0x04000E35 RID: 3637
		public const short ACTIVE_PANE_LOWER_RIGHT = 0;

		// Token: 0x04000E36 RID: 3638
		public const short ACTIVE_PANE_UPPER_RIGHT = 1;

		// Token: 0x04000E37 RID: 3639
		public const short ACTIVE_PANE_LOWER_LEFT = 2;

		// Token: 0x04000E38 RID: 3640
		public const short ACTIVE_PANE_UPPER_LEFT = 3;

		// Token: 0x04000E39 RID: 3641
		private short field_1_x;

		// Token: 0x04000E3A RID: 3642
		private short field_2_y;

		// Token: 0x04000E3B RID: 3643
		private short field_3_topRow;

		// Token: 0x04000E3C RID: 3644
		private short field_4_leftColumn;

		// Token: 0x04000E3D RID: 3645
		private short field_5_activePane;
	}
}
