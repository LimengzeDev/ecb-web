using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200003F RID: 63
	public class TickRecord : StandardRecord
	{
		// Token: 0x06000206 RID: 518 RVA: 0x00005D7B File Offset: 0x00003F7B
		public TickRecord()
		{
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00005DB8 File Offset: 0x00003FB8
		public TickRecord(RecordInputStream in1)
		{
			this.field_1_majorTickType = (byte)in1.ReadByte();
			this.field_2_minorTickType = (byte)in1.ReadByte();
			this.field_3_labelPosition = (byte)in1.ReadByte();
			this.field_4_background = (byte)in1.ReadByte();
			this.field_5_labelColorRgb = (int)((byte)in1.ReadInt());
			this.field_6_zero1 = in1.ReadInt();
			this.field_7_zero2 = in1.ReadInt();
			this.field_8_zero3 = in1.ReadInt();
			this.field_9_zero4 = in1.ReadInt();
			this.field_10_options = in1.ReadShort();
			this.field_11_tickColor = in1.ReadShort();
			this.field_12_zero5 = in1.ReadShort();
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00005E94 File Offset: 0x00004094
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[TICK]\n");
			stringBuilder.Append("    .majorTickType        = ").Append("0x").Append(HexDump.ToHex(this.MajorTickType)).Append(" (").Append(this.MajorTickType).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .minorTickType        = ").Append("0x").Append(HexDump.ToHex(this.MinorTickType)).Append(" (").Append(this.MinorTickType).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .labelPosition        = ").Append("0x").Append(HexDump.ToHex(this.LabelPosition)).Append(" (").Append(this.LabelPosition).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .background           = ").Append("0x").Append(HexDump.ToHex(this.Background)).Append(" (").Append(this.Background).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .labelColorRgb        = ").Append("0x").Append(HexDump.ToHex(this.LabelColorRgb)).Append(" (").Append(this.LabelColorRgb).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .zero1                = ").Append("0x").Append(HexDump.ToHex(this.Zero1)).Append(" (").Append(this.Zero1).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .zero2                = ").Append("0x").Append(HexDump.ToHex(this.Zero2)).Append(" (").Append(this.Zero2).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .options              = ").Append("0x").Append(HexDump.ToHex(this.Options)).Append(" (").Append(this.Options).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .autoTextColor            = ").Append(this.IsAutoTextColor).Append('\n');
			stringBuilder.Append("         .autoTextBackground       = ").Append(this.IsAutoTextBackground).Append('\n');
			stringBuilder.Append("         .rotation                 = ").Append(this.Rotation).Append('\n');
			stringBuilder.Append("         .autorotate               = ").Append(this.IsAutorotate).Append('\n');
			stringBuilder.Append("    .tickColor            = ").Append("0x").Append(HexDump.ToHex(this.TickColor)).Append(" (").Append(this.TickColor).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .zero3                = ").Append("0x").Append(HexDump.ToHex(this.Zero3)).Append(" (").Append(this.Zero3).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/TICK]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00006268 File Offset: 0x00004468
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteByte((int)this.field_1_majorTickType);
			out1.WriteByte((int)this.field_2_minorTickType);
			out1.WriteByte((int)this.field_3_labelPosition);
			out1.WriteByte((int)this.field_4_background);
			out1.WriteInt(this.field_5_labelColorRgb);
			out1.WriteInt(this.field_6_zero1);
			out1.WriteInt(this.field_7_zero2);
			out1.WriteInt(this.field_8_zero3);
			out1.WriteInt(this.field_9_zero4);
			out1.WriteShort((int)this.field_10_options);
			out1.WriteShort((int)this.field_11_tickColor);
			out1.WriteShort((int)this.field_12_zero5);
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600020A RID: 522 RVA: 0x00006305 File Offset: 0x00004505
		protected override int DataSize
		{
			get
			{
				return 30;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00006309 File Offset: 0x00004509
		public override short Sid
		{
			get
			{
				return 4126;
			}
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00006310 File Offset: 0x00004510
		public override object Clone()
		{
			return new TickRecord
			{
				field_1_majorTickType = this.field_1_majorTickType,
				field_2_minorTickType = this.field_2_minorTickType,
				field_3_labelPosition = this.field_3_labelPosition,
				field_4_background = this.field_4_background,
				field_5_labelColorRgb = this.field_5_labelColorRgb,
				field_6_zero1 = this.field_6_zero1,
				field_7_zero2 = this.field_7_zero2,
				field_8_zero3 = this.field_8_zero3,
				field_9_zero4 = this.field_9_zero4,
				field_10_options = this.field_10_options,
				field_11_tickColor = this.field_11_tickColor,
				field_12_zero5 = this.field_12_zero5
			};
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600020D RID: 525 RVA: 0x000063B4 File Offset: 0x000045B4
		// (set) Token: 0x0600020E RID: 526 RVA: 0x000063BC File Offset: 0x000045BC
		public byte MajorTickType
		{
			get
			{
				return this.field_1_majorTickType;
			}
			set
			{
				this.field_1_majorTickType = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600020F RID: 527 RVA: 0x000063C5 File Offset: 0x000045C5
		// (set) Token: 0x06000210 RID: 528 RVA: 0x000063CD File Offset: 0x000045CD
		public byte MinorTickType
		{
			get
			{
				return this.field_2_minorTickType;
			}
			set
			{
				this.field_2_minorTickType = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000211 RID: 529 RVA: 0x000063D6 File Offset: 0x000045D6
		// (set) Token: 0x06000212 RID: 530 RVA: 0x000063DE File Offset: 0x000045DE
		public byte LabelPosition
		{
			get
			{
				return this.field_3_labelPosition;
			}
			set
			{
				this.field_3_labelPosition = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000213 RID: 531 RVA: 0x000063E7 File Offset: 0x000045E7
		// (set) Token: 0x06000214 RID: 532 RVA: 0x000063EF File Offset: 0x000045EF
		public byte Background
		{
			get
			{
				return this.field_4_background;
			}
			set
			{
				this.field_4_background = value;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000215 RID: 533 RVA: 0x000063F8 File Offset: 0x000045F8
		// (set) Token: 0x06000216 RID: 534 RVA: 0x00006400 File Offset: 0x00004600
		public int LabelColorRgb
		{
			get
			{
				return this.field_5_labelColorRgb;
			}
			set
			{
				this.field_5_labelColorRgb = value;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00006409 File Offset: 0x00004609
		// (set) Token: 0x06000218 RID: 536 RVA: 0x00006411 File Offset: 0x00004611
		public int Zero1
		{
			get
			{
				return this.field_6_zero1;
			}
			set
			{
				this.field_6_zero1 = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000219 RID: 537 RVA: 0x0000641A File Offset: 0x0000461A
		// (set) Token: 0x0600021A RID: 538 RVA: 0x00006422 File Offset: 0x00004622
		public int Zero2
		{
			get
			{
				return this.field_7_zero2;
			}
			set
			{
				this.field_7_zero2 = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000642B File Offset: 0x0000462B
		// (set) Token: 0x0600021C RID: 540 RVA: 0x00006433 File Offset: 0x00004633
		public short Options
		{
			get
			{
				return this.field_10_options;
			}
			set
			{
				this.field_10_options = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000643C File Offset: 0x0000463C
		// (set) Token: 0x0600021E RID: 542 RVA: 0x00006444 File Offset: 0x00004644
		public short TickColor
		{
			get
			{
				return this.field_11_tickColor;
			}
			set
			{
				this.field_11_tickColor = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000644D File Offset: 0x0000464D
		// (set) Token: 0x06000220 RID: 544 RVA: 0x00006455 File Offset: 0x00004655
		public short Zero3
		{
			get
			{
				return this.field_12_zero5;
			}
			set
			{
				this.field_12_zero5 = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000645E File Offset: 0x0000465E
		// (set) Token: 0x06000222 RID: 546 RVA: 0x00006471 File Offset: 0x00004671
		public bool IsAutoTextColor
		{
			get
			{
				return this.autoTextColor.IsSet((int)this.field_10_options);
			}
			set
			{
				this.field_10_options = this.autoTextColor.SetShortBoolean(this.field_10_options, value);
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000648B File Offset: 0x0000468B
		// (set) Token: 0x06000224 RID: 548 RVA: 0x0000649E File Offset: 0x0000469E
		public bool IsAutoTextBackground
		{
			get
			{
				return this.autoTextBackground.IsSet((int)this.field_10_options);
			}
			set
			{
				this.field_10_options = this.autoTextBackground.SetShortBoolean(this.field_10_options, value);
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000225 RID: 549 RVA: 0x000064B8 File Offset: 0x000046B8
		// (set) Token: 0x06000226 RID: 550 RVA: 0x000064CB File Offset: 0x000046CB
		public short Rotation
		{
			get
			{
				return this.rotation.GetShortValue(this.field_10_options);
			}
			set
			{
				this.field_10_options = this.rotation.SetShortValue(this.field_10_options, value);
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000227 RID: 551 RVA: 0x000064E5 File Offset: 0x000046E5
		// (set) Token: 0x06000228 RID: 552 RVA: 0x000064F8 File Offset: 0x000046F8
		public bool IsAutorotate
		{
			get
			{
				return this.autorotate.IsSet((int)this.field_10_options);
			}
			set
			{
				this.field_10_options = this.autorotate.SetShortBoolean(this.field_10_options, value);
			}
		}

		// Token: 0x040000F1 RID: 241
		public const short sid = 4126;

		// Token: 0x040000F2 RID: 242
		private byte field_1_majorTickType;

		// Token: 0x040000F3 RID: 243
		private byte field_2_minorTickType;

		// Token: 0x040000F4 RID: 244
		private byte field_3_labelPosition;

		// Token: 0x040000F5 RID: 245
		private byte field_4_background;

		// Token: 0x040000F6 RID: 246
		private int field_5_labelColorRgb;

		// Token: 0x040000F7 RID: 247
		private int field_6_zero1;

		// Token: 0x040000F8 RID: 248
		private int field_7_zero2;

		// Token: 0x040000F9 RID: 249
		private int field_8_zero3;

		// Token: 0x040000FA RID: 250
		private int field_9_zero4;

		// Token: 0x040000FB RID: 251
		private short field_10_options;

		// Token: 0x040000FC RID: 252
		private BitField autoTextColor = BitFieldFactory.GetInstance(1);

		// Token: 0x040000FD RID: 253
		private BitField autoTextBackground = BitFieldFactory.GetInstance(2);

		// Token: 0x040000FE RID: 254
		private BitField rotation = BitFieldFactory.GetInstance(28);

		// Token: 0x040000FF RID: 255
		private BitField autorotate = BitFieldFactory.GetInstance(32);

		// Token: 0x04000100 RID: 256
		private short field_11_tickColor;

		// Token: 0x04000101 RID: 257
		private short field_12_zero5;
	}
}
