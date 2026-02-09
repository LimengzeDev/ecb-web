using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.XSSF.UserModel.Extensions;

namespace NPOI.XSSF.Model
{
	// Token: 0x02000020 RID: 32
	public class StylesTable : POIXMLDocumentPart
	{
		// Token: 0x06000156 RID: 342 RVA: 0x00008584 File Offset: 0x00006784
		public StylesTable()
		{
			this.doc = new StyleSheetDocument();
			this.doc.AddNewStyleSheet();
			this.Initialize();
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00008618 File Offset: 0x00006818
		internal StylesTable(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			XmlDocument xmldoc = POIXMLDocumentPart.ConvertStreamToXml(part.GetInputStream());
			this.ReadFrom(xmldoc);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000086A2 File Offset: 0x000068A2
		public ThemesTable GetTheme()
		{
			return this.theme;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x000086AC File Offset: 0x000068AC
		public void SetTheme(ThemesTable theme)
		{
			this.theme = theme;
			foreach (XSSFFont xssffont in this.fonts)
			{
				xssffont.SetThemesTable(theme);
			}
			foreach (XSSFCellBorder xssfcellBorder in this.borders)
			{
				xssfcellBorder.SetThemesTable(theme);
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00008748 File Offset: 0x00006948
		protected void ReadFrom(XmlDocument xmldoc)
		{
			try
			{
				this.doc = StyleSheetDocument.Parse(xmldoc, POIXMLDocumentPart.NamespaceManager);
				CT_Stylesheet styleSheet = this.doc.GetStyleSheet();
				CT_NumFmts numFmts = styleSheet.numFmts;
				if (numFmts != null)
				{
					foreach (CT_NumFmt ct_NumFmt in numFmts.numFmt)
					{
						int numFmtId = (int)ct_NumFmt.numFmtId;
						this.numberFormats.Add(numFmtId, ct_NumFmt.formatCode);
						this.usedNumberFormats[numFmtId] = true;
					}
				}
				CT_Fonts ct_Fonts = styleSheet.fonts;
				if (ct_Fonts != null)
				{
					int num = 0;
					foreach (CT_Font font in ct_Fonts.font)
					{
						XSSFFont item = new XSSFFont(font, num);
						this.fonts.Add(item);
						num++;
					}
				}
				CT_Fills ct_Fills = styleSheet.fills;
				if (ct_Fills != null)
				{
					foreach (CT_Fill fill in ct_Fills.fill)
					{
						this.fills.Add(new XSSFCellFill(fill));
					}
				}
				CT_Borders ct_Borders = styleSheet.borders;
				if (ct_Borders != null)
				{
					foreach (CT_Border border in ct_Borders.border)
					{
						this.borders.Add(new XSSFCellBorder(border));
					}
				}
				CT_CellXfs cellXfs = styleSheet.cellXfs;
				if (cellXfs != null)
				{
					this.xfs.AddRange(cellXfs.xf);
				}
				CT_CellStyleXfs cellStyleXfs = styleSheet.cellStyleXfs;
				if (cellStyleXfs != null)
				{
					this.styleXfs.AddRange(cellStyleXfs.xf);
				}
				CT_Dxfs ct_Dxfs = styleSheet.dxfs;
				if (ct_Dxfs != null)
				{
					this.dxfs.AddRange(ct_Dxfs.dxf);
				}
			}
			catch (XmlException ex)
			{
				throw new IOException(ex.Message);
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x000089B4 File Offset: 0x00006BB4
		public string GetNumberFormatAt(int idx)
		{
			if (this.numberFormats.ContainsKey(idx))
			{
				return this.numberFormats[idx];
			}
			return null;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x000089D4 File Offset: 0x00006BD4
		public int PutNumberFormat(string fmt)
		{
			if (this.numberFormats.ContainsValue(fmt))
			{
				foreach (KeyValuePair<int, string> keyValuePair in this.numberFormats)
				{
					if (keyValuePair.Value.Equals(fmt))
					{
						return keyValuePair.Key;
					}
				}
				throw new InvalidOperationException("Found the format, but couldn't figure out where - should never happen!");
			}
			for (int i = StylesTable.FIRST_CUSTOM_STYLE_ID; i < this.usedNumberFormats.Length; i++)
			{
				if (!this.usedNumberFormats[i])
				{
					this.usedNumberFormats[i] = true;
					this.numberFormats.Add(i, fmt);
					return i;
				}
			}
			throw new InvalidOperationException("The maximum number of Data Formats was exceeded. You can define up to " + this.usedNumberFormats.Length + " formats in a .xlsx Workbook");
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00008AB0 File Offset: 0x00006CB0
		public XSSFFont GetFontAt(int idx)
		{
			return this.fonts[idx];
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00008AC0 File Offset: 0x00006CC0
		public int PutFont(XSSFFont font, bool forceRegistration)
		{
			int num = -1;
			if (!forceRegistration)
			{
				num = this.fonts.IndexOf(font);
			}
			if (num != -1)
			{
				return num;
			}
			num = this.fonts.Count;
			this.fonts.Add(font);
			return num;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00008AFE File Offset: 0x00006CFE
		public int PutFont(XSSFFont font)
		{
			return this.PutFont(font, false);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00008B08 File Offset: 0x00006D08
		public XSSFCellStyle GetStyleAt(int idx)
		{
			int cellStyleXfId = 0;
			if (this.xfs[idx].xfId > 0U)
			{
				cellStyleXfId = (int)this.xfs[idx].xfId;
			}
			return new XSSFCellStyle(idx, cellStyleXfId, this, this.theme);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00008B4C File Offset: 0x00006D4C
		public int PutStyle(XSSFCellStyle style)
		{
			CT_Xf coreXf = style.GetCoreXf();
			if (!this.xfs.Contains(coreXf))
			{
				this.xfs.Add(coreXf);
			}
			return this.xfs.IndexOf(coreXf);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00008B86 File Offset: 0x00006D86
		public XSSFCellBorder GetBorderAt(int idx)
		{
			return this.borders[idx];
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00008B94 File Offset: 0x00006D94
		public int PutBorder(XSSFCellBorder border)
		{
			int num = this.borders.IndexOf(border);
			if (num != -1)
			{
				return num;
			}
			this.borders.Add(border);
			border.SetThemesTable(this.theme);
			return this.borders.Count - 1;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00008BD9 File Offset: 0x00006DD9
		public XSSFCellFill GetFillAt(int idx)
		{
			return this.fills[idx];
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00008BE7 File Offset: 0x00006DE7
		public List<XSSFCellBorder> GetBorders()
		{
			return this.borders;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00008BEF File Offset: 0x00006DEF
		public ReadOnlyCollection<XSSFCellFill> GetFills()
		{
			return this.fills.AsReadOnly();
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00008BFC File Offset: 0x00006DFC
		public List<XSSFFont> GetFonts()
		{
			return this.fonts;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00008C04 File Offset: 0x00006E04
		public Dictionary<int, string> GetNumberFormats()
		{
			return this.numberFormats;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00008C0C File Offset: 0x00006E0C
		public int PutFill(XSSFCellFill fill)
		{
			int num = this.fills.IndexOf(fill);
			if (num != -1)
			{
				return num;
			}
			this.fills.Add(fill);
			return this.fills.Count - 1;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00008C45 File Offset: 0x00006E45
		internal CT_Xf GetCellXfAt(int idx)
		{
			return this.xfs[idx];
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00008C53 File Offset: 0x00006E53
		internal int PutCellXf(CT_Xf cellXf)
		{
			this.xfs.Add(cellXf);
			return this.xfs.Count;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00008C6C File Offset: 0x00006E6C
		internal void ReplaceCellXfAt(int idx, CT_Xf cellXf)
		{
			this.xfs[idx] = cellXf;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00008C7B File Offset: 0x00006E7B
		internal CT_Xf GetCellStyleXfAt(int idx)
		{
			if (idx < 0 || idx > this.styleXfs.Count)
			{
				return null;
			}
			return this.styleXfs[idx];
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00008C9D File Offset: 0x00006E9D
		internal int PutCellStyleXf(CT_Xf cellStyleXf)
		{
			this.styleXfs.Add(cellStyleXf);
			return this.styleXfs.Count;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00008CB6 File Offset: 0x00006EB6
		internal void ReplaceCellStyleXfAt(int idx, CT_Xf cellStyleXf)
		{
			this.styleXfs[idx] = cellStyleXf;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00008CC5 File Offset: 0x00006EC5
		public int NumCellStyles
		{
			get
			{
				return this.xfs.Count;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00008CD2 File Offset: 0x00006ED2
		internal int NumberFormatSize
		{
			get
			{
				return this.numberFormats.Count;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00008CDF File Offset: 0x00006EDF
		internal int XfsSize
		{
			get
			{
				return this.xfs.Count;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00008CEC File Offset: 0x00006EEC
		internal int StyleXfsSize
		{
			get
			{
				return this.styleXfs.Count;
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00008CF9 File Offset: 0x00006EF9
		internal CT_Stylesheet GetCTStylesheet()
		{
			return this.doc.GetStyleSheet();
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000175 RID: 373 RVA: 0x00008D06 File Offset: 0x00006F06
		internal int DXfsSize
		{
			get
			{
				return this.dxfs.Count;
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00008D14 File Offset: 0x00006F14
		public void WriteTo(Stream out1)
		{
			CT_Stylesheet styleSheet = this.doc.GetStyleSheet();
			CT_NumFmts ct_NumFmts = new CT_NumFmts();
			ct_NumFmts.count = (uint)this.numberFormats.Count;
			if (ct_NumFmts.count > 0U)
			{
				ct_NumFmts.countSpecified = true;
			}
			for (int i = 0; i < this.usedNumberFormats.Length; i++)
			{
				if (this.usedNumberFormats[i])
				{
					CT_NumFmt ct_NumFmt = ct_NumFmts.AddNewNumFmt();
					ct_NumFmt.numFmtId = (uint)i;
					ct_NumFmt.formatCode = this.numberFormats[i];
				}
			}
			if (ct_NumFmts.count > 0U)
			{
				styleSheet.numFmts = ct_NumFmts;
			}
			CT_Fonts ct_Fonts = styleSheet.fonts;
			if (ct_Fonts == null)
			{
				ct_Fonts = new CT_Fonts();
			}
			ct_Fonts.count = (uint)this.fonts.Count;
			if (ct_Fonts.count > 0U)
			{
				ct_Fonts.countSpecified = true;
			}
			List<CT_Font> list = new List<CT_Font>(this.fonts.Count);
			foreach (XSSFFont xssffont in this.fonts)
			{
				list.Add(xssffont.GetCTFont());
			}
			ct_Fonts.SetFontArray(list);
			styleSheet.fonts = ct_Fonts;
			CT_Fills ct_Fills = styleSheet.fills;
			if (ct_Fills == null)
			{
				ct_Fills = new CT_Fills();
			}
			ct_Fills.count = (uint)this.fills.Count;
			List<CT_Fill> list2 = new List<CT_Fill>(this.fills.Count);
			foreach (XSSFCellFill xssfcellFill in this.fills)
			{
				list2.Add(xssfcellFill.GetCTFill());
			}
			ct_Fills.SetFillArray(list2);
			if (ct_Fills.count > 0U)
			{
				ct_Fills.countSpecified = true;
			}
			styleSheet.fills = ct_Fills;
			CT_Borders ct_Borders = styleSheet.borders;
			if (ct_Borders == null)
			{
				ct_Borders = new CT_Borders();
			}
			ct_Borders.count = (uint)this.borders.Count;
			List<CT_Border> list3 = new List<CT_Border>(this.borders.Count);
			foreach (XSSFCellBorder xssfcellBorder in this.borders)
			{
				list3.Add(xssfcellBorder.GetCTBorder());
			}
			ct_Borders.SetBorderArray(list3);
			styleSheet.borders = ct_Borders;
			if (this.xfs.Count > 0)
			{
				CT_CellXfs ct_CellXfs = styleSheet.cellXfs;
				if (ct_CellXfs == null)
				{
					ct_CellXfs = new CT_CellXfs();
				}
				ct_CellXfs.count = (uint)this.xfs.Count;
				if (ct_CellXfs.count > 0U)
				{
					ct_CellXfs.countSpecified = true;
				}
				ct_CellXfs.xf = this.xfs;
				styleSheet.cellXfs = ct_CellXfs;
			}
			if (this.styleXfs.Count > 0)
			{
				CT_CellStyleXfs ct_CellStyleXfs = styleSheet.cellStyleXfs;
				if (ct_CellStyleXfs == null)
				{
					ct_CellStyleXfs = new CT_CellStyleXfs();
				}
				ct_CellStyleXfs.count = (uint)this.styleXfs.Count;
				if (ct_CellStyleXfs.count > 0U)
				{
					ct_CellStyleXfs.countSpecified = true;
				}
				ct_CellStyleXfs.xf = this.styleXfs;
				styleSheet.cellStyleXfs = ct_CellStyleXfs;
			}
			if (this.dxfs.Count > 0)
			{
				CT_Dxfs ct_Dxfs = styleSheet.dxfs;
				if (ct_Dxfs == null)
				{
					ct_Dxfs = new CT_Dxfs();
				}
				ct_Dxfs.count = (uint)this.dxfs.Count;
				if (ct_Dxfs.count > 0U)
				{
					ct_Dxfs.countSpecified = true;
				}
				ct_Dxfs.dxf = this.dxfs;
				styleSheet.dxfs = ct_Dxfs;
			}
			this.doc.Save(out1);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000909C File Offset: 0x0000729C
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			Stream outputStream = packagePart.GetOutputStream();
			this.WriteTo(outputStream);
			outputStream.Close();
		}

		// Token: 0x06000178 RID: 376 RVA: 0x000090C4 File Offset: 0x000072C4
		private void Initialize()
		{
			XSSFFont item = StylesTable.CreateDefaultFont();
			this.fonts.Add(item);
			CT_Fill[] array = StylesTable.CreateDefaultFills();
			this.fills.Add(new XSSFCellFill(array[0]));
			this.fills.Add(new XSSFCellFill(array[1]));
			CT_Border border = StylesTable.CreateDefaultBorder();
			this.borders.Add(new XSSFCellBorder(border));
			CT_Xf item2 = StylesTable.CreateDefaultXf();
			this.styleXfs.Add(item2);
			CT_Xf ct_Xf = StylesTable.CreateDefaultXf();
			ct_Xf.xfId = 0U;
			this.xfs.Add(ct_Xf);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00009154 File Offset: 0x00007354
		private static CT_Xf CreateDefaultXf()
		{
			return new CT_Xf
			{
				numFmtId = 0U,
				fontId = 0U,
				fillId = 0U,
				borderId = 0U
			};
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00009184 File Offset: 0x00007384
		private static CT_Border CreateDefaultBorder()
		{
			CT_Border ct_Border = new CT_Border();
			ct_Border.AddNewLeft();
			ct_Border.AddNewRight();
			ct_Border.AddNewTop();
			ct_Border.AddNewBottom();
			ct_Border.AddNewDiagonal();
			return ct_Border;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x000091BC File Offset: 0x000073BC
		private static CT_Fill[] CreateDefaultFills()
		{
			CT_Fill[] array = new CT_Fill[]
			{
				new CT_Fill(),
				new CT_Fill()
			};
			array[0].AddNewPatternFill().patternType = ST_PatternType.none;
			array[1].AddNewPatternFill().patternType = ST_PatternType.darkGray;
			return array;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00009200 File Offset: 0x00007400
		private static XSSFFont CreateDefaultFont()
		{
			CT_Font font = new CT_Font();
			XSSFFont xssffont = new XSSFFont(font, 0);
			xssffont.FontHeightInPoints = 11;
			xssffont.Color = XSSFFont.DEFAULT_FONT_COLOR;
			xssffont.FontName = "Calibri";
			xssffont.SetFamily(FontFamily.SWISS);
			xssffont.SetScheme(FontScheme.MINOR);
			return xssffont;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00009250 File Offset: 0x00007450
		public CT_Dxf GetDxfAt(int idx)
		{
			return this.dxfs[idx];
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000925E File Offset: 0x0000745E
		public int PutDxf(CT_Dxf dxf)
		{
			this.dxfs.Add(dxf);
			return this.dxfs.Count;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00009278 File Offset: 0x00007478
		public XSSFCellStyle CreateCellStyle()
		{
			int count = this.styleXfs.Count;
			if (count > StylesTable.MAXIMUM_STYLE_ID)
			{
				throw new InvalidOperationException("The maximum number of Cell Styles was exceeded. You can define up to " + StylesTable.MAXIMUM_STYLE_ID + " style in a .xlsx Workbook");
			}
			int num = this.PutCellXf(new CT_Xf
			{
				numFmtId = 0U,
				fontId = 0U,
				fillId = 0U,
				borderId = 0U,
				xfId = 0U
			});
			return new XSSFCellStyle(num - 1, count - 1, this, this.theme);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000092FC File Offset: 0x000074FC
		public XSSFFont FindFont(short boldWeight, short color, short fontHeight, string name, bool italic, bool strikeout, FontSuperScript typeOffset, FontUnderlineType underline)
		{
			foreach (XSSFFont xssffont in this.fonts)
			{
				if (xssffont.Boldweight == boldWeight && xssffont.Color == color && xssffont.FontHeight == (double)fontHeight && xssffont.FontName.Equals(name) && xssffont.IsItalic == italic && xssffont.IsStrikeout == strikeout && xssffont.TypeOffset == typeOffset && xssffont.Underline == underline)
				{
					return xssffont;
				}
			}
			return null;
		}

		// Token: 0x04000086 RID: 134
		private Dictionary<int, string> numberFormats = new Dictionary<int, string>();

		// Token: 0x04000087 RID: 135
		private bool[] usedNumberFormats = new bool[SpreadsheetVersion.EXCEL2007.MaxCellStyles];

		// Token: 0x04000088 RID: 136
		private List<XSSFFont> fonts = new List<XSSFFont>();

		// Token: 0x04000089 RID: 137
		private List<XSSFCellFill> fills = new List<XSSFCellFill>();

		// Token: 0x0400008A RID: 138
		private List<XSSFCellBorder> borders = new List<XSSFCellBorder>();

		// Token: 0x0400008B RID: 139
		private List<CT_Xf> styleXfs = new List<CT_Xf>();

		// Token: 0x0400008C RID: 140
		private List<CT_Xf> xfs = new List<CT_Xf>();

		// Token: 0x0400008D RID: 141
		private List<CT_Dxf> dxfs = new List<CT_Dxf>();

		// Token: 0x0400008E RID: 142
		public static int FIRST_CUSTOM_STYLE_ID = 165;

		// Token: 0x0400008F RID: 143
		private static int MAXIMUM_STYLE_ID = SpreadsheetVersion.EXCEL2007.MaxCellStyles;

		// Token: 0x04000090 RID: 144
		private StyleSheetDocument doc;

		// Token: 0x04000091 RID: 145
		private ThemesTable theme;
	}
}
