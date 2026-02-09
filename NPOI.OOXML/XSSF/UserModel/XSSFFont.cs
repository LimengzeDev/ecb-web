using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.XSSF.Model;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000064 RID: 100
	public class XSSFFont : IFont
	{
		// Token: 0x0600060D RID: 1549 RVA: 0x00017A06 File Offset: 0x00015C06
		public XSSFFont(CT_Font font)
		{
			this._ctFont = font;
			this._index = 0;
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00017A1C File Offset: 0x00015C1C
		public XSSFFont(CT_Font font, int index)
		{
			this._ctFont = font;
			this._index = (short)index;
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00017A33 File Offset: 0x00015C33
		public XSSFFont()
		{
			this._ctFont = new CT_Font();
			this.FontName = "Calibri";
			this.FontHeight = 11.0;
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00017A60 File Offset: 0x00015C60
		public CT_Font GetCTFont()
		{
			return this._ctFont;
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x00017A68 File Offset: 0x00015C68
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x00017AA0 File Offset: 0x00015CA0
		public bool IsBold
		{
			get
			{
				CT_BooleanProperty ct_BooleanProperty = (this._ctFont.SizeOfBArray() == 0) ? null : this._ctFont.GetBArray(0);
				return ct_BooleanProperty != null && ct_BooleanProperty.val;
			}
			set
			{
				if (value)
				{
					CT_BooleanProperty ct_BooleanProperty = (this._ctFont.SizeOfBArray() == 0) ? this._ctFont.AddNewB() : this._ctFont.GetBArray(0);
					ct_BooleanProperty.val = value;
					return;
				}
				this._ctFont.SetBArray(null);
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x00017AEC File Offset: 0x00015CEC
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x00017B38 File Offset: 0x00015D38
		public short Charset
		{
			get
			{
				CT_IntProperty ct_IntProperty = (this._ctFont.sizeOfCharsetArray() == 0) ? null : this._ctFont.GetCharsetArray(0);
				int num = (ct_IntProperty == null) ? FontCharset.ANSI.Value : FontCharset.ValueOf(ct_IntProperty.val).Value;
				return (short)num;
			}
			set
			{
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x00017B3C File Offset: 0x00015D3C
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x00017BC0 File Offset: 0x00015DC0
		public short Color
		{
			get
			{
				CT_Color ct_Color = (this._ctFont.sizeOfColorArray() == 0) ? null : this._ctFont.GetColorArray(0);
				if (ct_Color == null)
				{
					return NPOI.SS.UserModel.IndexedColors.Black.Index;
				}
				if (!ct_Color.indexedSpecified)
				{
					return NPOI.SS.UserModel.IndexedColors.Black.Index;
				}
				long num = (long)((ulong)ct_Color.indexed);
				if (num == (long)XSSFFont.DEFAULT_FONT_COLOR)
				{
					return NPOI.SS.UserModel.IndexedColors.Black.Index;
				}
				if (num == (long)NPOI.SS.UserModel.IndexedColors.Red.Index)
				{
					return NPOI.SS.UserModel.IndexedColors.Red.Index;
				}
				return (short)num;
			}
			set
			{
				CT_Color ct_Color = (this._ctFont.sizeOfColorArray() == 0) ? this._ctFont.AddNewColor() : this._ctFont.GetColorArray(0);
				if (value == 10)
				{
					ct_Color.indexed = (uint)NPOI.SS.UserModel.IndexedColors.Red.Index;
					ct_Color.indexedSpecified = true;
					return;
				}
				if (value == 32767)
				{
					ct_Color.indexed = (uint)XSSFFont.DEFAULT_FONT_COLOR;
					ct_Color.indexedSpecified = true;
					return;
				}
				ct_Color.indexed = (uint)value;
				ct_Color.indexedSpecified = true;
			}
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00017C3C File Offset: 0x00015E3C
		public XSSFColor GetXSSFColor()
		{
			CT_Color ct_Color = (this._ctFont.sizeOfColorArray() == 0) ? null : this._ctFont.GetColorArray(0);
			if (ct_Color != null)
			{
				XSSFColor xssfcolor = new XSSFColor(ct_Color);
				if (this._themes != null)
				{
					this._themes.InheritFromThemeAsRequired(xssfcolor);
				}
				return xssfcolor;
			}
			return null;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00017C88 File Offset: 0x00015E88
		public short GetThemeColor()
		{
			CT_Color ct_Color = (this._ctFont.sizeOfColorArray() == 0) ? null : this._ctFont.GetColorArray(0);
			long num = (long)((ulong)((ct_Color == null || !ct_Color.themeSpecified) ? 0U : ct_Color.theme));
			return (short)num;
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x00017CCC File Offset: 0x00015ECC
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x00017D18 File Offset: 0x00015F18
		public double FontHeight
		{
			get
			{
				CT_FontSize ct_FontSize = (this._ctFont.sizeOfSzArray() == 0) ? null : this._ctFont.GetSzArray(0);
				if (ct_FontSize != null)
				{
					double val = ct_FontSize.val;
					return (double)((short)(val * 20.0));
				}
				return 220.0;
			}
			set
			{
				CT_FontSize ct_FontSize = (this._ctFont.sizeOfSzArray() == 0) ? this._ctFont.AddNewSz() : this._ctFont.GetSzArray(0);
				ct_FontSize.val = value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x00017D53 File Offset: 0x00015F53
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x00017D68 File Offset: 0x00015F68
		public short FontHeightInPoints
		{
			get
			{
				return (short)(this.FontHeight / 20.0);
			}
			set
			{
				CT_FontSize ct_FontSize = (this._ctFont.sizeOfSzArray() == 0) ? this._ctFont.AddNewSz() : this._ctFont.GetSzArray(0);
				ct_FontSize.val = (double)value;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x00017DA4 File Offset: 0x00015FA4
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x00017DCC File Offset: 0x00015FCC
		public string FontName
		{
			get
			{
				CT_FontName name = this._ctFont.name;
				if (name != null)
				{
					return name.val;
				}
				return "Calibri";
			}
			set
			{
				CT_FontName ct_FontName = (this._ctFont.name == null) ? this._ctFont.AddNewName() : this._ctFont.name;
				ct_FontName.val = ((value == null) ? "Calibri" : value);
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x00017E10 File Offset: 0x00016010
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x00017E48 File Offset: 0x00016048
		public bool IsItalic
		{
			get
			{
				CT_BooleanProperty ct_BooleanProperty = (this._ctFont.sizeOfIArray() == 0) ? null : this._ctFont.GetIArray(0);
				return ct_BooleanProperty != null && ct_BooleanProperty.val;
			}
			set
			{
				if (value)
				{
					CT_BooleanProperty ct_BooleanProperty = (this._ctFont.sizeOfIArray() == 0) ? this._ctFont.AddNewI() : this._ctFont.GetIArray(0);
					ct_BooleanProperty.val = value;
					return;
				}
				this._ctFont.SetIArray(null);
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x00017E94 File Offset: 0x00016094
		// (set) Token: 0x06000622 RID: 1570 RVA: 0x00017ECC File Offset: 0x000160CC
		public bool IsStrikeout
		{
			get
			{
				CT_BooleanProperty ct_BooleanProperty = (this._ctFont.sizeOfStrikeArray() == 0) ? null : this._ctFont.GetStrikeArray(0);
				return ct_BooleanProperty != null && ct_BooleanProperty.val;
			}
			set
			{
				if (!value)
				{
					this._ctFont.SetStrikeArray(null);
					return;
				}
				CT_BooleanProperty ct_BooleanProperty = (this._ctFont.sizeOfStrikeArray() == 0) ? this._ctFont.AddNewStrike() : this._ctFont.GetStrikeArray(0);
				ct_BooleanProperty.val = value;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x00017F18 File Offset: 0x00016118
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x00017F80 File Offset: 0x00016180
		public FontSuperScript TypeOffset
		{
			get
			{
				CT_VerticalAlignFontProperty ct_VerticalAlignFontProperty = (this._ctFont.sizeOfVertAlignArray() == 0) ? null : this._ctFont.GetVertAlignArray(0);
				if (ct_VerticalAlignFontProperty == null)
				{
					return FontSuperScript.NONE;
				}
				ST_VerticalAlignRun val = ct_VerticalAlignFontProperty.val;
				switch (val)
				{
				case ST_VerticalAlignRun.baseline:
					return FontSuperScript.NONE;
				case ST_VerticalAlignRun.superscript:
					return FontSuperScript.SUPER;
				case ST_VerticalAlignRun.subscript:
					return FontSuperScript.SUB;
				default:
					throw new POIXMLException("Wrong offset value " + val);
				}
			}
			set
			{
				if (value == FontSuperScript.NONE)
				{
					this._ctFont.SetVertAlignArray(null);
					return;
				}
				CT_VerticalAlignFontProperty ct_VerticalAlignFontProperty = (this._ctFont.sizeOfVertAlignArray() == 0) ? this._ctFont.AddNewVertAlign() : this._ctFont.GetVertAlignArray(0);
				switch (value)
				{
				case FontSuperScript.NONE:
					ct_VerticalAlignFontProperty.val = ST_VerticalAlignRun.baseline;
					return;
				case FontSuperScript.SUPER:
					ct_VerticalAlignFontProperty.val = ST_VerticalAlignRun.superscript;
					return;
				case FontSuperScript.SUB:
					ct_VerticalAlignFontProperty.val = ST_VerticalAlignRun.subscript;
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x00017FF0 File Offset: 0x000161F0
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x0001803A File Offset: 0x0001623A
		public FontUnderlineType Underline
		{
			get
			{
				CT_UnderlineProperty ct_UnderlineProperty = (this._ctFont.sizeOfUArray() == 0) ? null : this._ctFont.GetUArray(0);
				if (ct_UnderlineProperty != null)
				{
					FontUnderline fontUnderline = FontUnderline.ValueOf((int)ct_UnderlineProperty.val);
					return (FontUnderlineType)fontUnderline.ByteValue;
				}
				return (FontUnderlineType)FontUnderline.NONE.ByteValue;
			}
			set
			{
				this.SetUnderline(value);
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x00018043 File Offset: 0x00016243
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x00018058 File Offset: 0x00016258
		public short Boldweight
		{
			get
			{
				if (!this.IsBold)
				{
					return 400;
				}
				return 700;
			}
			set
			{
				this.IsBold = (value == 700);
			}
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00018068 File Offset: 0x00016268
		public void SetCharSet(byte charSet)
		{
			int num = (int)charSet;
			if (num < 0)
			{
				num += 256;
			}
			this.SetCharSet(num);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0001808C File Offset: 0x0001628C
		public void SetCharSet(int charset)
		{
			FontCharset fontCharset = FontCharset.ValueOf(charset);
			if (fontCharset != null)
			{
				this.SetCharSet(fontCharset);
				return;
			}
			throw new POIXMLException("Attention: an attempt to set a type of unknow charset and charSet");
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x000180B8 File Offset: 0x000162B8
		public void SetCharSet(FontCharset charset)
		{
			CT_IntProperty ct_IntProperty;
			if (this._ctFont.sizeOfCharsetArray() == 0)
			{
				ct_IntProperty = this._ctFont.AddNewCharset();
			}
			else
			{
				ct_IntProperty = this._ctFont.GetCharsetArray(0);
			}
			ct_IntProperty.val = charset.Value;
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x000180FC File Offset: 0x000162FC
		public void SetColor(XSSFColor color)
		{
			if (color == null)
			{
				this._ctFont.SetColorArray(null);
				return;
			}
			CT_Color ct_Color = (this._ctFont.sizeOfColorArray() == 0) ? this._ctFont.AddNewColor() : this._ctFont.GetColorArray(0);
			ct_Color.SetRgb(color.RGB);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0001814C File Offset: 0x0001634C
		public void SetThemeColor(short theme)
		{
			CT_Color ct_Color = (this._ctFont.sizeOfColorArray() == 0) ? this._ctFont.AddNewColor() : this._ctFont.GetColorArray(0);
			ct_Color.theme = (uint)theme;
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00018188 File Offset: 0x00016388
		internal void SetUnderline(FontUnderlineType underline)
		{
			if (underline == FontUnderlineType.NONE && this._ctFont.sizeOfUArray() > 0)
			{
				this._ctFont.SetUArray(null);
				return;
			}
			CT_UnderlineProperty ct_UnderlineProperty = (this._ctFont.sizeOfUArray() == 0) ? this._ctFont.AddNewU() : this._ctFont.GetUArray(0);
			ST_UnderlineValues value = (ST_UnderlineValues)FontUnderline.ValueOf(underline).Value;
			ct_UnderlineProperty.val = value;
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x000181ED File Offset: 0x000163ED
		public override string ToString()
		{
			return this._ctFont.ToString();
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x000181FC File Offset: 0x000163FC
		public long RegisterTo(StylesTable styles)
		{
			this._themes = styles.GetTheme();
			short num = (short)styles.PutFont(this, true);
			this._index = num;
			return (long)num;
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00018228 File Offset: 0x00016428
		public void SetThemesTable(ThemesTable themes)
		{
			this._themes = themes;
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00018234 File Offset: 0x00016434
		public FontScheme GetScheme()
		{
			CT_FontScheme ct_FontScheme = (this._ctFont.sizeOfSchemeArray() == 0) ? null : this._ctFont.GetSchemeArray(0);
			if (ct_FontScheme != null)
			{
				return FontScheme.ValueOf((int)ct_FontScheme.val);
			}
			return FontScheme.NONE;
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00018274 File Offset: 0x00016474
		public void SetScheme(FontScheme scheme)
		{
			CT_FontScheme ct_FontScheme = (this._ctFont.sizeOfSchemeArray() == 0) ? this._ctFont.AddNewScheme() : this._ctFont.GetSchemeArray(0);
			ST_FontScheme value = (ST_FontScheme)scheme.Value;
			ct_FontScheme.val = value;
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x000182B8 File Offset: 0x000164B8
		// (set) Token: 0x06000635 RID: 1589 RVA: 0x0001830C File Offset: 0x0001650C
		public int Family
		{
			get
			{
				CT_IntProperty ct_IntProperty = (this._ctFont.sizeOfFamilyArray() == 0) ? this._ctFont.AddNewFamily() : this._ctFont.GetFamilyArray(0);
				if (ct_IntProperty != null)
				{
					return FontFamily.ValueOf(ct_IntProperty.val).Value;
				}
				return FontFamily.NOT_APPLICABLE.Value;
			}
			set
			{
				CT_IntProperty ct_IntProperty = (this._ctFont.sizeOfFamilyArray() == 0) ? this._ctFont.AddNewFamily() : this._ctFont.GetFamilyArray(0);
				ct_IntProperty.val = value;
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00018347 File Offset: 0x00016547
		public void SetFamily(FontFamily family)
		{
			this.Family = family.Value;
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x00018355 File Offset: 0x00016555
		public short Index
		{
			get
			{
				return this._index;
			}
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0001835D File Offset: 0x0001655D
		public override int GetHashCode()
		{
			return this._ctFont.ToString().GetHashCode();
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00018370 File Offset: 0x00016570
		public override bool Equals(object o)
		{
			if (!(o is XSSFFont))
			{
				return false;
			}
			XSSFFont xssffont = (XSSFFont)o;
			return this._ctFont.ToString().Equals(xssffont.GetCTFont().ToString());
		}

		// Token: 0x0400015C RID: 348
		public const string DEFAULT_FONT_NAME = "Calibri";

		// Token: 0x0400015D RID: 349
		public const short DEFAULT_FONT_SIZE = 11;

		// Token: 0x0400015E RID: 350
		public static short DEFAULT_FONT_COLOR = NPOI.SS.UserModel.IndexedColors.Black.Index;

		// Token: 0x0400015F RID: 351
		private ThemesTable _themes;

		// Token: 0x04000160 RID: 352
		private CT_Font _ctFont;

		// Token: 0x04000161 RID: 353
		private short _index;
	}
}
