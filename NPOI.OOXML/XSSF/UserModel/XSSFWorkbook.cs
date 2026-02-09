using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.Formula;
using NPOI.SS.Formula.Udf;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.XSSF.Model;
using NPOI.XSSF.UserModel.Helpers;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000093 RID: 147
	public class XSSFWorkbook : POIXMLDocument, IWorkbook
	{
		// Token: 0x0600085A RID: 2138 RVA: 0x000208EC File Offset: 0x0001EAEC
		public XSSFWorkbook() : base(XSSFWorkbook.newPackage())
		{
			this.OnWorkbookCreate();
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00020930 File Offset: 0x0001EB30
		public XSSFWorkbook(OPCPackage pkg) : base(pkg)
		{
			this.BeforeDocumentRead();
			base.Load(XSSFFactory.GetInstance());
			if (!this.workbook.IsSetBookViews())
			{
				CT_BookViews ct_BookViews = this.workbook.AddNewBookViews();
				CT_BookView ct_BookView = ct_BookViews.AddNewWorkbookView();
				ct_BookView.activeTab = 0U;
			}
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x000209A4 File Offset: 0x0001EBA4
		public XSSFWorkbook(Stream is1) : base(PackageHelper.Open(is1))
		{
			this.BeforeDocumentRead();
			base.Load(XSSFFactory.GetInstance());
			if (!this.workbook.IsSetBookViews())
			{
				CT_BookViews ct_BookViews = this.workbook.AddNewBookViews();
				CT_BookView ct_BookView = ct_BookViews.AddNewWorkbookView();
				ct_BookView.activeTab = 0U;
			}
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00020A1B File Offset: 0x0001EC1B
		public XSSFWorkbook(FileInfo file) : this(OPCPackage.Open(file))
		{
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00020A29 File Offset: 0x0001EC29
		public XSSFWorkbook(string path) : this(POIXMLDocument.OpenPackage(path))
		{
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00020A37 File Offset: 0x0001EC37
		protected void BeforeDocumentRead()
		{
			if (base.CorePart.ContentType.Equals(XSSFRelation.XLSB_BINARY_WORKBOOK.ContentType))
			{
				throw new XLSBUnsupportedException();
			}
			this.pivotTables = new List<XSSFPivotTable>();
			this.pivotCaches = new List<CT_PivotCache>();
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00020A74 File Offset: 0x0001EC74
		internal override void OnDocumentRead()
		{
			try
			{
				XmlDocument xmlDoc = POIXMLDocumentPart.ConvertStreamToXml(base.GetPackagePart().GetInputStream());
				this.doc = WorkbookDocument.Parse(xmlDoc, POIXMLDocumentPart.NamespaceManager);
				this.workbook = this.doc.Workbook;
				Dictionary<string, XSSFSheet> dictionary = new Dictionary<string, XSSFSheet>();
				Dictionary<string, ExternalLinksTable> dictionary2 = new Dictionary<string, ExternalLinksTable>();
				foreach (POIXMLDocumentPart poixmldocumentPart in base.GetRelations())
				{
					if (poixmldocumentPart is SharedStringsTable)
					{
						this.sharedStringSource = (SharedStringsTable)poixmldocumentPart;
					}
					else if (poixmldocumentPart is StylesTable)
					{
						this.stylesSource = (StylesTable)poixmldocumentPart;
					}
					else if (poixmldocumentPart is ThemesTable)
					{
						this.theme = (ThemesTable)poixmldocumentPart;
					}
					else if (poixmldocumentPart is CalculationChain)
					{
						this.calcChain = (CalculationChain)poixmldocumentPart;
					}
					else if (poixmldocumentPart is MapInfo)
					{
						this.mapInfo = (MapInfo)poixmldocumentPart;
					}
					else if (poixmldocumentPart is XSSFSheet)
					{
						dictionary.Add(poixmldocumentPart.GetPackageRelationship().Id, (XSSFSheet)poixmldocumentPart);
					}
					else if (poixmldocumentPart is ExternalLinksTable)
					{
						dictionary2.Add(poixmldocumentPart.GetPackageRelationship().Id, (ExternalLinksTable)poixmldocumentPart);
					}
				}
				bool flag = base.Package.GetPackageAccess() == PackageAccess.READ;
				if (this.stylesSource == null)
				{
					if (flag)
					{
						this.stylesSource = new StylesTable();
					}
					else
					{
						this.stylesSource = (StylesTable)base.CreateRelationship(XSSFRelation.STYLES, XSSFFactory.GetInstance());
					}
				}
				this.stylesSource.SetTheme(this.theme);
				if (this.sharedStringSource == null)
				{
					if (flag)
					{
						this.sharedStringSource = new SharedStringsTable();
					}
					else
					{
						this.sharedStringSource = (SharedStringsTable)base.CreateRelationship(XSSFRelation.SHARED_STRINGS, XSSFFactory.GetInstance());
					}
				}
				this.sheets = new List<XSSFSheet>(dictionary.Count);
				foreach (CT_Sheet ct_Sheet in this.workbook.sheets.sheet)
				{
					XSSFSheet xssfsheet = dictionary[ct_Sheet.id];
					if (xssfsheet == null)
					{
						XSSFWorkbook.logger.Log(5, string.Concat(new string[]
						{
							"Sheet with name ",
							ct_Sheet.name,
							" and r:id ",
							ct_Sheet.id,
							" was defined, but didn't exist in package, skipping"
						}));
					}
					else
					{
						xssfsheet.sheet = ct_Sheet;
						xssfsheet.OnDocumentRead();
						this.sheets.Add(xssfsheet);
					}
				}
				this.externalLinks = new List<ExternalLinksTable>(dictionary2.Count);
				if (this.workbook.IsSetExternalReferences())
				{
					foreach (CT_ExternalReference ct_ExternalReference in this.workbook.externalReferences.externalReference)
					{
						ExternalLinksTable externalLinksTable = null;
						if (dictionary2.ContainsKey(ct_ExternalReference.id))
						{
							externalLinksTable = dictionary2[ct_ExternalReference.id];
						}
						if (externalLinksTable == null)
						{
							XSSFWorkbook.logger.Log(5, "ExternalLinksTable with r:id " + ct_ExternalReference.id + " was defined, but didn't exist in package, skipping");
						}
						else
						{
							this.externalLinks.Add(externalLinksTable);
						}
					}
				}
				this.ReprocessNamedRanges();
			}
			catch (XmlException ex)
			{
				throw new POIXMLException(ex);
			}
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00020E2C File Offset: 0x0001F02C
		private void OnWorkbookCreate()
		{
			this.doc = new WorkbookDocument();
			this.workbook = this.doc.Workbook;
			CT_WorkbookPr ct_WorkbookPr = this.workbook.AddNewWorkbookPr();
			ct_WorkbookPr.date1904 = false;
			CT_BookViews ct_BookViews = this.workbook.AddNewBookViews();
			CT_BookView ct_BookView = ct_BookViews.AddNewWorkbookView();
			ct_BookView.activeTab = 0U;
			this.workbook.AddNewSheets();
			ExtendedProperties extendedProperties = base.GetProperties().ExtendedProperties;
			CT_ExtendedProperties underlyingProperties = extendedProperties.GetUnderlyingProperties();
			underlyingProperties.Application = POIXMLDocument.DOCUMENT_CREATOR;
			underlyingProperties.DocSecurity = 0;
			underlyingProperties.DocSecuritySpecified = true;
			underlyingProperties.ScaleCrop = false;
			underlyingProperties.ScaleCropSpecified = true;
			underlyingProperties.LinksUpToDate = false;
			underlyingProperties.LinksUpToDateSpecified = true;
			underlyingProperties.HyperlinksChanged = false;
			underlyingProperties.HyperlinksChangedSpecified = true;
			underlyingProperties.SharedDoc = false;
			underlyingProperties.SharedDocSpecified = true;
			this.sharedStringSource = (SharedStringsTable)base.CreateRelationship(XSSFRelation.SHARED_STRINGS, XSSFFactory.GetInstance());
			this.stylesSource = (StylesTable)base.CreateRelationship(XSSFRelation.STYLES, XSSFFactory.GetInstance());
			this.namedRanges = new List<XSSFName>();
			this.sheets = new List<XSSFSheet>();
			this.pivotTables = new List<XSSFPivotTable>();
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00020F58 File Offset: 0x0001F158
		protected static OPCPackage newPackage()
		{
			OPCPackage result;
			try
			{
				OPCPackage opcpackage = OPCPackage.Create(new MemoryStream());
				PackagePartName packagePartName = PackagingUriHelper.CreatePartName(XSSFRelation.WORKBOOK.DefaultFileName);
				opcpackage.AddRelationship(packagePartName, TargetMode.Internal, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument");
				opcpackage.CreatePart(packagePartName, XSSFRelation.WORKBOOK.ContentType);
				opcpackage.GetPackageProperties().SetCreatorProperty(POIXMLDocument.DOCUMENT_CREATOR);
				result = opcpackage;
			}
			catch (Exception ex)
			{
				throw new POIXMLException(ex);
			}
			return result;
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x00020FD0 File Offset: 0x0001F1D0
		public CT_Workbook GetCTWorkbook()
		{
			return this.workbook;
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00020FD8 File Offset: 0x0001F1D8
		public int AddPicture(byte[] pictureData, int format)
		{
			return this.AddPicture(pictureData, (PictureType)format);
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00020FE4 File Offset: 0x0001F1E4
		public int AddPicture(Stream picStream, int format)
		{
			int num = this.GetAllPictures().Count + 1;
			XSSFPictureData xssfpictureData = (XSSFPictureData)base.CreateRelationship(XSSFPictureData.RELATIONS[format], XSSFFactory.GetInstance(), num, true);
			Stream outputStream = xssfpictureData.GetPackagePart().GetOutputStream();
			IOUtils.Copy(picStream, outputStream);
			outputStream.Close();
			this.pictures.Add(xssfpictureData);
			return num - 1;
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00021048 File Offset: 0x0001F248
		public ISheet CloneSheet(int sheetNum)
		{
			this.ValidateSheetIndex(sheetNum);
			XSSFSheet xssfsheet = this.sheets[sheetNum];
			return xssfsheet.CopySheet(xssfsheet.SheetName);
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00021075 File Offset: 0x0001F275
		public ICellStyle CreateCellStyle()
		{
			return this.stylesSource.CreateCellStyle();
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00021082 File Offset: 0x0001F282
		public IDataFormat CreateDataFormat()
		{
			if (this.formatter == null)
			{
				this.formatter = new XSSFDataFormat(this.stylesSource);
			}
			return this.formatter;
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x000210A4 File Offset: 0x0001F2A4
		public IFont CreateFont()
		{
			XSSFFont xssffont = new XSSFFont();
			xssffont.RegisterTo(this.stylesSource);
			return xssffont;
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x000210C8 File Offset: 0x0001F2C8
		public IName CreateName()
		{
			XSSFName xssfname = new XSSFName(new CT_DefinedName
			{
				name = ""
			}, this);
			this.namedRanges.Add(xssfname);
			return xssfname;
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x000210FC File Offset: 0x0001F2FC
		public ISheet CreateSheet()
		{
			string text = "Sheet" + this.sheets.Count;
			int num = 0;
			while (this.GetSheet(text) != null)
			{
				text = "Sheet" + num;
				num++;
			}
			return this.CreateSheet(text);
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00021150 File Offset: 0x0001F350
		public ISheet CreateSheet(string sheetname)
		{
			if (sheetname == null)
			{
				throw new ArgumentException("sheetName must not be null");
			}
			if (this.ContainsSheet(sheetname, this.sheets.Count))
			{
				throw new ArgumentException("The workbook already contains a sheet of this name");
			}
			if (sheetname.Length > 31)
			{
				sheetname = sheetname.Substring(0, 31);
			}
			WorkbookUtil.ValidateSheetName(sheetname);
			CT_Sheet ct_Sheet = this.AddSheet(sheetname);
			int num = 1;
			foreach (XSSFSheet xssfsheet in this.sheets)
			{
				num = (int)Math.Max((long)((ulong)(xssfsheet.sheet.sheetId + 1U)), (long)num);
			}
			for (;;)
			{
				IL_99:
				foreach (XSSFSheet xssfsheet2 in this.sheets)
				{
					num = (int)Math.Max((long)((ulong)(xssfsheet2.sheet.sheetId + 1U)), (long)num);
				}
				string fileName = XSSFRelation.WORKSHEET.GetFileName(num);
				foreach (POIXMLDocumentPart poixmldocumentPart in base.GetRelations())
				{
					if (poixmldocumentPart.GetPackagePart() != null && fileName.Equals(poixmldocumentPart.GetPackagePart().PartName.Name))
					{
						num++;
						goto IL_99;
					}
				}
				break;
			}
			XSSFSheet xssfsheet3 = (XSSFSheet)base.CreateRelationship(XSSFRelation.WORKSHEET, XSSFFactory.GetInstance(), num);
			xssfsheet3.sheet = ct_Sheet;
			ct_Sheet.id = xssfsheet3.GetPackageRelationship().Id;
			ct_Sheet.sheetId = (uint)num;
			if (this.sheets.Count == 0)
			{
				xssfsheet3.IsSelected = true;
			}
			this.sheets.Add(xssfsheet3);
			return xssfsheet3;
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0002132C File Offset: 0x0001F52C
		protected XSSFDialogsheet CreateDialogsheet(string sheetname, CT_Dialogsheet dialogsheet)
		{
			ISheet sheet = this.CreateSheet(sheetname);
			return new XSSFDialogsheet((XSSFSheet)sheet);
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x0002134C File Offset: 0x0001F54C
		private CT_Sheet AddSheet(string sheetname)
		{
			CT_Sheet ct_Sheet = this.workbook.sheets.AddNewSheet();
			ct_Sheet.name = sheetname;
			return ct_Sheet;
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x00021374 File Offset: 0x0001F574
		public IFont FindFont(short boldWeight, short color, short fontHeight, string name, bool italic, bool strikeout, FontSuperScript typeOffset, FontUnderlineType underline)
		{
			return this.stylesSource.FindFont(boldWeight, color, fontHeight, name, italic, strikeout, typeOffset, underline);
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x00021399 File Offset: 0x0001F599
		public int ActiveSheetIndex
		{
			get
			{
				return (int)this.workbook.bookViews.GetWorkbookViewArray(0).activeTab;
			}
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x000213B4 File Offset: 0x0001F5B4
		public IList GetAllPictures()
		{
			if (this.pictures == null)
			{
				List<PackagePart> partsByName = base.Package.GetPartsByName(new Regex("/xl/media/.*?"));
				this.pictures = new List<XSSFPictureData>(partsByName.Count);
				foreach (PackagePart part in partsByName)
				{
					this.pictures.Add(new XSSFPictureData(part, null));
				}
			}
			return this.pictures;
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x00021444 File Offset: 0x0001F644
		public ICellStyle GetCellStyleAt(short idx)
		{
			return this.GetCellStyleAt((int)idx & 65535);
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x00021453 File Offset: 0x0001F653
		public XSSFCellStyle GetCellStyleAt(int idx)
		{
			return this.stylesSource.GetStyleAt(idx);
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x00021461 File Offset: 0x0001F661
		public IFont GetFontAt(short idx)
		{
			return this.stylesSource.GetFontAt((int)idx);
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x00021470 File Offset: 0x0001F670
		public IName GetName(string name)
		{
			int nameIndex = this.GetNameIndex(name);
			if (nameIndex < 0)
			{
				return null;
			}
			return this.namedRanges[nameIndex];
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x00021498 File Offset: 0x0001F698
		public IName GetNameAt(int nameIndex)
		{
			int count = this.namedRanges.Count;
			if (count < 1)
			{
				throw new InvalidOperationException("There are no defined names in this workbook");
			}
			if (nameIndex < 0 || nameIndex > count)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Specified name index ",
					nameIndex,
					" is outside the allowable range (0..",
					count - 1,
					")."
				}));
			}
			return this.namedRanges[nameIndex];
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x00021514 File Offset: 0x0001F714
		public int GetNameIndex(string name)
		{
			int num = 0;
			foreach (XSSFName xssfname in this.namedRanges)
			{
				if (xssfname.NameName.Equals(name))
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000878 RID: 2168 RVA: 0x0002157C File Offset: 0x0001F77C
		public short NumCellStyles
		{
			get
			{
				return (short)this.stylesSource.NumCellStyles;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x0002158A File Offset: 0x0001F78A
		public short NumberOfFonts
		{
			get
			{
				return (short)this.stylesSource.GetFonts().Count;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x0600087A RID: 2170 RVA: 0x0002159D File Offset: 0x0001F79D
		public int NumberOfNames
		{
			get
			{
				return this.namedRanges.Count;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x000215AA File Offset: 0x0001F7AA
		public int NumberOfSheets
		{
			get
			{
				return this.sheets.Count;
			}
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x000215B8 File Offset: 0x0001F7B8
		public string GetPrintArea(int sheetIndex)
		{
			XSSFName builtInName = this.GetBuiltInName(XSSFName.BUILTIN_PRINT_AREA, sheetIndex);
			if (builtInName == null)
			{
				return null;
			}
			return builtInName.RefersToFormula;
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x000215E0 File Offset: 0x0001F7E0
		public ISheet GetSheet(string name)
		{
			foreach (XSSFSheet xssfsheet in this.sheets)
			{
				if (name.Equals(xssfsheet.SheetName, StringComparison.InvariantCultureIgnoreCase))
				{
					return xssfsheet;
				}
			}
			return null;
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x00021644 File Offset: 0x0001F844
		public ISheet GetSheetAt(int index)
		{
			this.ValidateSheetIndex(index);
			return this.sheets[index];
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0002165C File Offset: 0x0001F85C
		public int GetSheetIndex(string name)
		{
			for (int i = 0; i < this.sheets.Count; i++)
			{
				XSSFSheet xssfsheet = this.sheets[i];
				if (name.Equals(xssfsheet.SheetName, StringComparison.InvariantCultureIgnoreCase))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x000216A0 File Offset: 0x0001F8A0
		public int GetSheetIndex(ISheet sheet)
		{
			int num = 0;
			foreach (XSSFSheet xssfsheet in this.sheets)
			{
				if (xssfsheet == sheet)
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00021700 File Offset: 0x0001F900
		public string GetSheetName(int sheetIx)
		{
			this.ValidateSheetIndex(sheetIx);
			return this.sheets[sheetIx].SheetName;
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0002171A File Offset: 0x0001F91A
		public IEnumerator GetEnumerator()
		{
			return this.sheets.GetEnumerator();
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0002172C File Offset: 0x0001F92C
		public bool IsMacroEnabled()
		{
			return base.GetPackagePart().ContentType.Equals(XSSFRelation.MACROS_WORKBOOK.ContentType);
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x00021748 File Offset: 0x0001F948
		public void RemoveName(int nameIndex)
		{
			this.namedRanges.RemoveAt(nameIndex);
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x00021758 File Offset: 0x0001F958
		public void RemoveName(string name)
		{
			for (int i = 0; i < this.namedRanges.Count; i++)
			{
				XSSFName xssfname = this.namedRanges[i];
				if (xssfname.NameName.Equals(name, StringComparison.InvariantCultureIgnoreCase))
				{
					this.RemoveName(i);
					return;
				}
			}
			throw new ArgumentException("Named range was not found: " + name);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x000217AF File Offset: 0x0001F9AF
		public void RemoveName(XSSFName name)
		{
			if (!this.namedRanges.Remove(name))
			{
				throw new ArgumentException("Name was not found: " + name);
			}
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x000217D0 File Offset: 0x0001F9D0
		public void RemovePrintArea(int sheetIndex)
		{
			int num = 0;
			foreach (XSSFName xssfname in this.namedRanges)
			{
				if (xssfname.NameName.Equals(XSSFName.BUILTIN_PRINT_AREA) && xssfname.SheetIndex == sheetIndex)
				{
					this.namedRanges.RemoveAt(num);
					break;
				}
				num++;
			}
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x0002184C File Offset: 0x0001FA4C
		public void RemoveSheetAt(int index)
		{
			this.ValidateSheetIndex(index);
			this.OnSheetDelete(index);
			XSSFSheet part = (XSSFSheet)this.GetSheetAt(index);
			base.RemoveRelation(part);
			this.sheets.RemoveAt(index);
			if (this.sheets.Count == 0)
			{
				return;
			}
			int num = index;
			if (num >= this.sheets.Count)
			{
				num = this.sheets.Count - 1;
			}
			int activeSheetIndex = this.ActiveSheetIndex;
			if (activeSheetIndex == index)
			{
				this.SetActiveSheet(num);
				return;
			}
			if (activeSheetIndex > index)
			{
				this.SetActiveSheet(activeSheetIndex - 1);
			}
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x000218D4 File Offset: 0x0001FAD4
		private void OnSheetDelete(int index)
		{
			this.workbook.sheets.RemoveSheet(index);
			if (this.calcChain != null)
			{
				base.RemoveRelation(this.calcChain);
				this.calcChain = null;
			}
			List<XSSFName> list = new List<XSSFName>();
			foreach (XSSFName xssfname in this.namedRanges)
			{
				CT_DefinedName ctname = xssfname.GetCTName();
				if (ctname.IsSetLocalSheetId())
				{
					if ((ulong)ctname.localSheetId == (ulong)((long)index))
					{
						list.Add(xssfname);
					}
					else if ((ulong)ctname.localSheetId > (ulong)((long)index))
					{
						ctname.localSheetId -= 1U;
						ctname.localSheetIdSpecified = true;
					}
				}
			}
			foreach (XSSFName item in list)
			{
				this.namedRanges.Remove(item);
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x000219DC File Offset: 0x0001FBDC
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x000219E4 File Offset: 0x0001FBE4
		public MissingCellPolicy MissingCellPolicy
		{
			get
			{
				return this._missingCellPolicy;
			}
			set
			{
				this._missingCellPolicy = value;
			}
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x000219F0 File Offset: 0x0001FBF0
		private void ValidateSheetIndex(int index)
		{
			int num = this.sheets.Count - 1;
			if (index < 0 || index > num)
			{
				string text = "(0.." + num + ")";
				if (num == -1)
				{
					text = "(no sheets)";
				}
				throw new ArgumentException(string.Concat(new object[]
				{
					"Sheet index (",
					index,
					") is out of range ",
					text
				}));
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x00021A64 File Offset: 0x0001FC64
		// (set) Token: 0x0600088E RID: 2190 RVA: 0x00021A8C File Offset: 0x0001FC8C
		public int FirstVisibleTab
		{
			get
			{
				CT_BookViews bookViews = this.workbook.bookViews;
				CT_BookView workbookViewArray = bookViews.GetWorkbookViewArray(0);
				return (int)workbookViewArray.firstSheet;
			}
			set
			{
				CT_BookViews bookViews = this.workbook.bookViews;
				CT_BookView workbookViewArray = bookViews.GetWorkbookViewArray(0);
				workbookViewArray.firstSheet = (uint)value;
			}
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00021AB4 File Offset: 0x0001FCB4
		public void SetPrintArea(int sheetIndex, string reference)
		{
			XSSFName xssfname = this.GetBuiltInName(XSSFName.BUILTIN_PRINT_AREA, sheetIndex);
			if (xssfname == null)
			{
				xssfname = this.CreateBuiltInName(XSSFName.BUILTIN_PRINT_AREA, sheetIndex);
			}
			string[] array = XSSFWorkbook.COMMA_PATTERN.Split(reference);
			StringBuilder stringBuilder = new StringBuilder(32);
			for (int i = 0; i < array.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(",");
				}
				SheetNameFormatter.AppendFormat(stringBuilder, this.GetSheetName(sheetIndex));
				stringBuilder.Append("!");
				stringBuilder.Append(array[i]);
			}
			xssfname.RefersToFormula = stringBuilder.ToString();
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00021B40 File Offset: 0x0001FD40
		public void SetPrintArea(int sheetIndex, int startColumn, int endColumn, int startRow, int endRow)
		{
			string referencePrintArea = XSSFWorkbook.GetReferencePrintArea(this.GetSheetName(sheetIndex), startColumn, endColumn, startRow, endRow);
			this.SetPrintArea(sheetIndex, referencePrintArea);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00021B68 File Offset: 0x0001FD68
		[Obsolete("use XSSFSheet#setRepeatingRows(CellRangeAddress) or XSSFSheet#setRepeatingColumns(CellRangeAddress)")]
		public void SetRepeatingRowsAndColumns(int sheetIndex, int startColumn, int endColumn, int startRow, int endRow)
		{
			XSSFSheet xssfsheet = (XSSFSheet)this.GetSheetAt(sheetIndex);
			CellRangeAddress repeatingRows = null;
			CellRangeAddress repeatingColumns = null;
			if (startRow != -1)
			{
				repeatingRows = new CellRangeAddress(startRow, endRow, -1, -1);
			}
			if (startColumn != -1)
			{
				repeatingColumns = new CellRangeAddress(-1, -1, startColumn, endColumn);
			}
			xssfsheet.RepeatingRows = repeatingRows;
			xssfsheet.RepeatingColumns = repeatingColumns;
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x00021BB4 File Offset: 0x0001FDB4
		private static string GetReferenceBuiltInRecord(string sheetName, int startC, int endC, int startR, int endR)
		{
			CellReference cellReference = new CellReference(sheetName, 0, startC, true, true);
			CellReference cellReference2 = new CellReference(sheetName, 0, endC, true, true);
			string text = SheetNameFormatter.Format(sheetName);
			string value;
			if (startC == -1 && endC == -1)
			{
				value = "";
			}
			else
			{
				value = string.Concat(new string[]
				{
					text,
					"!$",
					cellReference.CellRefParts[2],
					":$",
					cellReference2.CellRefParts[2]
				});
			}
			CellReference cellReference3 = new CellReference(sheetName, startR, 0, true, true);
			CellReference cellReference4 = new CellReference(sheetName, endR, 0, true, true);
			string text2 = "";
			if (startR == -1 && endR == -1)
			{
				text2 = "";
			}
			else if (!cellReference3.CellRefParts[1].Equals("0") && !cellReference4.CellRefParts[1].Equals("0"))
			{
				text2 = string.Concat(new string[]
				{
					text,
					"!$",
					cellReference3.CellRefParts[1],
					":$",
					cellReference4.CellRefParts[1]
				});
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(value);
			if (stringBuilder.Length > 0 && text2.Length > 0)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append(text2);
			return stringBuilder.ToString();
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x00021D0C File Offset: 0x0001FF0C
		private static string GetReferencePrintArea(string sheetName, int startC, int endC, int startR, int endR)
		{
			CellReference cellReference = new CellReference(sheetName, startR, startC, true, true);
			CellReference cellReference2 = new CellReference(sheetName, endR, endC, true, true);
			return string.Concat(new string[]
			{
				"$",
				cellReference.CellRefParts[2],
				"$",
				cellReference.CellRefParts[1],
				":$",
				cellReference2.CellRefParts[2],
				"$",
				cellReference2.CellRefParts[1]
			});
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x00021D8C File Offset: 0x0001FF8C
		public XSSFName GetBuiltInName(string builtInCode, int sheetNumber)
		{
			foreach (XSSFName xssfname in this.namedRanges)
			{
				if (xssfname.NameName.Equals(builtInCode, StringComparison.InvariantCultureIgnoreCase) && xssfname.SheetIndex == sheetNumber)
				{
					return xssfname;
				}
			}
			return null;
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x00021DF8 File Offset: 0x0001FFF8
		internal XSSFName CreateBuiltInName(string builtInName, int sheetNumber)
		{
			this.ValidateSheetIndex(sheetNumber);
			CT_DefinedNames ct_DefinedNames = (this.workbook.definedNames == null) ? this.workbook.AddNewDefinedNames() : this.workbook.definedNames;
			CT_DefinedName ct_DefinedName = ct_DefinedNames.AddNewDefinedName();
			ct_DefinedName.name = builtInName;
			ct_DefinedName.localSheetId = (uint)sheetNumber;
			ct_DefinedName.localSheetIdSpecified = true;
			XSSFName xssfname = new XSSFName(ct_DefinedName, this);
			foreach (XSSFName xssfname2 in this.namedRanges)
			{
				if (xssfname2.Equals(xssfname))
				{
					throw new POIXMLException(string.Concat(new object[]
					{
						"Builtin (",
						builtInName,
						") already exists for sheet (",
						sheetNumber,
						")"
					}));
				}
			}
			this.namedRanges.Add(xssfname);
			return xssfname;
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x00021EEC File Offset: 0x000200EC
		public void SetSelectedTab(int index)
		{
			for (int i = 0; i < this.sheets.Count; i++)
			{
				XSSFSheet xssfsheet = this.sheets[i];
				xssfsheet.IsSelected = (i == index);
			}
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00021F28 File Offset: 0x00020128
		public void SetSheetName(int sheetIndex, string sheetname)
		{
			this.ValidateSheetIndex(sheetIndex);
			string sheetName = this.GetSheetName(sheetIndex);
			if (sheetname != null && sheetname.Length > 31)
			{
				sheetname = sheetname.Substring(0, 31);
			}
			WorkbookUtil.ValidateSheetName(sheetname);
			if (sheetname.Equals(sheetName))
			{
				return;
			}
			if (this.ContainsSheet(sheetname, sheetIndex))
			{
				throw new ArgumentException("The workbook already contains a sheet of this name");
			}
			XSSFFormulaUtils xssfformulaUtils = new XSSFFormulaUtils(this);
			xssfformulaUtils.UpdateSheetName(sheetIndex, sheetName, sheetname);
			this.workbook.sheets.GetSheetArray(sheetIndex).name = sheetname;
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x00021FA8 File Offset: 0x000201A8
		public void SetSheetOrder(string sheetname, int pos)
		{
			int sheetIndex = this.GetSheetIndex(sheetname);
			XSSFSheet item = this.sheets[sheetIndex];
			this.sheets.RemoveAt(sheetIndex);
			this.sheets.Insert(pos, item);
			CT_Sheets ct_Sheets = this.workbook.sheets;
			CT_Sheet sheet = ct_Sheets.GetSheetArray(sheetIndex).Copy();
			this.workbook.sheets.RemoveSheet(sheetIndex);
			CT_Sheet ct_Sheet = ct_Sheets.InsertNewSheet(pos);
			ct_Sheet.Set(sheet);
			List<CT_Sheet> sheet2 = ct_Sheets.sheet;
			for (int i = 0; i < this.sheets.Count; i++)
			{
				this.sheets[i].sheet = sheet2[i];
			}
			int activeSheetIndex = this.ActiveSheetIndex;
			if (activeSheetIndex == sheetIndex)
			{
				this.SetActiveSheet(pos);
				return;
			}
			if (activeSheetIndex >= sheetIndex || activeSheetIndex >= pos)
			{
				if (activeSheetIndex > sheetIndex && activeSheetIndex > pos)
				{
					return;
				}
				if (pos > sheetIndex)
				{
					this.SetActiveSheet(activeSheetIndex - 1);
					return;
				}
				this.SetActiveSheet(activeSheetIndex + 1);
			}
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x000220A0 File Offset: 0x000202A0
		private void SaveNamedRanges()
		{
			if (this.namedRanges.Count > 0)
			{
				CT_DefinedNames ct_DefinedNames = new CT_DefinedNames();
				List<CT_DefinedName> list = new List<CT_DefinedName>(this.namedRanges.Count);
				foreach (XSSFName xssfname in this.namedRanges)
				{
					list.Add(xssfname.GetCTName());
				}
				ct_DefinedNames.SetDefinedNameArray(list);
				if (this.workbook.IsSetDefinedNames())
				{
					this.workbook.unsetDefinedNames();
				}
				this.workbook.SetDefinedNames(ct_DefinedNames);
				this.ReprocessNamedRanges();
				return;
			}
			if (this.workbook.IsSetDefinedNames())
			{
				this.workbook.unsetDefinedNames();
			}
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x0002216C File Offset: 0x0002036C
		private void ReprocessNamedRanges()
		{
			this.namedRanges = new List<XSSFName>();
			if (this.workbook.IsSetDefinedNames())
			{
				foreach (CT_DefinedName name in this.workbook.definedNames.definedName)
				{
					this.namedRanges.Add(new XSSFName(name, this));
				}
			}
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x000221EC File Offset: 0x000203EC
		private void SaveCalculationChain()
		{
			if (this.calcChain != null && this.calcChain.GetCTCalcChain().SizeOfCArray() == 0)
			{
				base.RemoveRelation(this.calcChain);
				this.calcChain = null;
			}
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00022228 File Offset: 0x00020428
		protected internal override void Commit()
		{
			this.SaveNamedRanges();
			this.SaveCalculationChain();
			PackagePart packagePart = base.GetPackagePart();
			this.doc.Save(packagePart.GetOutputStream());
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00022259 File Offset: 0x00020459
		public SharedStringsTable GetSharedStringSource()
		{
			return this.sharedStringSource;
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00022261 File Offset: 0x00020461
		public StylesTable GetStylesSource()
		{
			return this.stylesSource;
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00022269 File Offset: 0x00020469
		public ThemesTable GetTheme()
		{
			return this.theme;
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00022271 File Offset: 0x00020471
		public ICreationHelper GetCreationHelper()
		{
			if (this._creationHelper == null)
			{
				this._creationHelper = new XSSFCreationHelper(this);
			}
			return this._creationHelper;
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x00022290 File Offset: 0x00020490
		private bool ContainsSheet(string name, int excludeSheetIdx)
		{
			List<CT_Sheet> sheet = this.workbook.sheets.sheet;
			if (name.Length > XSSFWorkbook.Max_SENSITIVE_SHEET_NAME_LEN)
			{
				name = name.Substring(0, XSSFWorkbook.Max_SENSITIVE_SHEET_NAME_LEN);
			}
			for (int i = 0; i < sheet.Count; i++)
			{
				string text = sheet[i].name;
				if (text.Length > XSSFWorkbook.Max_SENSITIVE_SHEET_NAME_LEN)
				{
					text = text.Substring(0, XSSFWorkbook.Max_SENSITIVE_SHEET_NAME_LEN);
				}
				if (excludeSheetIdx != i && name.Equals(text, StringComparison.InvariantCultureIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00022314 File Offset: 0x00020514
		internal bool IsDate1904()
		{
			CT_WorkbookPr workbookPr = this.workbook.workbookPr;
			return workbookPr.date1904Specified && workbookPr.date1904;
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00022340 File Offset: 0x00020540
		public override List<PackagePart> GetAllEmbedds()
		{
			List<PackagePart> list = new List<PackagePart>();
			foreach (XSSFSheet xssfsheet in this.sheets)
			{
				foreach (PackageRelationship rel in xssfsheet.GetPackagePart().GetRelationshipsByType(XSSFRelation.OLEEMBEDDINGS.Relation))
				{
					list.Add(xssfsheet.GetPackagePart().GetRelatedPart(rel));
				}
				foreach (PackageRelationship rel2 in xssfsheet.GetPackagePart().GetRelationshipsByType(XSSFRelation.PACKEMBEDDINGS.Relation))
				{
					list.Add(xssfsheet.GetPackagePart().GetRelatedPart(rel2));
				}
			}
			return list;
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x00022450 File Offset: 0x00020650
		// (set) Token: 0x060008A5 RID: 2213 RVA: 0x00022457 File Offset: 0x00020657
		public bool IsHidden
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00022460 File Offset: 0x00020660
		public bool IsSheetHidden(int sheetIx)
		{
			this.ValidateSheetIndex(sheetIx);
			CT_Sheet sheet = this.sheets[sheetIx].sheet;
			return sheet.state == ST_SheetState.hidden;
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x00022490 File Offset: 0x00020690
		public bool IsSheetVeryHidden(int sheetIx)
		{
			this.ValidateSheetIndex(sheetIx);
			CT_Sheet sheet = this.sheets[sheetIx].sheet;
			return sheet.state == ST_SheetState.veryHidden;
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x000224BF File Offset: 0x000206BF
		public void SetSheetHidden(int sheetIx, bool hidden)
		{
			this.SetSheetHidden(sheetIx, hidden ? 1 : 0);
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x000224D0 File Offset: 0x000206D0
		public void SetSheetHidden(int sheetIx, SheetState state)
		{
			this.ValidateSheetIndex(sheetIx);
			WorkbookUtil.ValidateSheetState(state);
			CT_Sheet sheet = this.sheets[sheetIx].sheet;
			sheet.state = state;
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00022503 File Offset: 0x00020703
		public void SetSheetHidden(int sheetIx, int hidden)
		{
			this.ValidateSheetIndex(sheetIx);
			this.SetSheetHidden(sheetIx, hidden);
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00022514 File Offset: 0x00020714
		internal void OnDeleteFormula(XSSFCell cell)
		{
			if (this.calcChain != null)
			{
				int sheetId = (int)((XSSFSheet)cell.Sheet).sheet.sheetId;
				this.calcChain.RemoveItem(sheetId, cell.GetReference());
			}
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00022551 File Offset: 0x00020751
		public CalculationChain GetCalculationChain()
		{
			return this.calcChain;
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x00022559 File Offset: 0x00020759
		public List<ExternalLinksTable> ExternalLinksTable
		{
			get
			{
				return this.externalLinks;
			}
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00022561 File Offset: 0x00020761
		public List<XSSFMap> GetCustomXMLMappings()
		{
			if (this.mapInfo != null)
			{
				return this.mapInfo.GetAllXSSFMaps();
			}
			return new List<XSSFMap>();
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x0002257C File Offset: 0x0002077C
		public MapInfo GetMapInfo()
		{
			return this.mapInfo;
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x00022584 File Offset: 0x00020784
		public int LinkExternalWorkbook(string name, IWorkbook workbook)
		{
			throw new RuntimeException("Not Implemented - see bug #57184");
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x00022590 File Offset: 0x00020790
		public bool IsStructureLocked()
		{
			return this.WorkbookProtectionPresent() && this.workbook.workbookProtection.lockStructure;
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x000225AC File Offset: 0x000207AC
		public bool IsWindowsLocked()
		{
			return this.WorkbookProtectionPresent() && this.workbook.workbookProtection.lockWindows;
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x000225C8 File Offset: 0x000207C8
		public bool IsRevisionLocked()
		{
			return this.WorkbookProtectionPresent() && this.workbook.workbookProtection.lockRevision;
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x000225E4 File Offset: 0x000207E4
		public void LockStructure()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.workbook.workbookProtection.lockStructure = true;
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x000225FD File Offset: 0x000207FD
		public void UnlockStructure()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.workbook.workbookProtection.lockStructure = false;
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00022616 File Offset: 0x00020816
		public void LockWindows()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.workbook.workbookProtection.lockWindows = true;
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0002262F File Offset: 0x0002082F
		public void UnlockWindows()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.workbook.workbookProtection.lockWindows = false;
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00022648 File Offset: 0x00020848
		public void LockRevision()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.workbook.workbookProtection.lockRevision = true;
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00022661 File Offset: 0x00020861
		public void UnlockRevision()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.workbook.workbookProtection.lockRevision = false;
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x0002267A File Offset: 0x0002087A
		private bool WorkbookProtectionPresent()
		{
			return this.workbook.workbookProtection != null;
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x0002268D File Offset: 0x0002088D
		private void CreateProtectionFieldIfNotPresent()
		{
			if (this.workbook.workbookProtection == null)
			{
				this.workbook.workbookProtection = new CT_WorkbookProtection();
			}
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x000226AC File Offset: 0x000208AC
		internal UDFFinder GetUDFFinder()
		{
			return this._udfFinder;
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x000226B4 File Offset: 0x000208B4
		public void AddToolPack(UDFFinder toopack)
		{
			this._udfFinder.Add(toopack);
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x000226C4 File Offset: 0x000208C4
		public void SetForceFormulaRecalculation(bool value)
		{
			CT_Workbook ctworkbook = this.GetCTWorkbook();
			CT_CalcPr ct_CalcPr = ctworkbook.IsSetCalcPr() ? ctworkbook.calcPr : ctworkbook.AddNewCalcPr();
			ct_CalcPr.calcId = 0U;
			if (value && ct_CalcPr.calcMode == ST_CalcMode.manual)
			{
				ct_CalcPr.calcMode = ST_CalcMode.auto;
			}
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00022708 File Offset: 0x00020908
		public bool GetForceFormulaRecalculation()
		{
			CT_Workbook ctworkbook = this.GetCTWorkbook();
			CT_CalcPr calcPr = ctworkbook.calcPr;
			return calcPr != null && calcPr.calcId != 0U;
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00022734 File Offset: 0x00020934
		public void SetActiveSheet(int sheetIndex)
		{
			this.ValidateSheetIndex(sheetIndex);
			foreach (CT_BookView ct_BookView in this.workbook.bookViews.workbookView)
			{
				ct_BookView.activeTab = (uint)sheetIndex;
			}
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x00022798 File Offset: 0x00020998
		protected internal CT_PivotCache AddPivotCache(string rId)
		{
			CT_Workbook ctworkbook = this.GetCTWorkbook();
			CT_PivotCaches ct_PivotCaches;
			if (ctworkbook.IsSetPivotCaches())
			{
				ct_PivotCaches = ctworkbook.pivotCaches;
			}
			else
			{
				ct_PivotCaches = ctworkbook.AddNewPivotCaches();
			}
			CT_PivotCache ct_PivotCache = ct_PivotCaches.AddNewPivotCache();
			int cacheId = this.PivotTables.Count + 1;
			ct_PivotCache.cacheId = (uint)cacheId;
			ct_PivotCache.id = rId;
			if (this.pivotCaches == null)
			{
				this.pivotCaches = new List<CT_PivotCache>();
			}
			this.pivotCaches.Add(ct_PivotCache);
			return ct_PivotCache;
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060008C2 RID: 2242 RVA: 0x00022807 File Offset: 0x00020A07
		// (set) Token: 0x060008C3 RID: 2243 RVA: 0x0002280F File Offset: 0x00020A0F
		public List<XSSFPivotTable> PivotTables
		{
			get
			{
				return this.pivotTables;
			}
			set
			{
				this.pivotTables = value;
			}
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00022818 File Offset: 0x00020A18
		public int AddPicture(byte[] pictureData, PictureType format)
		{
			int num = this.GetAllPictures().Count + 1;
			XSSFPictureData xssfpictureData = (XSSFPictureData)base.CreateRelationship(XSSFPictureData.RELATIONS[(int)format], XSSFFactory.GetInstance(), num, true);
			try
			{
				Stream outputStream = xssfpictureData.GetPackagePart().GetOutputStream();
				outputStream.Write(pictureData, 0, pictureData.Length);
				outputStream.Close();
			}
			catch (IOException ex)
			{
				throw new POIXMLException(ex);
			}
			this.pictures.Add(xssfpictureData);
			return num - 1;
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00022898 File Offset: 0x00020A98
		public int IndexOf(ISheet item)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0002289F File Offset: 0x00020A9F
		public void Insert(int index, ISheet item)
		{
			this.sheets.Insert(index, (XSSFSheet)item);
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x000228B3 File Offset: 0x00020AB3
		public void RemoveAt(int index)
		{
			this.RemoveSheetAt(index);
		}

		// Token: 0x1700020E RID: 526
		public ISheet this[int index]
		{
			get
			{
				return this.GetSheetAt(index);
			}
			set
			{
				if (this.sheets[index] != null)
				{
					this.sheets[index] = (XSSFSheet)value;
					return;
				}
				this.sheets.Insert(index, (XSSFSheet)value);
			}
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x000228FA File Offset: 0x00020AFA
		public void Add(ISheet item)
		{
			this.sheets.Add((XSSFSheet)item);
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0002290D File Offset: 0x00020B0D
		public void Clear()
		{
			this.sheets.Clear();
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0002291A File Offset: 0x00020B1A
		public bool Contains(ISheet item)
		{
			return this.sheets.Contains(item as XSSFSheet);
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0002292D File Offset: 0x00020B2D
		public void CopyTo(ISheet[] array, int arrayIndex)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x00022934 File Offset: 0x00020B34
		public int Count
		{
			get
			{
				return this.NumberOfSheets;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x0002293C File Offset: 0x00020B3C
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x0002293F File Offset: 0x00020B3F
		public bool Remove(ISheet item)
		{
			return this.sheets.Remove((XSSFSheet)item);
		}

		// Token: 0x040001DC RID: 476
		private static Regex COMMA_PATTERN = new Regex(",");

		// Token: 0x040001DD RID: 477
		public static float DEFAULT_CHARACTER_WIDTH = 7.0017f;

		// Token: 0x040001DE RID: 478
		private static int Max_SENSITIVE_SHEET_NAME_LEN = 31;

		// Token: 0x040001DF RID: 479
		public static int PICTURE_TYPE_EMF = 2;

		// Token: 0x040001E0 RID: 480
		public static int PICTURE_TYPE_WMF = 3;

		// Token: 0x040001E1 RID: 481
		public static int PICTURE_TYPE_PICT = 4;

		// Token: 0x040001E2 RID: 482
		public static int PICTURE_TYPE_JPEG = 5;

		// Token: 0x040001E3 RID: 483
		public static int PICTURE_TYPE_PNG = 6;

		// Token: 0x040001E4 RID: 484
		public static int PICTURE_TYPE_DIB = 7;

		// Token: 0x040001E5 RID: 485
		public static int PICTURE_TYPE_GIF = 8;

		// Token: 0x040001E6 RID: 486
		public static int PICTURE_TYPE_TIFF = 9;

		// Token: 0x040001E7 RID: 487
		public static int PICTURE_TYPE_EPS = 10;

		// Token: 0x040001E8 RID: 488
		public static int PICTURE_TYPE_BMP = 11;

		// Token: 0x040001E9 RID: 489
		public static int PICTURE_TYPE_WPG = 12;

		// Token: 0x040001EA RID: 490
		private CT_Workbook workbook;

		// Token: 0x040001EB RID: 491
		private List<XSSFSheet> sheets;

		// Token: 0x040001EC RID: 492
		private List<XSSFName> namedRanges;

		// Token: 0x040001ED RID: 493
		private SharedStringsTable sharedStringSource;

		// Token: 0x040001EE RID: 494
		private StylesTable stylesSource;

		// Token: 0x040001EF RID: 495
		private ThemesTable theme;

		// Token: 0x040001F0 RID: 496
		private IndexedUDFFinder _udfFinder = new IndexedUDFFinder(new UDFFinder[]
		{
			UDFFinder.DEFAULT
		});

		// Token: 0x040001F1 RID: 497
		private CalculationChain calcChain;

		// Token: 0x040001F2 RID: 498
		private List<ExternalLinksTable> externalLinks;

		// Token: 0x040001F3 RID: 499
		private MapInfo mapInfo;

		// Token: 0x040001F4 RID: 500
		private XSSFDataFormat formatter;

		// Token: 0x040001F5 RID: 501
		private MissingCellPolicy _missingCellPolicy = MissingCellPolicy.RETURN_NULL_AND_BLANK;

		// Token: 0x040001F6 RID: 502
		private List<XSSFPictureData> pictures;

		// Token: 0x040001F7 RID: 503
		private static POILogger logger = POILogFactory.GetLogger(typeof(XSSFWorkbook));

		// Token: 0x040001F8 RID: 504
		private XSSFCreationHelper _creationHelper;

		// Token: 0x040001F9 RID: 505
		private List<XSSFPivotTable> pivotTables;

		// Token: 0x040001FA RID: 506
		private List<CT_PivotCache> pivotCaches;

		// Token: 0x040001FB RID: 507
		private WorkbookDocument doc;
	}
}
