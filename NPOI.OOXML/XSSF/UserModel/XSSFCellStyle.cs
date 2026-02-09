using System;
using System.Xml;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.XSSF.Model;
using NPOI.XSSF.UserModel.Extensions;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000046 RID: 70
	public class XSSFCellStyle : ICellStyle
	{
		// Token: 0x060002ED RID: 749 RVA: 0x0000E0A0 File Offset: 0x0000C2A0
		public XSSFCellStyle(int cellXfId, int cellStyleXfId, StylesTable stylesSource, ThemesTable theme)
		{
			this._cellXfId = cellXfId;
			this._stylesSource = stylesSource;
			this._cellXf = stylesSource.GetCellXfAt(this._cellXfId);
			this._cellStyleXf = ((cellStyleXfId == -1) ? null : stylesSource.GetCellStyleXfAt(cellStyleXfId));
			this._theme = theme;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000E0EF File Offset: 0x0000C2EF
		public CT_Xf GetCoreXf()
		{
			return this._cellXf;
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000E0F7 File Offset: 0x0000C2F7
		public CT_Xf GetStyleXf()
		{
			return this._cellStyleXf;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000E0FF File Offset: 0x0000C2FF
		public XSSFCellStyle(StylesTable stylesSource)
		{
			this._stylesSource = stylesSource;
			this._cellXf = new CT_Xf();
			this._cellStyleXf = null;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000E120 File Offset: 0x0000C320
		public void VerifyBelongsToStylesSource(StylesTable src)
		{
			if (this._stylesSource != src)
			{
				throw new ArgumentException("This Style does not belong to the supplied Workbook Stlyes Source. Are you trying to assign a style from one workbook to the cell of a differnt workbook?");
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000E138 File Offset: 0x0000C338
		public void CloneStyleFrom(ICellStyle source)
		{
			if (source is XSSFCellStyle)
			{
				XSSFCellStyle xssfcellStyle = (XSSFCellStyle)source;
				if (xssfcellStyle._stylesSource == this._stylesSource)
				{
					this._cellXf = xssfcellStyle.GetCoreXf().Copy();
					this._cellStyleXf = xssfcellStyle.GetStyleXf().Copy();
				}
				else
				{
					try
					{
						if (this._cellXf.IsSetAlignment())
						{
							this._cellXf.UnsetAlignment();
						}
						if (this._cellXf.IsSetExtLst())
						{
							this._cellXf.UnsetExtLst();
						}
						this._cellXf = xssfcellStyle.GetCoreXf().Copy();
						CT_Fill fill = CT_Fill.Parse(xssfcellStyle.GetCTFill().ToString());
						this.AddFill(fill);
						this._stylesSource.ReplaceCellXfAt(this._cellXfId, this._cellXf);
					}
					catch (XmlException ex)
					{
						throw new POIXMLException(ex);
					}
					string dataFormatString = xssfcellStyle.GetDataFormatString();
					this.DataFormat = new XSSFDataFormat(this._stylesSource).GetFormat(dataFormatString);
					try
					{
						CT_Font font = xssfcellStyle.GetFont().GetCTFont().Clone();
						XSSFFont xssffont = new XSSFFont(font);
						xssffont.RegisterTo(this._stylesSource);
						this.SetFont(xssffont);
					}
					catch (XmlException ex2)
					{
						throw new POIXMLException(ex2);
					}
				}
				this._font = null;
				this._cellAlignment = null;
				return;
			}
			throw new ArgumentException("Can only clone from one XSSFCellStyle to another, not between HSSFCellStyle and XSSFCellStyle");
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000E298 File Offset: 0x0000C498
		private void AddFill(CT_Fill fill)
		{
			int fillId = this._stylesSource.PutFill(new XSSFCellFill(fill));
			this._cellXf.fillId = (uint)fillId;
			this._cellXf.applyFill = true;
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x0000E2CF File Offset: 0x0000C4CF
		// (set) Token: 0x060002F5 RID: 757 RVA: 0x0000E2D7 File Offset: 0x0000C4D7
		public HorizontalAlignment Alignment
		{
			get
			{
				return this.GetAlignmentEnum();
			}
			set
			{
				this.GetCellAlignment().Horizontal = value;
			}
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000E2E8 File Offset: 0x0000C4E8
		internal HorizontalAlignment GetAlignmentEnum()
		{
			CT_CellAlignment alignment = this._cellXf.alignment;
			if (alignment != null && alignment.IsSetHorizontal())
			{
				return (HorizontalAlignment)alignment.horizontal;
			}
			return HorizontalAlignment.GENERAL;
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000E314 File Offset: 0x0000C514
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x0000E364 File Offset: 0x0000C564
		public BorderStyle BorderBottom
		{
			get
			{
				if (!this._cellXf.applyBorder)
				{
					return BorderStyle.NONE;
				}
				int borderId = (int)this._cellXf.borderId;
				CT_Border ctborder = this._stylesSource.GetBorderAt(borderId).GetCTBorder();
				if (!ctborder.IsSetBottom())
				{
					return BorderStyle.NONE;
				}
				return (BorderStyle)((short)ctborder.bottom.style);
			}
			set
			{
				CT_Border ctborder = this.GetCTBorder();
				CT_BorderPr ct_BorderPr = ctborder.IsSetBottom() ? ctborder.bottom : ctborder.AddNewBottom();
				if (value == BorderStyle.NONE)
				{
					ctborder.UnsetBottom();
				}
				else
				{
					ct_BorderPr.style = (ST_BorderStyle)value;
				}
				int borderId = this._stylesSource.PutBorder(new XSSFCellBorder(ctborder, this._theme));
				this._cellXf.borderId = (uint)borderId;
				this._cellXf.applyBorder = true;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000E3D4 File Offset: 0x0000C5D4
		// (set) Token: 0x060002FA RID: 762 RVA: 0x0000E424 File Offset: 0x0000C624
		public BorderStyle BorderLeft
		{
			get
			{
				if (!this._cellXf.applyBorder)
				{
					return BorderStyle.NONE;
				}
				int borderId = (int)this._cellXf.borderId;
				CT_Border ctborder = this._stylesSource.GetBorderAt(borderId).GetCTBorder();
				if (!ctborder.IsSetLeft())
				{
					return BorderStyle.NONE;
				}
				return (BorderStyle)((short)ctborder.left.style);
			}
			set
			{
				CT_Border ctborder = this.GetCTBorder();
				CT_BorderPr ct_BorderPr = ctborder.IsSetLeft() ? ctborder.left : ctborder.AddNewLeft();
				if (value == BorderStyle.NONE)
				{
					ctborder.unsetLeft();
				}
				else
				{
					ct_BorderPr.style = (ST_BorderStyle)value;
				}
				int borderId = this._stylesSource.PutBorder(new XSSFCellBorder(ctborder, this._theme));
				this._cellXf.borderId = (uint)borderId;
				this._cellXf.applyBorder = true;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0000E494 File Offset: 0x0000C694
		// (set) Token: 0x060002FC RID: 764 RVA: 0x0000E4E4 File Offset: 0x0000C6E4
		public BorderStyle BorderRight
		{
			get
			{
				if (!this._cellXf.applyBorder)
				{
					return BorderStyle.NONE;
				}
				int borderId = (int)this._cellXf.borderId;
				CT_Border ctborder = this._stylesSource.GetBorderAt(borderId).GetCTBorder();
				if (!ctborder.IsSetRight())
				{
					return BorderStyle.NONE;
				}
				return (BorderStyle)((short)ctborder.right.style);
			}
			set
			{
				CT_Border ctborder = this.GetCTBorder();
				CT_BorderPr ct_BorderPr = ctborder.IsSetRight() ? ctborder.right : ctborder.AddNewRight();
				if (value == BorderStyle.NONE)
				{
					ctborder.unsetRight();
				}
				else
				{
					ct_BorderPr.style = (ST_BorderStyle)value;
				}
				int borderId = this._stylesSource.PutBorder(new XSSFCellBorder(ctborder, this._theme));
				this._cellXf.borderId = (uint)borderId;
				this._cellXf.applyBorder = true;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0000E554 File Offset: 0x0000C754
		// (set) Token: 0x060002FE RID: 766 RVA: 0x0000E5A4 File Offset: 0x0000C7A4
		public BorderStyle BorderTop
		{
			get
			{
				if (!this._cellXf.applyBorder)
				{
					return BorderStyle.NONE;
				}
				int borderId = (int)this._cellXf.borderId;
				CT_Border ctborder = this._stylesSource.GetBorderAt(borderId).GetCTBorder();
				if (!ctborder.IsSetTop())
				{
					return BorderStyle.NONE;
				}
				return (BorderStyle)((short)ctborder.top.style);
			}
			set
			{
				CT_Border ctborder = this.GetCTBorder();
				CT_BorderPr ct_BorderPr = ctborder.IsSetTop() ? ctborder.top : ctborder.AddNewTop();
				if (value == BorderStyle.NONE)
				{
					ctborder.unsetTop();
				}
				else
				{
					ct_BorderPr.style = (ST_BorderStyle)value;
				}
				int borderId = this._stylesSource.PutBorder(new XSSFCellBorder(ctborder, this._theme));
				this._cellXf.borderId = (uint)borderId;
				this._cellXf.applyBorder = true;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0000E614 File Offset: 0x0000C814
		// (set) Token: 0x06000300 RID: 768 RVA: 0x0000E63C File Offset: 0x0000C83C
		public short BottomBorderColor
		{
			get
			{
				XSSFColor bottomBorderXSSFColor = this.BottomBorderXSSFColor;
				if (bottomBorderXSSFColor != null)
				{
					return bottomBorderXSSFColor.Indexed;
				}
				return NPOI.SS.UserModel.IndexedColors.Black.Index;
			}
			set
			{
				this.SetBottomBorderColor(new XSSFColor
				{
					Indexed = value
				});
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0000E660 File Offset: 0x0000C860
		public XSSFColor BottomBorderXSSFColor
		{
			get
			{
				if (!this._cellXf.applyBorder)
				{
					return null;
				}
				int borderId = (int)this._cellXf.borderId;
				XSSFCellBorder borderAt = this._stylesSource.GetBorderAt(borderId);
				return borderAt.GetBorderColor(BorderSide.BOTTOM);
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000302 RID: 770 RVA: 0x0000E69C File Offset: 0x0000C89C
		// (set) Token: 0x06000303 RID: 771 RVA: 0x0000E6AA File Offset: 0x0000C8AA
		public short DataFormat
		{
			get
			{
				return (short)this._cellXf.numFmtId;
			}
			set
			{
				this.SetDataFormat((int)value & 65535);
			}
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000E6B9 File Offset: 0x0000C8B9
		public void SetDataFormat(int fmt)
		{
			this._cellXf.applyNumberFormat = true;
			this._cellXf.numFmtId = (uint)fmt;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000E6D4 File Offset: 0x0000C8D4
		public string GetDataFormatString()
		{
			int dataFormat = (int)this.DataFormat;
			return new XSSFDataFormat(this._stylesSource).GetFormat((short)dataFormat);
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0000E6FC File Offset: 0x0000C8FC
		// (set) Token: 0x06000307 RID: 775 RVA: 0x0000E72C File Offset: 0x0000C92C
		public short FillBackgroundColor
		{
			get
			{
				XSSFColor xssfcolor = (XSSFColor)this.FillBackgroundColorColor;
				if (xssfcolor != null)
				{
					return xssfcolor.Indexed;
				}
				return NPOI.SS.UserModel.IndexedColors.Automatic.Index;
			}
			set
			{
				this.SetFillBackgroundColor(new XSSFColor
				{
					Indexed = value
				});
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000E74D File Offset: 0x0000C94D
		// (set) Token: 0x06000309 RID: 777 RVA: 0x0000E755 File Offset: 0x0000C955
		public IColor FillBackgroundColorColor
		{
			get
			{
				return this.FillBackgroundXSSFColor;
			}
			set
			{
				this.FillBackgroundXSSFColor = (XSSFColor)value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600030A RID: 778 RVA: 0x0000E764 File Offset: 0x0000C964
		// (set) Token: 0x0600030B RID: 779 RVA: 0x0000E7C8 File Offset: 0x0000C9C8
		public XSSFColor FillBackgroundXSSFColor
		{
			get
			{
				if (this._cellXf.IsSetApplyFill() && !this._cellXf.applyFill)
				{
					return null;
				}
				int fillId = (int)this._cellXf.fillId;
				XSSFCellFill fillAt = this._stylesSource.GetFillAt(fillId);
				XSSFColor fillBackgroundColor = fillAt.GetFillBackgroundColor();
				if (fillBackgroundColor != null && this._theme != null)
				{
					this._theme.InheritFromThemeAsRequired(fillBackgroundColor);
				}
				return fillBackgroundColor;
			}
			set
			{
				CT_Fill ctfill = this.GetCTFill();
				CT_PatternFill ct_PatternFill = ctfill.patternFill;
				if (value == null)
				{
					if (ct_PatternFill != null)
					{
						ct_PatternFill.UnsetBgColor();
					}
				}
				else
				{
					if (ct_PatternFill == null)
					{
						ct_PatternFill = ctfill.AddNewPatternFill();
					}
					ct_PatternFill.bgColor = value.GetCTColor();
				}
				this.AddFill(ctfill);
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600030C RID: 780 RVA: 0x0000E810 File Offset: 0x0000CA10
		// (set) Token: 0x0600030D RID: 781 RVA: 0x0000E840 File Offset: 0x0000CA40
		public short FillForegroundColor
		{
			get
			{
				XSSFColor xssfcolor = (XSSFColor)this.FillForegroundColorColor;
				if (xssfcolor != null)
				{
					return xssfcolor.Indexed;
				}
				return NPOI.SS.UserModel.IndexedColors.Automatic.Index;
			}
			set
			{
				this.SetFillForegroundColor(new XSSFColor
				{
					Indexed = value
				});
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600030E RID: 782 RVA: 0x0000E861 File Offset: 0x0000CA61
		// (set) Token: 0x0600030F RID: 783 RVA: 0x0000E869 File Offset: 0x0000CA69
		public IColor FillForegroundColorColor
		{
			get
			{
				return this.FillForegroundXSSFColor;
			}
			set
			{
				this.FillForegroundXSSFColor = (XSSFColor)value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000310 RID: 784 RVA: 0x0000E878 File Offset: 0x0000CA78
		// (set) Token: 0x06000311 RID: 785 RVA: 0x0000E8DC File Offset: 0x0000CADC
		public XSSFColor FillForegroundXSSFColor
		{
			get
			{
				if (this._cellXf.IsSetApplyFill() && !this._cellXf.applyFill)
				{
					return null;
				}
				int fillId = (int)this._cellXf.fillId;
				XSSFCellFill fillAt = this._stylesSource.GetFillAt(fillId);
				XSSFColor fillForegroundColor = fillAt.GetFillForegroundColor();
				if (fillForegroundColor != null && this._theme != null)
				{
					this._theme.InheritFromThemeAsRequired(fillForegroundColor);
				}
				return fillForegroundColor;
			}
			set
			{
				CT_Fill ctfill = this.GetCTFill();
				CT_PatternFill ct_PatternFill = ctfill.patternFill;
				if (value == null)
				{
					if (ct_PatternFill != null)
					{
						ct_PatternFill.UnsetFgColor();
					}
				}
				else
				{
					if (ct_PatternFill == null)
					{
						ct_PatternFill = ctfill.AddNewPatternFill();
					}
					ct_PatternFill.fgColor = value.GetCTColor();
				}
				this.AddFill(ctfill);
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000312 RID: 786 RVA: 0x0000E924 File Offset: 0x0000CB24
		// (set) Token: 0x06000313 RID: 787 RVA: 0x0000E974 File Offset: 0x0000CB74
		public FillPattern FillPattern
		{
			get
			{
				if (this._cellXf.IsSetApplyFill() && !this._cellXf.applyFill)
				{
					return 0;
				}
				int fillId = (int)this._cellXf.fillId;
				XSSFCellFill fillAt = this._stylesSource.GetFillAt(fillId);
				ST_PatternType patternType = fillAt.GetPatternType();
				if (patternType == ST_PatternType.none)
				{
					return 0;
				}
				return (short)patternType;
			}
			set
			{
				CT_Fill ctfill = this.GetCTFill();
				CT_PatternFill ct_PatternFill = ctfill.IsSetPatternFill() ? ctfill.GetPatternFill() : ctfill.AddNewPatternFill();
				if (value == null && ct_PatternFill.IsSetPatternType())
				{
					ct_PatternFill.UnsetPatternType();
				}
				else
				{
					ct_PatternFill.patternType = value;
				}
				this.AddFill(ctfill);
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000E9C0 File Offset: 0x0000CBC0
		public XSSFFont GetFont()
		{
			if (this._font == null)
			{
				this._font = this._stylesSource.GetFontAt(this.FontId);
			}
			return this._font;
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0000E9E7 File Offset: 0x0000CBE7
		public short FontIndex
		{
			get
			{
				return (short)this.FontId;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000316 RID: 790 RVA: 0x0000E9F0 File Offset: 0x0000CBF0
		// (set) Token: 0x06000317 RID: 791 RVA: 0x0000EA23 File Offset: 0x0000CC23
		public bool IsHidden
		{
			get
			{
				return this._cellXf.IsSetProtection() && this._cellXf.protection.IsSetHidden() && this._cellXf.protection.hidden;
			}
			set
			{
				if (!this._cellXf.IsSetProtection())
				{
					this._cellXf.AddNewProtection();
				}
				this._cellXf.protection.hidden = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000318 RID: 792 RVA: 0x0000EA50 File Offset: 0x0000CC50
		// (set) Token: 0x06000319 RID: 793 RVA: 0x0000EA77 File Offset: 0x0000CC77
		public short Indention
		{
			get
			{
				CT_CellAlignment alignment = this._cellXf.alignment;
				return (short)((alignment == null) ? 0L : alignment.indent);
			}
			set
			{
				this.GetCellAlignment().Indent = (long)value;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600031A RID: 794 RVA: 0x0000EA86 File Offset: 0x0000CC86
		public short Index
		{
			get
			{
				return (short)this._cellXfId;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600031B RID: 795 RVA: 0x0000EA8F File Offset: 0x0000CC8F
		protected internal int UIndex
		{
			get
			{
				return this._cellXfId;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600031C RID: 796 RVA: 0x0000EA98 File Offset: 0x0000CC98
		// (set) Token: 0x0600031D RID: 797 RVA: 0x0000EAC0 File Offset: 0x0000CCC0
		public short LeftBorderColor
		{
			get
			{
				XSSFColor leftBorderXSSFColor = this.LeftBorderXSSFColor;
				if (leftBorderXSSFColor != null)
				{
					return leftBorderXSSFColor.Indexed;
				}
				return NPOI.SS.UserModel.IndexedColors.Black.Index;
			}
			set
			{
				this.SetLeftBorderColor(new XSSFColor
				{
					Indexed = value
				});
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600031E RID: 798 RVA: 0x0000EAE4 File Offset: 0x0000CCE4
		public XSSFColor DiagonalBorderXSSFColor
		{
			get
			{
				if (!this._cellXf.applyBorder)
				{
					return null;
				}
				int borderId = (int)this._cellXf.borderId;
				XSSFCellBorder borderAt = this._stylesSource.GetBorderAt(borderId);
				return borderAt.GetBorderColor(BorderSide.DIAGONAL);
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600031F RID: 799 RVA: 0x0000EB20 File Offset: 0x0000CD20
		public XSSFColor LeftBorderXSSFColor
		{
			get
			{
				if (!this._cellXf.applyBorder)
				{
					return null;
				}
				int borderId = (int)this._cellXf.borderId;
				XSSFCellBorder borderAt = this._stylesSource.GetBorderAt(borderId);
				return borderAt.GetBorderColor(BorderSide.LEFT);
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0000EB5C File Offset: 0x0000CD5C
		// (set) Token: 0x06000321 RID: 801 RVA: 0x0000EB7D File Offset: 0x0000CD7D
		public bool IsLocked
		{
			get
			{
				return !this._cellXf.IsSetProtection() || this._cellXf.protection.locked;
			}
			set
			{
				if (!this._cellXf.IsSetProtection())
				{
					this._cellXf.AddNewProtection();
				}
				this._cellXf.protection.locked = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0000EBAC File Offset: 0x0000CDAC
		// (set) Token: 0x06000323 RID: 803 RVA: 0x0000EBD4 File Offset: 0x0000CDD4
		public short RightBorderColor
		{
			get
			{
				XSSFColor rightBorderXSSFColor = this.RightBorderXSSFColor;
				if (rightBorderXSSFColor != null)
				{
					return rightBorderXSSFColor.Indexed;
				}
				return NPOI.SS.UserModel.IndexedColors.Black.Index;
			}
			set
			{
				this.SetRightBorderColor(new XSSFColor
				{
					Indexed = value
				});
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000324 RID: 804 RVA: 0x0000EBF8 File Offset: 0x0000CDF8
		public XSSFColor RightBorderXSSFColor
		{
			get
			{
				if (!this._cellXf.applyBorder)
				{
					return null;
				}
				int borderId = (int)this._cellXf.borderId;
				XSSFCellBorder borderAt = this._stylesSource.GetBorderAt(borderId);
				return borderAt.GetBorderColor(BorderSide.RIGHT);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0000EC34 File Offset: 0x0000CE34
		// (set) Token: 0x06000326 RID: 806 RVA: 0x0000EC5B File Offset: 0x0000CE5B
		public short Rotation
		{
			get
			{
				CT_CellAlignment alignment = this._cellXf.alignment;
				return (short)((alignment == null) ? 0L : alignment.textRotation);
			}
			set
			{
				this.GetCellAlignment().TextRotation = (long)value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000327 RID: 807 RVA: 0x0000EC6C File Offset: 0x0000CE6C
		// (set) Token: 0x06000328 RID: 808 RVA: 0x0000EC94 File Offset: 0x0000CE94
		public short TopBorderColor
		{
			get
			{
				XSSFColor topBorderXSSFColor = this.TopBorderXSSFColor;
				if (topBorderXSSFColor != null)
				{
					return topBorderXSSFColor.Indexed;
				}
				return NPOI.SS.UserModel.IndexedColors.Black.Index;
			}
			set
			{
				this.SetTopBorderColor(new XSSFColor
				{
					Indexed = value
				});
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000329 RID: 809 RVA: 0x0000ECB8 File Offset: 0x0000CEB8
		public XSSFColor TopBorderXSSFColor
		{
			get
			{
				if (!this._cellXf.applyBorder)
				{
					return null;
				}
				int borderId = (int)this._cellXf.borderId;
				XSSFCellBorder borderAt = this._stylesSource.GetBorderAt(borderId);
				return borderAt.GetBorderColor(BorderSide.TOP);
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0000ECF4 File Offset: 0x0000CEF4
		// (set) Token: 0x0600032B RID: 811 RVA: 0x0000ECFC File Offset: 0x0000CEFC
		public VerticalAlignment VerticalAlignment
		{
			get
			{
				return this.GetVerticalAlignmentEnum();
			}
			set
			{
				this.GetCellAlignment().Vertical = value;
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000ED0C File Offset: 0x0000CF0C
		internal VerticalAlignment GetVerticalAlignmentEnum()
		{
			CT_CellAlignment alignment = this._cellXf.alignment;
			if (alignment != null && alignment.IsSetVertical())
			{
				return (VerticalAlignment)alignment.vertical;
			}
			return VerticalAlignment.BOTTOM;
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600032D RID: 813 RVA: 0x0000ED38 File Offset: 0x0000CF38
		// (set) Token: 0x0600032E RID: 814 RVA: 0x0000ED5C File Offset: 0x0000CF5C
		public bool WrapText
		{
			get
			{
				CT_CellAlignment alignment = this._cellXf.alignment;
				return alignment != null && alignment.wrapText;
			}
			set
			{
				this.GetCellAlignment().WrapText = value;
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0000ED6C File Offset: 0x0000CF6C
		public void SetBottomBorderColor(XSSFColor color)
		{
			CT_Border ctborder = this.GetCTBorder();
			if (color == null && !ctborder.IsSetBottom())
			{
				return;
			}
			CT_BorderPr ct_BorderPr = ctborder.IsSetBottom() ? ctborder.bottom : ctborder.AddNewBottom();
			if (color != null)
			{
				ct_BorderPr.SetColor(color.GetCTColor());
			}
			else
			{
				ct_BorderPr.UnsetColor();
			}
			int borderId = this._stylesSource.PutBorder(new XSSFCellBorder(ctborder, this._theme));
			this._cellXf.borderId = (uint)borderId;
			this._cellXf.applyBorder = true;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000EDEC File Offset: 0x0000CFEC
		public void SetFillBackgroundColor(XSSFColor color)
		{
			CT_Fill ctfill = this.GetCTFill();
			CT_PatternFill ct_PatternFill = ctfill.GetPatternFill();
			if (color == null)
			{
				if (ct_PatternFill != null)
				{
					ct_PatternFill.UnsetBgColor();
				}
			}
			else
			{
				if (ct_PatternFill == null)
				{
					ct_PatternFill = ctfill.AddNewPatternFill();
				}
				ct_PatternFill.bgColor = color.GetCTColor();
			}
			int fillId = this._stylesSource.PutFill(new XSSFCellFill(ctfill));
			this._cellXf.fillId = (uint)fillId;
			this._cellXf.applyFill = true;
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0000EE58 File Offset: 0x0000D058
		public void SetFillForegroundColor(XSSFColor color)
		{
			CT_Fill ctfill = this.GetCTFill();
			CT_PatternFill ct_PatternFill = ctfill.GetPatternFill();
			if (color == null)
			{
				if (ct_PatternFill != null)
				{
					ct_PatternFill.UnsetFgColor();
				}
			}
			else
			{
				if (ct_PatternFill == null)
				{
					ct_PatternFill = ctfill.AddNewPatternFill();
				}
				ct_PatternFill.fgColor = color.GetCTColor();
			}
			int fillId = this._stylesSource.PutFill(new XSSFCellFill(ctfill));
			this._cellXf.fillId = (uint)fillId;
			this._cellXf.applyFill = true;
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000EEC4 File Offset: 0x0000D0C4
		public CT_Fill GetCTFill()
		{
			CT_Fill result;
			if (!this._cellXf.IsSetApplyFill() || this._cellXf.applyFill)
			{
				int fillId = (int)this._cellXf.fillId;
				XSSFCellFill fillAt = this._stylesSource.GetFillAt(fillId);
				result = fillAt.GetCTFill().Copy();
			}
			else
			{
				result = new CT_Fill();
			}
			return result;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000EF1C File Offset: 0x0000D11C
		public CT_Border GetCTBorder()
		{
			CT_Border ct_Border;
			if (this._cellXf.applyBorder)
			{
				int borderId = (int)this._cellXf.borderId;
				XSSFCellBorder borderAt = this._stylesSource.GetBorderAt(borderId);
				ct_Border = borderAt.GetCTBorder();
			}
			else
			{
				ct_Border = new CT_Border();
				ct_Border.AddNewLeft();
				ct_Border.AddNewRight();
				ct_Border.AddNewTop();
				ct_Border.AddNewBottom();
				ct_Border.AddNewDiagonal();
			}
			return ct_Border;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000EF84 File Offset: 0x0000D184
		public void SetFont(IFont font)
		{
			if (font != null)
			{
				long num = (long)font.Index;
				this._cellXf.fontId = (uint)num;
				this._cellXf.fontIdSpecified = true;
				this._cellXf.applyFont = true;
				return;
			}
			this._cellXf.applyFont = false;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000EFD0 File Offset: 0x0000D1D0
		public void SetDiagonalBorderColor(XSSFColor color)
		{
			CT_Border ctborder = this.GetCTBorder();
			if (color == null && !ctborder.IsSetDiagonal())
			{
				return;
			}
			CT_BorderPr ct_BorderPr = ctborder.IsSetDiagonal() ? ctborder.diagonal : ctborder.AddNewDiagonal();
			if (color != null)
			{
				ct_BorderPr.color = color.GetCTColor();
			}
			else
			{
				ct_BorderPr.UnsetColor();
			}
			int borderId = this._stylesSource.PutBorder(new XSSFCellBorder(ctborder, this._theme));
			this._cellXf.borderId = (uint)borderId;
			this._cellXf.applyBorder = true;
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000F050 File Offset: 0x0000D250
		public void SetLeftBorderColor(XSSFColor color)
		{
			CT_Border ctborder = this.GetCTBorder();
			if (color == null && !ctborder.IsSetLeft())
			{
				return;
			}
			CT_BorderPr ct_BorderPr = ctborder.IsSetLeft() ? ctborder.left : ctborder.AddNewLeft();
			if (color != null)
			{
				ct_BorderPr.color = color.GetCTColor();
			}
			else
			{
				ct_BorderPr.UnsetColor();
			}
			int borderId = this._stylesSource.PutBorder(new XSSFCellBorder(ctborder, this._theme));
			this._cellXf.borderId = (uint)borderId;
			this._cellXf.applyBorder = true;
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000F0D0 File Offset: 0x0000D2D0
		public void SetRightBorderColor(XSSFColor color)
		{
			CT_Border ctborder = this.GetCTBorder();
			if (color == null && !ctborder.IsSetRight())
			{
				return;
			}
			CT_BorderPr ct_BorderPr = ctborder.IsSetRight() ? ctborder.right : ctborder.AddNewRight();
			if (color != null)
			{
				ct_BorderPr.color = color.GetCTColor();
			}
			else
			{
				ct_BorderPr.UnsetColor();
			}
			int borderId = this._stylesSource.PutBorder(new XSSFCellBorder(ctborder, this._theme));
			this._cellXf.borderId = (uint)borderId;
			this._cellXf.applyBorder = true;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000F150 File Offset: 0x0000D350
		public void SetTopBorderColor(XSSFColor color)
		{
			CT_Border ctborder = this.GetCTBorder();
			if (color == null && !ctborder.IsSetTop())
			{
				return;
			}
			CT_BorderPr ct_BorderPr = ctborder.IsSetTop() ? ctborder.top : ctborder.AddNewTop();
			if (color != null)
			{
				ct_BorderPr.color = color.GetCTColor();
			}
			else
			{
				ct_BorderPr.UnsetColor();
			}
			int borderId = this._stylesSource.PutBorder(new XSSFCellBorder(ctborder, this._theme));
			this._cellXf.borderId = (uint)borderId;
			this._cellXf.applyBorder = true;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000F1CE File Offset: 0x0000D3CE
		public void SetVerticalAlignment(short align)
		{
			this.GetCellAlignment().Vertical = (VerticalAlignment)align;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000F1DC File Offset: 0x0000D3DC
		public XSSFColor GetBorderColor(BorderSide side)
		{
			switch (side)
			{
			case BorderSide.TOP:
				return this.TopBorderXSSFColor;
			case BorderSide.RIGHT:
				return this.RightBorderXSSFColor;
			case BorderSide.BOTTOM:
				return this.BottomBorderXSSFColor;
			case BorderSide.LEFT:
				return this.LeftBorderXSSFColor;
			default:
				throw new ArgumentException("Unknown border: " + side);
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000F234 File Offset: 0x0000D434
		public void SetBorderColor(BorderSide side, XSSFColor color)
		{
			switch (side)
			{
			case BorderSide.TOP:
				this.SetTopBorderColor(color);
				return;
			case BorderSide.RIGHT:
				this.SetRightBorderColor(color);
				return;
			case BorderSide.BOTTOM:
				this.SetBottomBorderColor(color);
				return;
			case BorderSide.LEFT:
				this.SetLeftBorderColor(color);
				return;
			default:
				return;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0000F279 File Offset: 0x0000D479
		private int FontId
		{
			get
			{
				if (this._cellXf.IsSetFontId())
				{
					return (int)this._cellXf.fontId;
				}
				return (int)this._cellStyleXf.fontId;
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000F29F File Offset: 0x0000D49F
		internal XSSFCellAlignment GetCellAlignment()
		{
			if (this._cellAlignment == null)
			{
				this._cellAlignment = new XSSFCellAlignment(this.GetCTCellAlignment());
			}
			return this._cellAlignment;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000F2C0 File Offset: 0x0000D4C0
		internal CT_CellAlignment GetCTCellAlignment()
		{
			if (this._cellXf.alignment == null)
			{
				this._cellXf.alignment = new CT_CellAlignment();
			}
			return this._cellXf.alignment;
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000F2EA File Offset: 0x0000D4EA
		public override int GetHashCode()
		{
			return this._cellXf.ToString().GetHashCode();
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000F2FC File Offset: 0x0000D4FC
		public override bool Equals(object o)
		{
			if (o == null || !(o is XSSFCellStyle))
			{
				return false;
			}
			XSSFCellStyle xssfcellStyle = (XSSFCellStyle)o;
			return this._cellXf.ToString().Equals(xssfcellStyle.GetCoreXf().ToString());
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000F338 File Offset: 0x0000D538
		public object Clone()
		{
			CT_Xf cellXf = this._cellXf.Copy();
			int styleXfsSize = this._stylesSource.StyleXfsSize;
			int num = this._stylesSource.PutCellXf(cellXf);
			return new XSSFCellStyle(num - 1, styleXfsSize - 1, this._stylesSource, this._theme);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000F381 File Offset: 0x0000D581
		public IFont GetFont(IWorkbook parentWorkbook)
		{
			return this.GetFont();
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000343 RID: 835 RVA: 0x0000F38C File Offset: 0x0000D58C
		// (set) Token: 0x06000344 RID: 836 RVA: 0x0000F3B0 File Offset: 0x0000D5B0
		public bool ShrinkToFit
		{
			get
			{
				CT_CellAlignment alignment = this._cellXf.alignment;
				return alignment != null && alignment.shrinkToFit;
			}
			set
			{
				this.GetCTCellAlignment().shrinkToFit = value;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000345 RID: 837 RVA: 0x0000F3C0 File Offset: 0x0000D5C0
		// (set) Token: 0x06000346 RID: 838 RVA: 0x0000F3E8 File Offset: 0x0000D5E8
		public short BorderDiagonalColor
		{
			get
			{
				XSSFColor diagonalBorderXSSFColor = this.DiagonalBorderXSSFColor;
				if (diagonalBorderXSSFColor != null)
				{
					return diagonalBorderXSSFColor.Indexed;
				}
				return NPOI.SS.UserModel.IndexedColors.Black.Index;
			}
			set
			{
				this.SetDiagonalBorderColor(new XSSFColor
				{
					Indexed = value
				});
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000347 RID: 839 RVA: 0x0000F40C File Offset: 0x0000D60C
		// (set) Token: 0x06000348 RID: 840 RVA: 0x0000F45C File Offset: 0x0000D65C
		public BorderStyle BorderDiagonalLineStyle
		{
			get
			{
				if (!this._cellXf.applyBorder)
				{
					return BorderStyle.NONE;
				}
				int borderId = (int)this._cellXf.borderId;
				CT_Border ctborder = this._stylesSource.GetBorderAt(borderId).GetCTBorder();
				if (!ctborder.IsSetDiagonal())
				{
					return BorderStyle.NONE;
				}
				return (BorderStyle)((short)ctborder.diagonal.style);
			}
			set
			{
				CT_Border ctborder = this.GetCTBorder();
				CT_BorderPr ct_BorderPr = ctborder.IsSetDiagonal() ? ctborder.diagonal : ctborder.AddNewDiagonal();
				if (value == BorderStyle.NONE)
				{
					ctborder.unsetDiagonal();
				}
				else
				{
					ct_BorderPr.style = (ST_BorderStyle)value;
				}
				int borderId = this._stylesSource.PutBorder(new XSSFCellBorder(ctborder, this._theme));
				this._cellXf.borderId = (uint)borderId;
				this._cellXf.applyBorder = true;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0000F4CC File Offset: 0x0000D6CC
		// (set) Token: 0x0600034A RID: 842 RVA: 0x0000F508 File Offset: 0x0000D708
		public BorderDiagonal BorderDiagonal
		{
			get
			{
				CT_Border ctborder = this.GetCTBorder();
				if (ctborder.diagonalDown && ctborder.diagonalUp)
				{
					return 3;
				}
				if (ctborder.diagonalDown)
				{
					return 1;
				}
				if (ctborder.diagonalUp)
				{
					return 2;
				}
				return 0;
			}
			set
			{
				CT_Border ctborder = this.GetCTBorder();
				if (value == 3)
				{
					ctborder.diagonalDown = true;
					ctborder.diagonalDownSpecified = true;
					ctborder.diagonalUp = true;
					ctborder.diagonalUpSpecified = true;
					return;
				}
				if (value == 2)
				{
					ctborder.diagonalDown = false;
					ctborder.diagonalDownSpecified = false;
					ctborder.diagonalUp = true;
					ctborder.diagonalUpSpecified = true;
					return;
				}
				if (value == 1)
				{
					ctborder.diagonalDown = true;
					ctborder.diagonalDownSpecified = true;
					ctborder.diagonalUp = false;
					ctborder.diagonalUpSpecified = false;
					return;
				}
				ctborder.unsetDiagonal();
				ctborder.diagonalDown = false;
				ctborder.diagonalDownSpecified = false;
				ctborder.diagonalUp = false;
				ctborder.diagonalUpSpecified = false;
			}
		}

		// Token: 0x0400010D RID: 269
		private int _cellXfId;

		// Token: 0x0400010E RID: 270
		private StylesTable _stylesSource;

		// Token: 0x0400010F RID: 271
		private CT_Xf _cellXf;

		// Token: 0x04000110 RID: 272
		private CT_Xf _cellStyleXf;

		// Token: 0x04000111 RID: 273
		private XSSFFont _font;

		// Token: 0x04000112 RID: 274
		private XSSFCellAlignment _cellAlignment;

		// Token: 0x04000113 RID: 275
		private ThemesTable _theme;
	}
}
