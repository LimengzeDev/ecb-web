using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200009E RID: 158
	public class ChartFormatRecord : StandardRecord
	{
		// Token: 0x060004D3 RID: 1235 RVA: 0x0000C37E File Offset: 0x0000A57E
		public ChartFormatRecord()
		{
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0000C394 File Offset: 0x0000A594
		public ChartFormatRecord(RecordInputStream in1)
		{
			this.field1_x_position = in1.ReadInt();
			this.field2_y_position = in1.ReadInt();
			this.field3_width = in1.ReadInt();
			this.field4_height = in1.ReadInt();
			this.field5_grbit = in1.ReadShort();
			this.field6_icrt = in1.ReadShort();
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0000C3FC File Offset: 0x0000A5FC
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

		// Token: 0x060004D6 RID: 1238 RVA: 0x0000C4D8 File Offset: 0x0000A6D8
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteInt(this.XPosition);
			out1.WriteInt(this.YPosition);
			out1.WriteInt(this.Width);
			out1.WriteInt(this.Height);
			out1.WriteShort((int)this.field5_grbit);
			out1.WriteShort((int)this.field6_icrt);
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0000C52D File Offset: 0x0000A72D
		protected override int DataSize
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0000C531 File Offset: 0x0000A731
		public override short Sid
		{
			get
			{
				return 4116;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x0000C538 File Offset: 0x0000A738
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x0000C540 File Offset: 0x0000A740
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

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x0000C549 File Offset: 0x0000A749
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x0000C551 File Offset: 0x0000A751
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

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x0000C55A File Offset: 0x0000A75A
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x0000C562 File Offset: 0x0000A762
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

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x0000C56B File Offset: 0x0000A76B
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x0000C573 File Offset: 0x0000A773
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

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x0000C57C File Offset: 0x0000A77C
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x0000C584 File Offset: 0x0000A784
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

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0000C58D File Offset: 0x0000A78D
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x0000C5A0 File Offset: 0x0000A7A0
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

		// Token: 0x04000238 RID: 568
		public const short sid = 4116;

		// Token: 0x04000239 RID: 569
		private int field1_x_position;

		// Token: 0x0400023A RID: 570
		private int field2_y_position;

		// Token: 0x0400023B RID: 571
		private int field3_width;

		// Token: 0x0400023C RID: 572
		private int field4_height;

		// Token: 0x0400023D RID: 573
		private short field5_grbit;

		// Token: 0x0400023E RID: 574
		private BitField varyDisplayPattern = BitFieldFactory.GetInstance(1);

		// Token: 0x0400023F RID: 575
		private short field6_icrt;
	}
}
