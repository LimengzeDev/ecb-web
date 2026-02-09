using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001D5 RID: 469
	public class ChartRecord : StandardRecord
	{
		// Token: 0x0600105F RID: 4191 RVA: 0x0003D919 File Offset: 0x0003BB19
		public ChartRecord()
		{
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x0003D921 File Offset: 0x0003BB21
		public ChartRecord(RecordInputStream in1)
		{
			this.field_1_x = in1.ReadInt();
			this.field_2_y = in1.ReadInt();
			this.field_3_width = in1.ReadInt();
			this.field_4_height = in1.ReadInt();
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x0003D95C File Offset: 0x0003BB5C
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

		// Token: 0x06001062 RID: 4194 RVA: 0x0003DAD1 File Offset: 0x0003BCD1
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(this.field_1_x);
			out1.WriteInt(this.field_2_y);
			out1.WriteInt(this.field_3_width);
			out1.WriteInt(this.field_4_height);
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x0003DB03 File Offset: 0x0003BD03
		protected override int DataSize
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001064 RID: 4196 RVA: 0x0003DB07 File Offset: 0x0003BD07
		public override short Sid
		{
			get
			{
				return 4098;
			}
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x0003DB10 File Offset: 0x0003BD10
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

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001066 RID: 4198 RVA: 0x0003DB54 File Offset: 0x0003BD54
		// (set) Token: 0x06001067 RID: 4199 RVA: 0x0003DB5C File Offset: 0x0003BD5C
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

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001068 RID: 4200 RVA: 0x0003DB65 File Offset: 0x0003BD65
		// (set) Token: 0x06001069 RID: 4201 RVA: 0x0003DB6D File Offset: 0x0003BD6D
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

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x0003DB76 File Offset: 0x0003BD76
		// (set) Token: 0x0600106B RID: 4203 RVA: 0x0003DB7E File Offset: 0x0003BD7E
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

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x0600106C RID: 4204 RVA: 0x0003DB87 File Offset: 0x0003BD87
		// (set) Token: 0x0600106D RID: 4205 RVA: 0x0003DB8F File Offset: 0x0003BD8F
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

		// Token: 0x04000982 RID: 2434
		public const short sid = 4098;

		// Token: 0x04000983 RID: 2435
		private int field_1_x;

		// Token: 0x04000984 RID: 2436
		private int field_2_y;

		// Token: 0x04000985 RID: 2437
		private int field_3_width;

		// Token: 0x04000986 RID: 2438
		private int field_4_height;
	}
}
