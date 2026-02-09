using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001CB RID: 459
	public class AxisParentRecord : StandardRecord
	{
		// Token: 0x06000FF1 RID: 4081 RVA: 0x0003C3AC File Offset: 0x0003A5AC
		public AxisParentRecord()
		{
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x0003C3B4 File Offset: 0x0003A5B4
		public AxisParentRecord(RecordInputStream in1)
		{
			this.field_1_axisType = in1.ReadShort();
			this.field_2_x = in1.ReadInt();
			this.field_3_y = in1.ReadInt();
			this.field_4_width = in1.ReadInt();
			this.field_5_height = in1.ReadInt();
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x0003C404 File Offset: 0x0003A604
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[AXISPARENT]\n");
			stringBuilder.Append("    .axisType             = ").Append("0x").Append(HexDump.ToHex(this.AxisType)).Append(" (").Append(this.AxisType).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .x                    = ").Append("0x").Append(HexDump.ToHex(this.X)).Append(" (").Append(this.X).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .y                    = ").Append("0x").Append(HexDump.ToHex(this.Y)).Append(" (").Append(this.Y).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .width                = ").Append("0x").Append(HexDump.ToHex(this.Width)).Append(" (").Append(this.Width).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .height               = ").Append("0x").Append(HexDump.ToHex(this.Height)).Append(" (").Append(this.Height).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/AXISPARENT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x0003C5CA File Offset: 0x0003A7CA
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_axisType);
			out1.WriteInt(this.field_2_x);
			out1.WriteInt(this.field_3_y);
			out1.WriteInt(this.field_4_width);
			out1.WriteInt(this.field_5_height);
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x0003C608 File Offset: 0x0003A808
		protected override int DataSize
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000FF6 RID: 4086 RVA: 0x0003C60C File Offset: 0x0003A80C
		public override short Sid
		{
			get
			{
				return 4161;
			}
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x0003C614 File Offset: 0x0003A814
		public override object Clone()
		{
			return new AxisParentRecord
			{
				field_1_axisType = this.field_1_axisType,
				field_2_x = this.field_2_x,
				field_3_y = this.field_3_y,
				field_4_width = this.field_4_width,
				field_5_height = this.field_5_height
			};
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x0003C664 File Offset: 0x0003A864
		// (set) Token: 0x06000FF9 RID: 4089 RVA: 0x0003C66C File Offset: 0x0003A86C
		public short AxisType
		{
			get
			{
				return this.field_1_axisType;
			}
			set
			{
				this.field_1_axisType = value;
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x0003C675 File Offset: 0x0003A875
		// (set) Token: 0x06000FFB RID: 4091 RVA: 0x0003C67D File Offset: 0x0003A87D
		public int X
		{
			get
			{
				return this.field_2_x;
			}
			set
			{
				this.field_2_x = value;
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000FFC RID: 4092 RVA: 0x0003C686 File Offset: 0x0003A886
		// (set) Token: 0x06000FFD RID: 4093 RVA: 0x0003C68E File Offset: 0x0003A88E
		public int Y
		{
			get
			{
				return this.field_3_y;
			}
			set
			{
				this.field_3_y = value;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x0003C697 File Offset: 0x0003A897
		// (set) Token: 0x06000FFF RID: 4095 RVA: 0x0003C69F File Offset: 0x0003A89F
		public int Width
		{
			get
			{
				return this.field_4_width;
			}
			set
			{
				this.field_4_width = value;
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06001000 RID: 4096 RVA: 0x0003C6A8 File Offset: 0x0003A8A8
		// (set) Token: 0x06001001 RID: 4097 RVA: 0x0003C6B0 File Offset: 0x0003A8B0
		public int Height
		{
			get
			{
				return this.field_5_height;
			}
			set
			{
				this.field_5_height = value;
			}
		}

		// Token: 0x04000945 RID: 2373
		public const short sid = 4161;

		// Token: 0x04000946 RID: 2374
		public const short AXIS_TYPE_MAIN = 0;

		// Token: 0x04000947 RID: 2375
		public const short AXIS_TYPE_SECONDARY = 1;

		// Token: 0x04000948 RID: 2376
		private short field_1_axisType;

		// Token: 0x04000949 RID: 2377
		private int field_2_x;

		// Token: 0x0400094A RID: 2378
		private int field_3_y;

		// Token: 0x0400094B RID: 2379
		private int field_4_width;

		// Token: 0x0400094C RID: 2380
		private int field_5_height;
	}
}
