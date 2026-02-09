using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200014C RID: 332
	public class ChartRecord : StandardRecord
	{
		// Token: 0x06000BC3 RID: 3011 RVA: 0x0001C704 File Offset: 0x0001A904
		public ChartRecord()
		{
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0001C70C File Offset: 0x0001A90C
		public ChartRecord(RecordInputStream in1)
		{
			this.field_1_x = in1.ReadInt();
			this.field_2_y = in1.ReadInt();
			this.field_3_width = in1.ReadInt();
			this.field_4_height = in1.ReadInt();
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0001C744 File Offset: 0x0001A944
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CHART]\n");
			stringBuilder.Append("    .x                    = ").Append("0x").Append(HexDump.ToHex(this.X)).Append(" (").Append(this.X).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .y                    = ").Append("0x").Append(HexDump.ToHex(this.Y)).Append(" (").Append(this.Y).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .width                = ").Append("0x").Append(HexDump.ToHex(this.Width)).Append(" (").Append(this.Width).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .height               = ").Append("0x").Append(HexDump.ToHex(this.Height)).Append(" (").Append(this.Height).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/CHART]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0001C8B9 File Offset: 0x0001AAB9
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteInt(this.field_1_x);
			out1.WriteInt(this.field_2_y);
			out1.WriteInt(this.field_3_width);
			out1.WriteInt(this.field_4_height);
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x0001C8EB File Offset: 0x0001AAEB
		protected override int DataSize
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x0001C8EF File Offset: 0x0001AAEF
		public override short Sid
		{
			get
			{
				return 4098;
			}
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0001C8F8 File Offset: 0x0001AAF8
		public override object Clone()
		{
			return new ChartRecord
			{
				field_1_x = this.field_1_x,
				field_2_y = this.field_2_y,
				field_3_width = this.field_3_width,
				field_4_height = this.field_4_height
			};
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x0001C93C File Offset: 0x0001AB3C
		// (set) Token: 0x06000BCB RID: 3019 RVA: 0x0001C944 File Offset: 0x0001AB44
		public int X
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

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000BCC RID: 3020 RVA: 0x0001C94D File Offset: 0x0001AB4D
		// (set) Token: 0x06000BCD RID: 3021 RVA: 0x0001C955 File Offset: 0x0001AB55
		public int Y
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

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000BCE RID: 3022 RVA: 0x0001C95E File Offset: 0x0001AB5E
		// (set) Token: 0x06000BCF RID: 3023 RVA: 0x0001C966 File Offset: 0x0001AB66
		public int Width
		{
			get
			{
				return this.field_3_width;
			}
			set
			{
				this.field_3_width = value;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000BD0 RID: 3024 RVA: 0x0001C96F File Offset: 0x0001AB6F
		// (set) Token: 0x06000BD1 RID: 3025 RVA: 0x0001C977 File Offset: 0x0001AB77
		public int Height
		{
			get
			{
				return this.field_4_height;
			}
			set
			{
				this.field_4_height = value;
			}
		}

		// Token: 0x0400046F RID: 1135
		public const short sid = 4098;

		// Token: 0x04000470 RID: 1136
		private int field_1_x;

		// Token: 0x04000471 RID: 1137
		private int field_2_y;

		// Token: 0x04000472 RID: 1138
		private int field_3_width;

		// Token: 0x04000473 RID: 1139
		private int field_4_height;
	}
}
