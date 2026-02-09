using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001EF RID: 495
	public class TickRecord : StandardRecord
	{
		// Token: 0x060011D7 RID: 4567 RVA: 0x00041848 File Offset: 0x0003FA48
		public TickRecord()
		{
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x00041884 File Offset: 0x0003FA84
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

		// Token: 0x060011D9 RID: 4569 RVA: 0x00041960 File Offset: 0x0003FB60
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

		// Token: 0x060011DA RID: 4570 RVA: 0x00041D34 File Offset: 0x0003FF34
		public override void Serialize(ILittleEndianOutput out1)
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

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x060011DB RID: 4571 RVA: 0x00041DD1 File Offset: 0x0003FFD1
		protected override int DataSize
		{
			get
			{
				return 30;
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x060011DC RID: 4572 RVA: 0x00041DD5 File Offset: 0x0003FFD5
		public override short Sid
		{
			get
			{
				return 4126;
			}
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x00041DDC File Offset: 0x0003FFDC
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

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x060011DE RID: 4574 RVA: 0x00041E80 File Offset: 0x00040080
		// (set) Token: 0x060011DF RID: 4575 RVA: 0x00041E88 File Offset: 0x00040088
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

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x060011E0 RID: 4576 RVA: 0x00041E91 File Offset: 0x00040091
		// (set) Token: 0x060011E1 RID: 4577 RVA: 0x00041E99 File Offset: 0x00040099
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

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x060011E2 RID: 4578 RVA: 0x00041EA2 File Offset: 0x000400A2
		// (set) Token: 0x060011E3 RID: 4579 RVA: 0x00041EAA File Offset: 0x000400AA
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

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x060011E4 RID: 4580 RVA: 0x00041EB3 File Offset: 0x000400B3
		// (set) Token: 0x060011E5 RID: 4581 RVA: 0x00041EBB File Offset: 0x000400BB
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

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x060011E6 RID: 4582 RVA: 0x00041EC4 File Offset: 0x000400C4
		// (set) Token: 0x060011E7 RID: 4583 RVA: 0x00041ECC File Offset: 0x000400CC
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

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x060011E8 RID: 4584 RVA: 0x00041ED5 File Offset: 0x000400D5
		// (set) Token: 0x060011E9 RID: 4585 RVA: 0x00041EDD File Offset: 0x000400DD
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

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x060011EA RID: 4586 RVA: 0x00041EE6 File Offset: 0x000400E6
		// (set) Token: 0x060011EB RID: 4587 RVA: 0x00041EEE File Offset: 0x000400EE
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

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x060011EC RID: 4588 RVA: 0x00041EF7 File Offset: 0x000400F7
		// (set) Token: 0x060011ED RID: 4589 RVA: 0x00041EFF File Offset: 0x000400FF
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

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x060011EE RID: 4590 RVA: 0x00041F08 File Offset: 0x00040108
		// (set) Token: 0x060011EF RID: 4591 RVA: 0x00041F10 File Offset: 0x00040110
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

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x060011F0 RID: 4592 RVA: 0x00041F19 File Offset: 0x00040119
		// (set) Token: 0x060011F1 RID: 4593 RVA: 0x00041F21 File Offset: 0x00040121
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

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x060011F2 RID: 4594 RVA: 0x00041F2A File Offset: 0x0004012A
		// (set) Token: 0x060011F3 RID: 4595 RVA: 0x00041F3D File Offset: 0x0004013D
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

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x060011F4 RID: 4596 RVA: 0x00041F57 File Offset: 0x00040157
		// (set) Token: 0x060011F5 RID: 4597 RVA: 0x00041F6A File Offset: 0x0004016A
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

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x060011F6 RID: 4598 RVA: 0x00041F84 File Offset: 0x00040184
		// (set) Token: 0x060011F7 RID: 4599 RVA: 0x00041F97 File Offset: 0x00040197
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

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x060011F8 RID: 4600 RVA: 0x00041FB1 File Offset: 0x000401B1
		// (set) Token: 0x060011F9 RID: 4601 RVA: 0x00041FC4 File Offset: 0x000401C4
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

		// Token: 0x04000A5E RID: 2654
		public const short sid = 4126;

		// Token: 0x04000A5F RID: 2655
		private byte field_1_majorTickType;

		// Token: 0x04000A60 RID: 2656
		private byte field_2_minorTickType;

		// Token: 0x04000A61 RID: 2657
		private byte field_3_labelPosition;

		// Token: 0x04000A62 RID: 2658
		private byte field_4_background;

		// Token: 0x04000A63 RID: 2659
		private int field_5_labelColorRgb;

		// Token: 0x04000A64 RID: 2660
		private int field_6_zero1;

		// Token: 0x04000A65 RID: 2661
		private int field_7_zero2;

		// Token: 0x04000A66 RID: 2662
		private int field_8_zero3;

		// Token: 0x04000A67 RID: 2663
		private int field_9_zero4;

		// Token: 0x04000A68 RID: 2664
		private short field_10_options;

		// Token: 0x04000A69 RID: 2665
		private BitField autoTextColor = BitFieldFactory.GetInstance(1);

		// Token: 0x04000A6A RID: 2666
		private BitField autoTextBackground = BitFieldFactory.GetInstance(2);

		// Token: 0x04000A6B RID: 2667
		private BitField rotation = BitFieldFactory.GetInstance(28);

		// Token: 0x04000A6C RID: 2668
		private BitField autorotate = BitFieldFactory.GetInstance(32);

		// Token: 0x04000A6D RID: 2669
		private short field_11_tickColor;

		// Token: 0x04000A6E RID: 2670
		private short field_12_zero5;
	}
}
