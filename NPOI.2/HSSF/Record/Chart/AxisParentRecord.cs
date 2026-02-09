using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000227 RID: 551
	public class AxisParentRecord : StandardRecord
	{
		// Token: 0x060013D6 RID: 5078 RVA: 0x000341A0 File Offset: 0x000323A0
		public AxisParentRecord()
		{
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x000341A8 File Offset: 0x000323A8
		public AxisParentRecord(RecordInputStream in1)
		{
			this.field_1_axisType = in1.ReadShort();
			this.field_2_x = in1.ReadInt();
			this.field_3_y = in1.ReadInt();
			this.field_4_width = in1.ReadInt();
			this.field_5_height = in1.ReadInt();
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x000341F8 File Offset: 0x000323F8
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

		// Token: 0x060013D9 RID: 5081 RVA: 0x000343BE File Offset: 0x000325BE
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_axisType);
			out1.WriteInt(this.field_2_x);
			out1.WriteInt(this.field_3_y);
			out1.WriteInt(this.field_4_width);
			out1.WriteInt(this.field_5_height);
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x060013DA RID: 5082 RVA: 0x000343FC File Offset: 0x000325FC
		protected override int DataSize
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x060013DB RID: 5083 RVA: 0x00034400 File Offset: 0x00032600
		public override short Sid
		{
			get
			{
				return 4161;
			}
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x00034408 File Offset: 0x00032608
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

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x060013DD RID: 5085 RVA: 0x00034458 File Offset: 0x00032658
		// (set) Token: 0x060013DE RID: 5086 RVA: 0x00034460 File Offset: 0x00032660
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

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x060013DF RID: 5087 RVA: 0x00034469 File Offset: 0x00032669
		// (set) Token: 0x060013E0 RID: 5088 RVA: 0x00034471 File Offset: 0x00032671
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

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x060013E1 RID: 5089 RVA: 0x0003447A File Offset: 0x0003267A
		// (set) Token: 0x060013E2 RID: 5090 RVA: 0x00034482 File Offset: 0x00032682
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

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x060013E3 RID: 5091 RVA: 0x0003448B File Offset: 0x0003268B
		// (set) Token: 0x060013E4 RID: 5092 RVA: 0x00034493 File Offset: 0x00032693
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

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x060013E5 RID: 5093 RVA: 0x0003449C File Offset: 0x0003269C
		// (set) Token: 0x060013E6 RID: 5094 RVA: 0x000344A4 File Offset: 0x000326A4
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

		// Token: 0x040008F8 RID: 2296
		public const short sid = 4161;

		// Token: 0x040008F9 RID: 2297
		private short field_1_axisType;

		// Token: 0x040008FA RID: 2298
		public static short AXIS_TYPE_MAIN = 0;

		// Token: 0x040008FB RID: 2299
		public static short AXIS_TYPE_SECONDARY = 1;

		// Token: 0x040008FC RID: 2300
		private int field_2_x;

		// Token: 0x040008FD RID: 2301
		private int field_3_y;

		// Token: 0x040008FE RID: 2302
		private int field_4_width;

		// Token: 0x040008FF RID: 2303
		private int field_5_height;
	}
}
