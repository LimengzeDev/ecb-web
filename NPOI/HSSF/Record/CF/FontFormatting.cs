using System;
using System.Text;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.Record.CF
{
	// Token: 0x020001C7 RID: 455
	public class FontFormatting
	{
		// Token: 0x06000F8D RID: 3981 RVA: 0x0003B412 File Offset: 0x00039612
		private FontFormatting(byte[] rawData)
		{
			this._rawData = rawData;
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x0003B424 File Offset: 0x00039624
		public FontFormatting() : this(new byte[118])
		{
			this.FontHeight = -1;
			this.IsItalic = false;
			this.IsFontWeightModified = false;
			this.IsOutlineOn = false;
			this.IsShadowOn = false;
			this.IsStruckout = false;
			this.EscapementType = FontSuperScript.None;
			this.UnderlineType = FontUnderlineType.None;
			this.FontColorIndex = -1;
			this.IsFontStyleModified = false;
			this.IsFontOutlineModified = false;
			this.IsFontShadowModified = false;
			this.IsFontCancellationModified = false;
			this.IsEscapementTypeModified = false;
			this.IsUnderlineTypeModified = false;
			this.SetShort(0, 0);
			this.SetInt(104, 1);
			this.SetInt(108, 0);
			this.SetInt(112, int.MaxValue);
			this.SetShort(116, 1);
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x0003B4D8 File Offset: 0x000396D8
		public FontFormatting(RecordInputStream in1) : this(new byte[118])
		{
			for (int i = 0; i < this._rawData.Length; i++)
			{
				this._rawData[i] = (byte)in1.ReadByte();
			}
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x0003B514 File Offset: 0x00039714
		private short GetShort(int offset)
		{
			return LittleEndian.GetShort(this._rawData, offset);
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x0003B522 File Offset: 0x00039722
		private void SetShort(int offset, int value)
		{
			LittleEndian.PutShort(this._rawData, offset, (short)value);
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x0003B532 File Offset: 0x00039732
		private int GetInt(int offset)
		{
			return LittleEndian.GetInt(this._rawData, offset);
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x0003B540 File Offset: 0x00039740
		private void SetInt(int offset, int value)
		{
			LittleEndian.PutInt(this._rawData, offset, value);
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x0003B54F File Offset: 0x0003974F
		public byte[] GetRawRecord()
		{
			return this._rawData;
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000F95 RID: 3989 RVA: 0x0003B557 File Offset: 0x00039757
		// (set) Token: 0x06000F96 RID: 3990 RVA: 0x0003B561 File Offset: 0x00039761
		public int FontHeight
		{
			get
			{
				return this.GetInt(64);
			}
			set
			{
				this.SetInt(64, value);
			}
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x0003B56C File Offset: 0x0003976C
		private void SetFontOption(bool option, BitField field)
		{
			int num = this.GetInt(68);
			num = field.SetBoolean(num, option);
			this.SetInt(68, num);
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x0003B594 File Offset: 0x00039794
		private bool GetFontOption(BitField field)
		{
			int @int = this.GetInt(68);
			return field.IsSet(@int);
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000F99 RID: 3993 RVA: 0x0003B5B1 File Offset: 0x000397B1
		// (set) Token: 0x06000F9A RID: 3994 RVA: 0x0003B5BE File Offset: 0x000397BE
		public bool IsItalic
		{
			get
			{
				return this.GetFontOption(FontFormatting.posture);
			}
			set
			{
				this.SetFontOption(value, FontFormatting.posture);
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000F9B RID: 3995 RVA: 0x0003B5CC File Offset: 0x000397CC
		// (set) Token: 0x06000F9C RID: 3996 RVA: 0x0003B5D9 File Offset: 0x000397D9
		public bool IsOutlineOn
		{
			get
			{
				return this.GetFontOption(FontFormatting.outline);
			}
			set
			{
				this.SetFontOption(value, FontFormatting.outline);
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000F9D RID: 3997 RVA: 0x0003B5E7 File Offset: 0x000397E7
		// (set) Token: 0x06000F9E RID: 3998 RVA: 0x0003B5F4 File Offset: 0x000397F4
		public bool IsShadowOn
		{
			get
			{
				return this.GetFontOption(FontFormatting.shadow);
			}
			set
			{
				this.SetFontOption(value, FontFormatting.shadow);
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x0003B602 File Offset: 0x00039802
		// (set) Token: 0x06000FA0 RID: 4000 RVA: 0x0003B60F File Offset: 0x0003980F
		public bool IsStruckout
		{
			get
			{
				return this.GetFontOption(FontFormatting.cancellation);
			}
			set
			{
				this.SetFontOption(value, FontFormatting.cancellation);
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000FA1 RID: 4001 RVA: 0x0003B61D File Offset: 0x0003981D
		// (set) Token: 0x06000FA2 RID: 4002 RVA: 0x0003B628 File Offset: 0x00039828
		public short FontWeight
		{
			get
			{
				return this.GetShort(72);
			}
			set
			{
				short num = value;
				if (num < 100)
				{
					num = 100;
				}
				if (num > 1000)
				{
					num = 1000;
				}
				this.SetShort(72, (int)num);
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000FA3 RID: 4003 RVA: 0x0003B656 File Offset: 0x00039856
		// (set) Token: 0x06000FA4 RID: 4004 RVA: 0x0003B665 File Offset: 0x00039865
		public bool IsBold
		{
			get
			{
				return this.FontWeight == 700;
			}
			set
			{
				this.FontWeight = (value ? 700 : 400);
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x0003B67C File Offset: 0x0003987C
		// (set) Token: 0x06000FA6 RID: 4006 RVA: 0x0003B686 File Offset: 0x00039886
		public FontSuperScript EscapementType
		{
			get
			{
				return (FontSuperScript)this.GetShort(74);
			}
			set
			{
				this.SetShort(74, (int)value);
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000FA7 RID: 4007 RVA: 0x0003B691 File Offset: 0x00039891
		// (set) Token: 0x06000FA8 RID: 4008 RVA: 0x0003B69C File Offset: 0x0003989C
		public FontUnderlineType UnderlineType
		{
			get
			{
				return (FontUnderlineType)this.GetShort(76);
			}
			set
			{
				this.SetShort(76, (int)value);
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000FA9 RID: 4009 RVA: 0x0003B6A7 File Offset: 0x000398A7
		// (set) Token: 0x06000FAA RID: 4010 RVA: 0x0003B6B2 File Offset: 0x000398B2
		public short FontColorIndex
		{
			get
			{
				return (short)this.GetInt(80);
			}
			set
			{
				this.SetInt(80, (int)value);
			}
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x0003B6C0 File Offset: 0x000398C0
		private bool GetOptionFlag(BitField field)
		{
			int @int = this.GetInt(88);
			int value = field.GetValue(@int);
			return value == 0;
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x0003B6E4 File Offset: 0x000398E4
		private void SetOptionFlag(bool modified, BitField field)
		{
			int value = modified ? 0 : 1;
			int num = this.GetInt(88);
			num = field.SetValue(num, value);
			this.SetInt(88, num);
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000FAD RID: 4013 RVA: 0x0003B714 File Offset: 0x00039914
		// (set) Token: 0x06000FAE RID: 4014 RVA: 0x0003B721 File Offset: 0x00039921
		public bool IsFontStyleModified
		{
			get
			{
				return this.GetOptionFlag(FontFormatting.styleModified);
			}
			set
			{
				this.SetOptionFlag(value, FontFormatting.styleModified);
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000FAF RID: 4015 RVA: 0x0003B72F File Offset: 0x0003992F
		// (set) Token: 0x06000FB0 RID: 4016 RVA: 0x0003B73C File Offset: 0x0003993C
		public bool IsFontOutlineModified
		{
			get
			{
				return this.GetOptionFlag(FontFormatting.outlineModified);
			}
			set
			{
				this.SetOptionFlag(value, FontFormatting.outlineModified);
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000FB1 RID: 4017 RVA: 0x0003B74A File Offset: 0x0003994A
		// (set) Token: 0x06000FB2 RID: 4018 RVA: 0x0003B757 File Offset: 0x00039957
		public bool IsFontShadowModified
		{
			get
			{
				return this.GetOptionFlag(FontFormatting.shadowModified);
			}
			set
			{
				this.SetOptionFlag(value, FontFormatting.shadowModified);
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x0003B765 File Offset: 0x00039965
		// (set) Token: 0x06000FB4 RID: 4020 RVA: 0x0003B772 File Offset: 0x00039972
		public bool IsFontCancellationModified
		{
			get
			{
				return this.GetOptionFlag(FontFormatting.cancellationModified);
			}
			set
			{
				this.SetOptionFlag(value, FontFormatting.cancellationModified);
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x0003B780 File Offset: 0x00039980
		// (set) Token: 0x06000FB6 RID: 4022 RVA: 0x0003B79C File Offset: 0x0003999C
		public bool IsEscapementTypeModified
		{
			get
			{
				int @int = this.GetInt(92);
				return @int == 0;
			}
			set
			{
				int value2 = value ? 0 : 1;
				this.SetInt(92, value2);
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x0003B7BC File Offset: 0x000399BC
		// (set) Token: 0x06000FB8 RID: 4024 RVA: 0x0003B7D8 File Offset: 0x000399D8
		public bool IsUnderlineTypeModified
		{
			get
			{
				int @int = this.GetInt(96);
				return @int == 0;
			}
			set
			{
				int value2 = value ? 0 : 1;
				this.SetInt(96, value2);
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000FB9 RID: 4025 RVA: 0x0003B7F8 File Offset: 0x000399F8
		// (set) Token: 0x06000FBA RID: 4026 RVA: 0x0003B814 File Offset: 0x00039A14
		public bool IsFontWeightModified
		{
			get
			{
				int @int = this.GetInt(100);
				return @int == 0;
			}
			set
			{
				int value2 = value ? 0 : 1;
				this.SetInt(100, value2);
			}
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x0003B834 File Offset: 0x00039A34
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\t[Font Formatting]\n");
			stringBuilder.Append("\t.font height = ").Append(this.FontHeight).Append(" twips\n");
			if (this.IsFontStyleModified)
			{
				stringBuilder.Append("\t.font posture = ").Append(this.IsItalic ? "Italic" : "Normal").Append("\n");
			}
			else
			{
				stringBuilder.Append("\t.font posture = ]not modified]").Append("\n");
			}
			if (this.IsFontOutlineModified)
			{
				stringBuilder.Append("\t.font outline = ").Append(this.IsOutlineOn).Append("\n");
			}
			else
			{
				stringBuilder.Append("\t.font outline Is not modified\n");
			}
			if (this.IsFontShadowModified)
			{
				stringBuilder.Append("\t.font shadow = ").Append(this.IsShadowOn).Append("\n");
			}
			else
			{
				stringBuilder.Append("\t.font shadow Is not modified\n");
			}
			if (this.IsFontCancellationModified)
			{
				stringBuilder.Append("\t.font strikeout = ").Append(this.IsStruckout).Append("\n");
			}
			else
			{
				stringBuilder.Append("\t.font strikeout Is not modified\n");
			}
			if (this.IsFontStyleModified)
			{
				stringBuilder.Append("\t.font weight = ").Append(this.FontWeight).Append((this.FontWeight == 400) ? "(Normal)" : ((this.FontWeight == 700) ? "(Bold)" : ("0x" + StringUtil.ToHexString(this.FontWeight)))).Append("\n");
			}
			else
			{
				stringBuilder.Append("\t.font weight = ]not modified]").Append("\n");
			}
			if (this.IsEscapementTypeModified)
			{
				stringBuilder.Append("\t.escapement type = ").Append(this.EscapementType).Append("\n");
			}
			else
			{
				stringBuilder.Append("\t.escapement type Is not modified\n");
			}
			if (this.IsUnderlineTypeModified)
			{
				stringBuilder.Append("\t.underline type = ").Append(this.UnderlineType).Append("\n");
			}
			else
			{
				stringBuilder.Append("\t.underline type Is not modified\n");
			}
			stringBuilder.Append("\t.color index = ").Append("0x" + StringUtil.ToHexString(this.FontColorIndex).ToUpper()).Append("\n");
			stringBuilder.Append("\t[/Font Formatting]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x0003BAAC File Offset: 0x00039CAC
		public object Clone()
		{
			byte[] rawData = (byte[])this._rawData.Clone();
			return new FontFormatting(rawData);
		}

		// Token: 0x04000903 RID: 2307
		private const int OFFSET_FONT_NAME = 0;

		// Token: 0x04000904 RID: 2308
		private const int OFFSET_FONT_HEIGHT = 64;

		// Token: 0x04000905 RID: 2309
		private const int OFFSET_FONT_OPTIONS = 68;

		// Token: 0x04000906 RID: 2310
		private const int OFFSET_FONT_WEIGHT = 72;

		// Token: 0x04000907 RID: 2311
		private const int OFFSET_ESCAPEMENT_TYPE = 74;

		// Token: 0x04000908 RID: 2312
		private const int OFFSET_UNDERLINE_TYPE = 76;

		// Token: 0x04000909 RID: 2313
		private const int OFFSET_FONT_COLOR_INDEX = 80;

		// Token: 0x0400090A RID: 2314
		private const int OFFSET_OPTION_FLAGS = 88;

		// Token: 0x0400090B RID: 2315
		private const int OFFSET_ESCAPEMENT_TYPE_MODIFIED = 92;

		// Token: 0x0400090C RID: 2316
		private const int OFFSET_UNDERLINE_TYPE_MODIFIED = 96;

		// Token: 0x0400090D RID: 2317
		private const int OFFSET_FONT_WEIGHT_MODIFIED = 100;

		// Token: 0x0400090E RID: 2318
		private const int OFFSET_NOT_USED1 = 104;

		// Token: 0x0400090F RID: 2319
		private const int OFFSET_NOT_USED2 = 108;

		// Token: 0x04000910 RID: 2320
		private const int OFFSET_NOT_USED3 = 112;

		// Token: 0x04000911 RID: 2321
		private const int OFFSET_FONT_FORMATING_END = 116;

		// Token: 0x04000912 RID: 2322
		private const int RAW_DATA_SIZE = 118;

		// Token: 0x04000913 RID: 2323
		public const int FONT_CELL_HEIGHT_PRESERVED = -1;

		// Token: 0x04000914 RID: 2324
		private const short FONT_WEIGHT_NORMAL = 400;

		// Token: 0x04000915 RID: 2325
		private const short FONT_WEIGHT_BOLD = 700;

		// Token: 0x04000916 RID: 2326
		private byte[] _rawData;

		// Token: 0x04000917 RID: 2327
		private static BitField posture = BitFieldFactory.GetInstance(2);

		// Token: 0x04000918 RID: 2328
		private static BitField outline = BitFieldFactory.GetInstance(8);

		// Token: 0x04000919 RID: 2329
		private static BitField shadow = BitFieldFactory.GetInstance(16);

		// Token: 0x0400091A RID: 2330
		private static BitField cancellation = BitFieldFactory.GetInstance(128);

		// Token: 0x0400091B RID: 2331
		private static BitField styleModified = BitFieldFactory.GetInstance(2);

		// Token: 0x0400091C RID: 2332
		private static BitField outlineModified = BitFieldFactory.GetInstance(8);

		// Token: 0x0400091D RID: 2333
		private static BitField shadowModified = BitFieldFactory.GetInstance(16);

		// Token: 0x0400091E RID: 2334
		private static BitField cancellationModified = BitFieldFactory.GetInstance(128);
	}
}
