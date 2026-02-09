using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200030A RID: 778
	public class FontRecord : Record
	{
		// Token: 0x06001C8A RID: 7306 RVA: 0x00051727 File Offset: 0x0004F927
		public FontRecord()
		{
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x00051730 File Offset: 0x0004F930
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
			this.field_10_font_name_len = (byte)in1.ReadByte();
			if (this.field_10_font_name_len > 0)
			{
				if (in1.ReadByte() == 0)
				{
					this.field_11_font_name = in1.ReadCompressedUnicode(LittleEndian.UByteToInt(this.field_10_font_name_len));
					return;
				}
				this.field_11_font_name = in1.ReadUnicodeLEString((int)this.field_10_font_name_len);
			}
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x000517FC File Offset: 0x0004F9FC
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
			this.field_10_font_name_len = source.field_10_font_name_len;
			this.field_11_font_name = source.field_11_font_name;
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06001C8E RID: 7310 RVA: 0x000518A6 File Offset: 0x0004FAA6
		// (set) Token: 0x06001C8D RID: 7309 RVA: 0x0005188D File Offset: 0x0004FA8D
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

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06001C90 RID: 7312 RVA: 0x000518D1 File Offset: 0x0004FAD1
		// (set) Token: 0x06001C8F RID: 7311 RVA: 0x000518B8 File Offset: 0x0004FAB8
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

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06001C92 RID: 7314 RVA: 0x000518FC File Offset: 0x0004FAFC
		// (set) Token: 0x06001C91 RID: 7313 RVA: 0x000518E3 File Offset: 0x0004FAE3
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

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06001C94 RID: 7316 RVA: 0x00051927 File Offset: 0x0004FB27
		// (set) Token: 0x06001C93 RID: 7315 RVA: 0x0005190E File Offset: 0x0004FB0E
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

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06001C96 RID: 7318 RVA: 0x00051942 File Offset: 0x0004FB42
		// (set) Token: 0x06001C95 RID: 7317 RVA: 0x00051939 File Offset: 0x0004FB39
		public byte Underline
		{
			get
			{
				return this.field_6_underline;
			}
			set
			{
				this.field_6_underline = value;
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06001C98 RID: 7320 RVA: 0x00051953 File Offset: 0x0004FB53
		// (set) Token: 0x06001C97 RID: 7319 RVA: 0x0005194A File Offset: 0x0004FB4A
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

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06001C9A RID: 7322 RVA: 0x00051964 File Offset: 0x0004FB64
		// (set) Token: 0x06001C99 RID: 7321 RVA: 0x0005195B File Offset: 0x0004FB5B
		public byte CharSet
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

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06001C9C RID: 7324 RVA: 0x00051975 File Offset: 0x0004FB75
		// (set) Token: 0x06001C9B RID: 7323 RVA: 0x0005196C File Offset: 0x0004FB6C
		public byte FontNameLength
		{
			get
			{
				return this.field_10_font_name_len;
			}
			set
			{
				this.field_10_font_name_len = value;
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06001C9E RID: 7326 RVA: 0x00051986 File Offset: 0x0004FB86
		// (set) Token: 0x06001C9D RID: 7325 RVA: 0x0005197D File Offset: 0x0004FB7D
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

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06001C9F RID: 7327 RVA: 0x0005198E File Offset: 0x0004FB8E
		// (set) Token: 0x06001CA0 RID: 7328 RVA: 0x00051996 File Offset: 0x0004FB96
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

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06001CA1 RID: 7329 RVA: 0x0005199F File Offset: 0x0004FB9F
		// (set) Token: 0x06001CA2 RID: 7330 RVA: 0x000519A7 File Offset: 0x0004FBA7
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

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06001CA3 RID: 7331 RVA: 0x000519B0 File Offset: 0x0004FBB0
		// (set) Token: 0x06001CA4 RID: 7332 RVA: 0x000519B8 File Offset: 0x0004FBB8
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

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06001CA5 RID: 7333 RVA: 0x000519C1 File Offset: 0x0004FBC1
		// (set) Token: 0x06001CA6 RID: 7334 RVA: 0x000519C9 File Offset: 0x0004FBC9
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

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06001CA7 RID: 7335 RVA: 0x000519D2 File Offset: 0x0004FBD2
		// (set) Token: 0x06001CA8 RID: 7336 RVA: 0x000519DA File Offset: 0x0004FBDA
		public short SuperSubScript
		{
			get
			{
				return this.field_5_base_sub_script;
			}
			set
			{
				this.field_5_base_sub_script = value;
			}
		}

		// Token: 0x06001CA9 RID: 7337 RVA: 0x000519E4 File Offset: 0x0004FBE4
		public bool SameProperties(FontRecord other)
		{
			return this.field_1_font_height == other.field_1_font_height && this.field_2_attributes == other.field_2_attributes && this.field_3_color_palette_index == other.field_3_color_palette_index && this.field_4_bold_weight == other.field_4_bold_weight && this.field_5_base_sub_script == other.field_5_base_sub_script && this.field_6_underline == other.field_6_underline && this.field_7_family == other.field_7_family && this.field_8_charset == other.field_8_charset && this.field_9_zero == other.field_9_zero && this.field_10_font_name_len == other.field_10_font_name_len && this.field_11_font_name.Equals(other.field_11_font_name);
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x00051A98 File Offset: 0x0004FC98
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
			stringBuilder.Append("    .basesubscript  = ").Append(StringUtil.ToHexString(this.SuperSubScript)).Append("\n");
			stringBuilder.Append("    .underline       = ").Append(StringUtil.ToHexString((short)this.Underline)).Append("\n");
			stringBuilder.Append("    .family          = ").Append(StringUtil.ToHexString((short)this.Family)).Append("\n");
			stringBuilder.Append("    .charSet         = ").Append(StringUtil.ToHexString((short)this.CharSet)).Append("\n");
			stringBuilder.Append("    .nameLength      = ").Append(StringUtil.ToHexString((short)this.FontNameLength)).Append("\n");
			stringBuilder.Append("    .fontname        = ").Append(this.FontName).Append("\n");
			stringBuilder.Append("[/FONT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x00051CC4 File Offset: 0x0004FEC4
		public override int Serialize(int offset, byte[] data)
		{
			int num = (int)(this.FontNameLength * 2);
			LittleEndian.PutShort(data, offset, 49);
			LittleEndian.PutShort(data, 2 + offset, (short)(15 + num + 1));
			LittleEndian.PutShort(data, 4 + offset, this.FontHeight);
			LittleEndian.PutShort(data, 6 + offset, this.Attributes);
			LittleEndian.PutShort(data, 8 + offset, this.ColorPaletteIndex);
			LittleEndian.PutShort(data, 10 + offset, this.BoldWeight);
			LittleEndian.PutShort(data, 12 + offset, this.SuperSubScript);
			data[14 + offset] = this.Underline;
			data[15 + offset] = this.Family;
			data[16 + offset] = this.CharSet;
			data[17 + offset] = this.field_9_zero;
			data[18 + offset] = this.FontNameLength;
			data[19 + offset] = 1;
			if (this.FontName != null)
			{
				StringUtil.PutUnicodeLE(this.FontName, data, 20 + offset);
			}
			return this.RecordSize;
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06001CAC RID: 7340 RVA: 0x00051DA1 File Offset: 0x0004FFA1
		public override int RecordSize
		{
			get
			{
				return (int)(this.FontNameLength * 2 + 20);
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06001CAD RID: 7341 RVA: 0x00051DAE File Offset: 0x0004FFAE
		public override short Sid
		{
			get
			{
				return 49;
			}
		}

		// Token: 0x06001CAE RID: 7342 RVA: 0x00051DB4 File Offset: 0x0004FFB4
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
			num2 = num * num2 + (int)this.field_9_zero;
			return num * num2 + (int)this.field_10_font_name_len;
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x00051E50 File Offset: 0x00050050
		public override bool Equals(object obj)
		{
			return this == obj;
		}

		// Token: 0x04000D7D RID: 3453
		public const short sid = 49;

		// Token: 0x04000D7E RID: 3454
		public static short SS_NONE = 0;

		// Token: 0x04000D7F RID: 3455
		public static short SS_SUPER = 1;

		// Token: 0x04000D80 RID: 3456
		public static short SS_SUB = 2;

		// Token: 0x04000D81 RID: 3457
		public static byte U_NONE = 0;

		// Token: 0x04000D82 RID: 3458
		public static byte U_SINGLE = 1;

		// Token: 0x04000D83 RID: 3459
		public static byte U_DOUBLE = 2;

		// Token: 0x04000D84 RID: 3460
		public static byte U_SINGLE_ACCOUNTING = 33;

		// Token: 0x04000D85 RID: 3461
		public static byte U_DOUBLE_ACCOUNTING = 34;

		// Token: 0x04000D86 RID: 3462
		private short field_1_font_height;

		// Token: 0x04000D87 RID: 3463
		private short field_2_attributes;

		// Token: 0x04000D88 RID: 3464
		private static BitField italic = BitFieldFactory.GetInstance(2);

		// Token: 0x04000D89 RID: 3465
		private static BitField strikeout = BitFieldFactory.GetInstance(8);

		// Token: 0x04000D8A RID: 3466
		private static BitField macoutline = BitFieldFactory.GetInstance(16);

		// Token: 0x04000D8B RID: 3467
		private static BitField macshadow = BitFieldFactory.GetInstance(32);

		// Token: 0x04000D8C RID: 3468
		private short field_3_color_palette_index;

		// Token: 0x04000D8D RID: 3469
		private short field_4_bold_weight;

		// Token: 0x04000D8E RID: 3470
		private short field_5_base_sub_script;

		// Token: 0x04000D8F RID: 3471
		private byte field_6_underline;

		// Token: 0x04000D90 RID: 3472
		private byte field_7_family;

		// Token: 0x04000D91 RID: 3473
		private byte field_8_charset;

		// Token: 0x04000D92 RID: 3474
		private byte field_9_zero;

		// Token: 0x04000D93 RID: 3475
		private byte field_10_font_name_len;

		// Token: 0x04000D94 RID: 3476
		private string field_11_font_name;
	}
}
