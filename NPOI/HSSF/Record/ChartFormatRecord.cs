using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001D2 RID: 466
	public class ChartFormatRecord : StandardRecord
	{
		// Token: 0x06001041 RID: 4161 RVA: 0x0003D339 File Offset: 0x0003B539
		public ChartFormatRecord()
		{
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x0003D350 File Offset: 0x0003B550
		public ChartFormatRecord(RecordInputStream in1)
		{
			this.field1_x_position = in1.ReadInt();
			this.field2_y_position = in1.ReadInt();
			this.field3_width = in1.ReadInt();
			this.field4_height = in1.ReadInt();
			this.field5_grbit = in1.ReadShort();
			this.field6_icrt = in1.ReadShort();
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x0003D3B8 File Offset: 0x0003B5B8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CHARTFORMAT]\n");
			stringBuilder.Append("    .xPosition       = ").Append(this.XPosition).Append("\n");
			stringBuilder.Append("    .yPosition       = ").Append(this.YPosition).Append("\n");
			stringBuilder.Append("    .width           = ").Append(this.Width).Append("\n");
			stringBuilder.Append("    .height          = ").Append(this.Height).Append("\n");
			stringBuilder.Append("    .grBit           = ").Append(StringUtil.ToHexString(this.field5_grbit)).Append("\n");
			stringBuilder.Append("[/CHARTFORMAT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x0003D494 File Offset: 0x0003B694
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(this.XPosition);
			out1.WriteInt(this.YPosition);
			out1.WriteInt(this.Width);
			out1.WriteInt(this.Height);
			out1.WriteShort((int)this.field5_grbit);
			out1.WriteShort((int)this.field6_icrt);
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x0003D4EC File Offset: 0x0003B6EC
		public override object Clone()
		{
			return new ChartFormatRecord
			{
				Height = this.Height,
				Icrt = this.Icrt,
				VaryDisplayPattern = this.VaryDisplayPattern,
				Width = this.Width,
				XPosition = this.XPosition,
				YPosition = this.YPosition
			};
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001046 RID: 4166 RVA: 0x0003D548 File Offset: 0x0003B748
		protected override int DataSize
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x0003D54C File Offset: 0x0003B74C
		public override short Sid
		{
			get
			{
				return 4116;
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001048 RID: 4168 RVA: 0x0003D553 File Offset: 0x0003B753
		// (set) Token: 0x06001049 RID: 4169 RVA: 0x0003D55B File Offset: 0x0003B75B
		public int XPosition
		{
			get
			{
				return this.field1_x_position;
			}
			set
			{
				this.field1_x_position = value;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x0003D564 File Offset: 0x0003B764
		// (set) Token: 0x0600104B RID: 4171 RVA: 0x0003D56C File Offset: 0x0003B76C
		public int YPosition
		{
			get
			{
				return this.field2_y_position;
			}
			set
			{
				this.field2_y_position = value;
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x0003D575 File Offset: 0x0003B775
		// (set) Token: 0x0600104D RID: 4173 RVA: 0x0003D57D File Offset: 0x0003B77D
		public int Width
		{
			get
			{
				return this.field3_width;
			}
			set
			{
				this.field3_width = value;
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x0003D586 File Offset: 0x0003B786
		// (set) Token: 0x0600104F RID: 4175 RVA: 0x0003D58E File Offset: 0x0003B78E
		public int Height
		{
			get
			{
				return this.field4_height;
			}
			set
			{
				this.field4_height = value;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06001050 RID: 4176 RVA: 0x0003D597 File Offset: 0x0003B797
		// (set) Token: 0x06001051 RID: 4177 RVA: 0x0003D59F File Offset: 0x0003B79F
		public short Icrt
		{
			get
			{
				return this.field6_icrt;
			}
			set
			{
				this.field6_icrt = value;
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06001052 RID: 4178 RVA: 0x0003D5A8 File Offset: 0x0003B7A8
		// (set) Token: 0x06001053 RID: 4179 RVA: 0x0003D5BB File Offset: 0x0003B7BB
		public bool VaryDisplayPattern
		{
			get
			{
				return this.varyDisplayPattern.IsSet((int)this.field5_grbit);
			}
			set
			{
				this.field5_grbit = this.varyDisplayPattern.SetShortBoolean(this.field5_grbit, value);
			}
		}

		// Token: 0x04000971 RID: 2417
		public const short sid = 4116;

		// Token: 0x04000972 RID: 2418
		private int field1_x_position;

		// Token: 0x04000973 RID: 2419
		private int field2_y_position;

		// Token: 0x04000974 RID: 2420
		private int field3_width;

		// Token: 0x04000975 RID: 2421
		private int field4_height;

		// Token: 0x04000976 RID: 2422
		private short field5_grbit;

		// Token: 0x04000977 RID: 2423
		private BitField varyDisplayPattern = BitFieldFactory.GetInstance(1);

		// Token: 0x04000978 RID: 2424
		private short field6_icrt;
	}
}
