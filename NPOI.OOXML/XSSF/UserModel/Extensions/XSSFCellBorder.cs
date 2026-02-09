using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.XSSF.Model;

namespace NPOI.XSSF.UserModel.Extensions
{
	// Token: 0x02000030 RID: 48
	public class XSSFCellBorder
	{
		// Token: 0x06000226 RID: 550 RVA: 0x0000AB58 File Offset: 0x00008D58
		public XSSFCellBorder(CT_Border border, ThemesTable theme) : this(border)
		{
			this._theme = theme;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000AB68 File Offset: 0x00008D68
		public XSSFCellBorder(CT_Border border)
		{
			this.border = border;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000AB77 File Offset: 0x00008D77
		public XSSFCellBorder()
		{
			this.border = new CT_Border();
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000AB8A File Offset: 0x00008D8A
		public void SetThemesTable(ThemesTable themes)
		{
			this._theme = themes;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000AB93 File Offset: 0x00008D93
		public CT_Border GetCTBorder()
		{
			return this.border;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000AB9C File Offset: 0x00008D9C
		public BorderStyle GetBorderStyle(BorderSide side)
		{
			CT_BorderPr ct_BorderPr = this.GetBorder(side);
			ST_BorderStyle? st_BorderStyle = new ST_BorderStyle?((ct_BorderPr == null) ? ST_BorderStyle.none : ct_BorderPr.style);
			return (BorderStyle)((short)st_BorderStyle.Value);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000ABCC File Offset: 0x00008DCC
		public void SetBorderStyle(BorderSide side, BorderStyle style)
		{
			this.GetBorder(side, true).style = (ST_BorderStyle)Enum.GetValues(typeof(ST_BorderStyle)).GetValue((int)(style + 1));
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000ABF8 File Offset: 0x00008DF8
		public XSSFColor GetBorderColor(BorderSide side)
		{
			CT_BorderPr ct_BorderPr = this.GetBorder(side);
			if (ct_BorderPr != null && ct_BorderPr.IsSetColor())
			{
				XSSFColor xssfcolor = new XSSFColor(ct_BorderPr.color);
				if (this._theme != null)
				{
					this._theme.InheritFromThemeAsRequired(xssfcolor);
				}
				return xssfcolor;
			}
			return null;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000AC3C File Offset: 0x00008E3C
		public void SetBorderColor(BorderSide side, XSSFColor color)
		{
			CT_BorderPr ct_BorderPr = this.GetBorder(side, true);
			if (color == null)
			{
				ct_BorderPr.UnsetColor();
				return;
			}
			ct_BorderPr.color = color.GetCTColor();
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000AC68 File Offset: 0x00008E68
		private CT_BorderPr GetBorder(BorderSide side)
		{
			return this.GetBorder(side, false);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000AC74 File Offset: 0x00008E74
		private CT_BorderPr GetBorder(BorderSide side, bool ensure)
		{
			CT_BorderPr ct_BorderPr;
			switch (side)
			{
			case BorderSide.TOP:
				ct_BorderPr = this.border.top;
				if (ensure && ct_BorderPr == null)
				{
					ct_BorderPr = this.border.AddNewTop();
				}
				break;
			case BorderSide.RIGHT:
				ct_BorderPr = this.border.right;
				if (ensure && ct_BorderPr == null)
				{
					ct_BorderPr = this.border.AddNewRight();
				}
				break;
			case BorderSide.BOTTOM:
				ct_BorderPr = this.border.bottom;
				if (ensure && ct_BorderPr == null)
				{
					ct_BorderPr = this.border.AddNewBottom();
				}
				break;
			case BorderSide.LEFT:
				ct_BorderPr = this.border.left;
				if (ensure && ct_BorderPr == null)
				{
					ct_BorderPr = this.border.AddNewLeft();
				}
				break;
			case BorderSide.DIAGONAL:
				ct_BorderPr = this.border.diagonal;
				if (ensure && ct_BorderPr == null)
				{
					ct_BorderPr = this.border.AddNewDiagonal();
				}
				break;
			default:
				throw new ArgumentException("No suitable side specified for the border");
			}
			return ct_BorderPr;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000AD57 File Offset: 0x00008F57
		public override int GetHashCode()
		{
			return this.border.ToString().GetHashCode();
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000AD6C File Offset: 0x00008F6C
		public override bool Equals(object o)
		{
			if (!(o is XSSFCellBorder))
			{
				return false;
			}
			XSSFCellBorder xssfcellBorder = (XSSFCellBorder)o;
			return this.border.ToString().Equals(xssfcellBorder.GetCTBorder().ToString());
		}

		// Token: 0x040000B2 RID: 178
		private ThemesTable _theme;

		// Token: 0x040000B3 RID: 179
		private CT_Border border;
	}
}
