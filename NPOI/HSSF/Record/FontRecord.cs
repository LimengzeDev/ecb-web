using System;
using System.Text;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000263 RID: 611
	public class FontRecord : StandardRecord
	{
		// Token: 0x0600168E RID: 5774 RVA: 0x00050F52 File Offset: 0x0004F152
		public FontRecord()
		{
		}

		// Token: 0x0600168F RID: 5775 RVA: 0x00050F5C File Offset: 0x0004F15C
		public FontRecord(RecordInputStream in1)
		{
			this.field_1_font_height = in1.ReadShort();
			this.field_2_attributes = in1.ReadShort();
			this.field_3_color_palette_index = in1.ReadShort();
			this.field_4_bold_weight = in1.ReadShort();
			this.field_5_base_sub_script = in1.ReadShort();
			this.field_6_underline = (byte)in1.ReadByte();
			this.field_7_family = (byte)in1.ReadByte();
			this.field_8_charset = (byte)in1.ReadByte();
			this.field_9_zero = (byte)in1.ReadByte();
			int num = (int)((byte)in1.ReadByte());
			int num2 = in1.ReadUByte();
			if (num <= 0)
			{
				this.field_11_font_name = "";
				return;
			}
			if (num2 == 0)
			{
				this.field_11_font_name = in1.ReadCompressedUnicode(num);
				return;
			}
			this.field_11_font_name = in1.ReadUnicodeLEString(num);
		}

		// Token: 0x06001690 RID: 5776 RVA: 0x0005101C File Offset: 0x0004F21C
		public void CloneStyleFrom(FontRecord source)
		{
			this.field_1_font_height = source.field_1_font_height;
			this.field_2_attributes = source.field_2_attributes;
			this.field_3_color_palette_index = source.field_3_color_palette_index;
			this.field_4_bold_weight = source.field_4_bold_weight;
			this.field_5_base_sub_script = source.field_5_base_sub_script;
			this.field_6_underline = source.field_6_underline;
			this.field_7_family = source.field_7_family;
			this.field_8_charset = source.field_8_charset;
			this.field_9_zero = source.field_9_zero;
			this.field_11_font_name = source.field_11_font_name;
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06001692 RID: 5778 RVA: 0x000510BA File Offset: 0x0004F2BA
		// (set) Token: 0x06001691 RID: 5777 RVA: 0x000510A1 File Offset: 0x0004F2A1
		public bool IsItalic
		{
			get
			{
				return FontRecord.italic.IsSet((int)this.field_2_attributes);
			}
			set
			{
				this.field_2_attributes = FontRecord.italic.SetShortBoolean(this.field_2_attributes, value);
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06001694 RID: 5780 RVA: 0x000510E5 File Offset: 0x0004F2E5
		// (set) Token: 0x06001693 RID: 5779 RVA: 0x000510CC File Offset: 0x0004F2CC
		public bool IsStrikeout
		{
			get
			{
				return FontRecord.strikeout.IsSet((int)this.field_2_attributes);
			}
			set
			{
				this.field_2_attributes = FontRecord.strikeout.SetShortBoolean(this.field_2_attributes, value);
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06001696 RID: 5782 RVA: 0x00051110 File Offset: 0x0004F310
		// (set) Token: 0x06001695 RID: 5781 RVA: 0x000510F7 File Offset: 0x0004F2F7
		public bool IsMacoutlined
		{
			get
			{
				return FontRecord.macoutline.IsSet((int)this.field_2_attributes);
			}
			set
			{
				this.field_2_attributes = FontRecord.macoutline.SetShortBoolean(this.field_2_attributes, value);
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06001698 RID: 5784 RVA: 0x0005113B File Offset: 0x0004F33B
		// (set) Token: 0x06001697 RID: 5783 RVA: 0x00051122 File Offset: 0x0004F322
		public bool IsMacshadowed
		{
			get
			{
				return FontRecord.macshadow.IsSet((int)this.field_2_attributes);
			}
			set
			{
				this.field_2_attributes = FontRecord.macshadow.SetShortBoolean(this.field_2_attributes, value);
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06001699 RID: 5785 RVA: 0x0005114D File Offset: 0x0004F34D
		// (set) Token: 0x0600169A RID: 5786 RVA: 0x00051155 File Offset: 0x0004F355
		public FontUnderlineType Underline
		{
			get
			{
				return (FontUnderlineType)this.field_6_underline;
			}
			set
			{
				this.field_6_underline = (byte)value;
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x0600169C RID: 5788 RVA: 0x00051167 File Offset: 0x0004F367
		// (set) Token: 0x0600169B RID: 5787 RVA: 0x0005115E File Offset: 0x0004F35E
		public byte Family
		{
			get
			{
				return this.field_7_family;
			}
			set
			{
				this.field_7_family = value;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x0600169E RID: 5790 RVA: 0x00051178 File Offset: 0x0004F378
		// (set) Token: 0x0600169D RID: 5789 RVA: 0x0005116F File Offset: 0x0004F36F
		public byte Charset
		{
			get
			{
				return this.field_8_charset;
			}
			set
			{
				this.field_8_charset = value;
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x060016A0 RID: 5792 RVA: 0x00051189 File Offset: 0x0004F389
		// (set) Token: 0x0600169F RID: 5791 RVA: 0x00051180 File Offset: 0x0004F380
		public string FontName
		{
			get
			{
				return this.field_11_font_name;
			}
			set
			{
				this.field_11_font_name = value;
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x060016A1 RID: 5793 RVA: 0x00051191 File Offset: 0x0004F391
		// (set) Token: 0x060016A2 RID: 5794 RVA: 0x00051199 File Offset: 0x0004F399
		public short FontHeight
		{
			get
			{
				return this.field_1_font_height;
			}
			set
			{
				this.field_1_font_height = value;
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x060016A3 RID: 5795 RVA: 0x000511A2 File Offset: 0x0004F3A2
		// (set) Token: 0x060016A4 RID: 5796 RVA: 0x000511AA File Offset: 0x0004F3AA
		public short Attributes
		{
			get
			{
				return this.field_2_attributes;
			}
			set
			{
				this.field_2_attributes = value;
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x060016A5 RID: 5797 RVA: 0x000511B3 File Offset: 0x0004F3B3
		// (set) Token: 0x060016A6 RID: 5798 RVA: 0x000511BB File Offset: 0x0004F3BB
		public short ColorPaletteIndex
		{
			get
			{
				return this.field_3_color_palette_index;
			}
			set
			{
				this.field_3_color_palette_index = value;
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x060016A7 RID: 5799 RVA: 0x000511C4 File Offset: 0x0004F3C4
		// (set) Token: 0x060016A8 RID: 5800 RVA: 0x000511CC File Offset: 0x0004F3CC
		public short BoldWeight
		{
			get
			{
				return this.field_4_bold_weight;
			}
			set
			{
				this.field_4_bold_weight = value;
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x060016A9 RID: 5801 RVA: 0x000511D5 File Offset: 0x0004F3D5
		// (set) Token: 0x060016AA RID: 5802 RVA: 0x000511DD File Offset: 0x0004F3DD
		public FontSuperScript SuperSubScript
		{
			get
			{
				return (FontSuperScript)this.field_5_base_sub_script;
			}
			set
			{
				this.field_5_base_sub_script = (short)value;
			}
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x000511E8 File Offset: 0x0004F3E8
		public bool SameProperties(FontRecord other)
		{
			return this.field_1_font_height == other.field_1_font_height && this.field_2_attributes == other.field_2_attributes && this.field_3_color_palette_index == other.field_3_color_palette_index && this.field_4_bold_weight == other.field_4_bold_weight && this.field_5_base_sub_script == other.field_5_base_sub_script && this.field_6_underline == other.field_6_underline && this.field_7_family == other.field_7_family && this.field_8_charset == other.field_8_charset && this.field_9_zero == other.field_9_zero && this.field_11_font_name.Equals(other.field_11_font_name);
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x0005128C File Offset: 0x0004F48C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FONT]\n");
			stringBuilder.Append("    .fontheight      = ").Append(StringUtil.ToHexString(this.FontHeight)).Append("\n");
			stringBuilder.Append("    .attributes      = ").Append(StringUtil.ToHexString(this.Attributes)).Append("\n");
			stringBuilder.Append("         .italic     = ").Append(this.IsItalic).Append("\n");
			stringBuilder.Append("         .strikout   = ").Append(this.IsStrikeout).Append("\n");
			stringBuilder.Append("         .macoutlined= ").Append(this.IsMacoutlined).Append("\n");
			stringBuilder.Append("         .macshadowed= ").Append(this.IsMacshadowed).Append("\n");
			stringBuilder.Append("    .colorpalette    = ").Append(StringUtil.ToHexString(this.ColorPaletteIndex)).Append("\n");
			stringBuilder.Append("    .boldweight      = ").Append(StringUtil.ToHexString(this.BoldWeight)).Append("\n");
			stringBuilder.Append("    .basesubscript  = ").Append(StringUtil.ToHexString((short)this.SuperSubScript)).Append("\n");
			stringBuilder.Append("    .underline       = ").Append(StringUtil.ToHexString((short)this.Underline)).Append("\n");
			stringBuilder.Append("    .family          = ").Append(StringUtil.ToHexString((short)this.Family)).Append("\n");
			stringBuilder.Append("    .charset         = ").Append(StringUtil.ToHexString((short)this.Charset)).Append("\n");
			stringBuilder.Append("    .fontname        = ").Append(this.FontName).Append("\n");
			stringBuilder.Append("[/FONT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x00051494 File Offset: 0x0004F694
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.FontHeight);
			out1.WriteShort((int)this.Attributes);
			out1.WriteShort((int)this.ColorPaletteIndex);
			out1.WriteShort((int)this.BoldWeight);
			out1.WriteShort((int)this.SuperSubScript);
			out1.WriteByte((int)this.Underline);
			out1.WriteByte((int)this.Family);
			out1.WriteByte((int)this.Charset);
			out1.WriteByte((int)this.field_9_zero);
			int length = this.field_11_font_name.Length;
			out1.WriteByte(length);
			bool flag = StringUtil.HasMultibyte(this.field_11_font_name);
			out1.WriteByte(flag ? 1 : 0);
			if (length > 0)
			{
				if (flag)
				{
					StringUtil.PutUnicodeLE(this.field_11_font_name, out1);
					return;
				}
				StringUtil.PutCompressedUnicode(this.field_11_font_name, out1);
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x060016AE RID: 5806 RVA: 0x0005155C File Offset: 0x0004F75C
		protected override int DataSize
		{
			get
			{
				int num = 16;
				int length = this.field_11_font_name.Length;
				if (length < 1)
				{
					return num;
				}
				bool flag = StringUtil.HasMultibyte(this.field_11_font_name);
				return num + length * (flag ? 2 : 1);
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x060016AF RID: 5807 RVA: 0x00051595 File Offset: 0x0004F795
		public override short Sid
		{
			get
			{
				return 49;
			}
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x0005159C File Offset: 0x0004F79C
		public override int GetHashCode()
		{
			int num = 31;
			int num2 = 1;
			num2 = num * num2 + ((this.field_11_font_name == null) ? 0 : this.field_11_font_name.GetHashCode());
			num2 = num * num2 + (int)this.field_1_font_height;
			num2 = num * num2 + (int)this.field_2_attributes;
			num2 = num * num2 + (int)this.field_3_color_palette_index;
			num2 = num * num2 + (int)this.field_4_bold_weight;
			num2 = num * num2 + (int)this.field_5_base_sub_script;
			num2 = num * num2 + (int)this.field_6_underline;
			num2 = num * num2 + (int)this.field_7_family;
			num2 = num * num2 + (int)this.field_8_charset;
			return num * num2 + (int)this.field_9_zero;
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x0005162D File Offset: 0x0004F82D
		public override bool Equals(object obj)
		{
			return this == obj;
		}

		// Token: 0x04000D61 RID: 3425
		public const short sid = 49;

		// Token: 0x04000D62 RID: 3426
		private short field_1_font_height;

		// Token: 0x04000D63 RID: 3427
		private short field_2_attributes;

		// Token: 0x04000D64 RID: 3428
		private static BitField italic = BitFieldFactory.GetInstance(2);

		// Token: 0x04000D65 RID: 3429
		private static BitField strikeout = BitFieldFactory.GetInstance(8);

		// Token: 0x04000D66 RID: 3430
		private static BitField macoutline = BitFieldFactory.GetInstance(16);

		// Token: 0x04000D67 RID: 3431
		private static BitField macshadow = BitFieldFactory.GetInstance(32);

		// Token: 0x04000D68 RID: 3432
		private short field_3_color_palette_index;

		// Token: 0x04000D69 RID: 3433
		private short field_4_bold_weight;

		// Token: 0x04000D6A RID: 3434
		private short field_5_base_sub_script;

		// Token: 0x04000D6B RID: 3435
		private byte field_6_underline;

		// Token: 0x04000D6C RID: 3436
		private byte field_7_family;

		// Token: 0x04000D6D RID: 3437
		private byte field_8_charset;

		// Token: 0x04000D6E RID: 3438
		private byte field_9_zero;

		// Token: 0x04000D6F RID: 3439
		private string field_11_font_name;
	}
}
