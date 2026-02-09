using System;
using System.Collections.Generic;
using System.IO;
using NPOI.OpenXml4Net.OPC;
using NPOI.Util;
using NPOI.XSSF.Model;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000077 RID: 119
	public class XSSFRelation : POIXMLRelation
	{
		// Token: 0x06000757 RID: 1879 RVA: 0x0001B1E4 File Offset: 0x000193E4
		private XSSFRelation(string type, string rel, string defaultName, Type cls) : base(type, rel, defaultName, cls)
		{
			if (cls != null && !XSSFRelation._table.ContainsKey(rel))
			{
				XSSFRelation._table.Add(rel, this);
			}
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0001B214 File Offset: 0x00019414
		public Stream GetContents(PackagePart corePart)
		{
			PackageRelationshipCollection relationshipsByType = corePart.GetRelationshipsByType(this._relation);
			IEnumerator<PackageRelationship> enumerator = relationshipsByType.GetEnumerator();
			if (enumerator.MoveNext())
			{
				PackageRelationship packageRelationship = enumerator.Current;
				PackagePartName partName = PackagingUriHelper.CreatePartName(packageRelationship.TargetUri);
				PackagePart part = corePart.Package.GetPart(partName);
				return part.GetInputStream();
			}
			XSSFRelation.log.Log(5, "No part " + this._defaultName + " found");
			return null;
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x0001B287 File Offset: 0x00019487
		public static XSSFRelation GetInstance(string rel)
		{
			if (XSSFRelation._table.ContainsKey(rel))
			{
				return XSSFRelation._table[rel];
			}
			return null;
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x0001B2A3 File Offset: 0x000194A3
		public static void RemoveRelation(XSSFRelation relation)
		{
			if (XSSFRelation._table.ContainsKey(relation._relation))
			{
				XSSFRelation._table.Remove(relation._relation);
			}
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0001B2C8 File Offset: 0x000194C8
		internal static void AddRelation(XSSFRelation relation)
		{
			if (relation._type != null && !XSSFRelation._table.ContainsKey(relation._relation))
			{
				XSSFRelation._table.Add(relation._relation, relation);
			}
		}

		// Token: 0x04000190 RID: 400
		private static POILogger log = POILogFactory.GetLogger(typeof(XSSFRelation));

		// Token: 0x04000191 RID: 401
		protected static Dictionary<string, XSSFRelation> _table = new Dictionary<string, XSSFRelation>();

		// Token: 0x04000192 RID: 402
		public static XSSFRelation WORKBOOK = new XSSFRelation("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/workbook", "/xl/workbook.xml", null);

		// Token: 0x04000193 RID: 403
		public static XSSFRelation MACROS_WORKBOOK = new XSSFRelation("application/vnd.ms-excel.sheet.macroEnabled.main+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument", "/xl/workbook.xml", null);

		// Token: 0x04000194 RID: 404
		public static XSSFRelation TEMPLATE_WORKBOOK = new XSSFRelation("application/vnd.openxmlformats-officedocument.spreadsheetml.template.main+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument", "/xl/workbook.xml", null);

		// Token: 0x04000195 RID: 405
		public static XSSFRelation MACRO_TEMPLATE_WORKBOOK = new XSSFRelation("application/vnd.ms-excel.template.macroEnabled.main+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument", "/xl/workbook.xml", null);

		// Token: 0x04000196 RID: 406
		public static XSSFRelation MACRO_ADDIN_WORKBOOK = new XSSFRelation("application/vnd.ms-excel.Addin.macroEnabled.main+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument", "/xl/workbook.xml", null);

		// Token: 0x04000197 RID: 407
		public static XSSFRelation XLSB_BINARY_WORKBOOK = new XSSFRelation("application/vnd.ms-excel.sheet.binary.macroEnabled.main", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument", "/xl/workbook.bin", null);

		// Token: 0x04000198 RID: 408
		public static XSSFRelation WORKSHEET = new XSSFRelation("application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet", "/xl/worksheets/sheet#.xml", typeof(XSSFSheet));

		// Token: 0x04000199 RID: 409
		public static XSSFRelation CHARTSHEET = new XSSFRelation("application/vnd.openxmlformats-officedocument.spreadsheetml.chartsheet+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/chartsheet", "/xl/chartsheets/sheet#.xml", typeof(XSSFChartSheet));

		// Token: 0x0400019A RID: 410
		public static XSSFRelation SHARED_STRINGS = new XSSFRelation("application/vnd.openxmlformats-officedocument.spreadsheetml.sharedStrings+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/sharedStrings", "/xl/sharedStrings.xml", typeof(SharedStringsTable));

		// Token: 0x0400019B RID: 411
		public static XSSFRelation STYLES = new XSSFRelation("application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles", "/xl/styles.xml", typeof(StylesTable));

		// Token: 0x0400019C RID: 412
		public static XSSFRelation DRAWINGS = new XSSFRelation("application/vnd.openxmlformats-officedocument.drawing+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/drawing", "/xl/drawings/drawing#.xml", typeof(XSSFDrawing));

		// Token: 0x0400019D RID: 413
		public static XSSFRelation VML_DRAWINGS = new XSSFRelation("application/vnd.openxmlformats-officedocument.vmlDrawing", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/vmlDrawing", "/xl/drawings/vmlDrawing#.vml", typeof(XSSFVMLDrawing));

		// Token: 0x0400019E RID: 414
		public static XSSFRelation CHART = new XSSFRelation("application/vnd.openxmlformats-officedocument.drawingml.chart+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/chart", "/xl/charts/chart#.xml", typeof(XSSFChart));

		// Token: 0x0400019F RID: 415
		public static XSSFRelation CUSTOM_XML_MAPPINGS = new XSSFRelation("application/xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/xmlMaps", "/xl/xmlMaps.xml", typeof(MapInfo));

		// Token: 0x040001A0 RID: 416
		public static XSSFRelation SINGLE_XML_CELLS = new XSSFRelation("application/vnd.openxmlformats-officedocument.spreadsheetml.tableSingleCells+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/tableSingleCells", "/xl/tables/tableSingleCells#.xml", typeof(SingleXmlCells));

		// Token: 0x040001A1 RID: 417
		public static XSSFRelation TABLE = new XSSFRelation("application/vnd.openxmlformats-officedocument.spreadsheetml.table+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/table", "/xl/tables/table#.xml", typeof(XSSFTable));

		// Token: 0x040001A2 RID: 418
		public static XSSFRelation IMAGES = new XSSFRelation(null, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", null, typeof(XSSFPictureData));

		// Token: 0x040001A3 RID: 419
		public static XSSFRelation IMAGE_EMF = new XSSFRelation("image/x-emf", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/xl/media/image#.emf", typeof(XSSFPictureData));

		// Token: 0x040001A4 RID: 420
		public static XSSFRelation IMAGE_WMF = new XSSFRelation("image/x-wmf", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/xl/media/image#.wmf", typeof(XSSFPictureData));

		// Token: 0x040001A5 RID: 421
		public static XSSFRelation IMAGE_PICT = new XSSFRelation("image/pict", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/xl/media/image#.pict", typeof(XSSFPictureData));

		// Token: 0x040001A6 RID: 422
		public static XSSFRelation IMAGE_JPEG = new XSSFRelation("image/jpeg", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/xl/media/image#.jpeg", typeof(XSSFPictureData));

		// Token: 0x040001A7 RID: 423
		public static XSSFRelation IMAGE_PNG = new XSSFRelation("image/png", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/xl/media/image#.png", typeof(XSSFPictureData));

		// Token: 0x040001A8 RID: 424
		public static XSSFRelation IMAGE_DIB = new XSSFRelation("image/dib", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/xl/media/image#.dib", typeof(XSSFPictureData));

		// Token: 0x040001A9 RID: 425
		public static XSSFRelation IMAGE_GIF = new XSSFRelation("image/gif", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/xl/media/image#.gif", typeof(XSSFPictureData));

		// Token: 0x040001AA RID: 426
		public static XSSFRelation IMAGE_TIFF = new XSSFRelation("image/tiff", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/xl/media/image#.tiff", typeof(XSSFPictureData));

		// Token: 0x040001AB RID: 427
		public static XSSFRelation IMAGE_EPS = new XSSFRelation("image/x-eps", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/xl/media/image#.eps", typeof(XSSFPictureData));

		// Token: 0x040001AC RID: 428
		public static XSSFRelation IMAGE_BMP = new XSSFRelation("image/x-ms-bmp", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/xl/media/image#.bmp", typeof(XSSFPictureData));

		// Token: 0x040001AD RID: 429
		public static XSSFRelation IMAGE_WPG = new XSSFRelation("image/x-wpg", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/xl/media/image#.wpg", typeof(XSSFPictureData));

		// Token: 0x040001AE RID: 430
		public static XSSFRelation SHEET_COMMENTS = new XSSFRelation("application/vnd.openxmlformats-officedocument.spreadsheetml.comments+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/comments", "/xl/comments#.xml", typeof(CommentsTable));

		// Token: 0x040001AF RID: 431
		public static XSSFRelation SHEET_HYPERLINKS = new XSSFRelation(null, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/hyperlink", null, null);

		// Token: 0x040001B0 RID: 432
		public static XSSFRelation OLEEMBEDDINGS = new XSSFRelation(null, POIXMLDocument.OLE_OBJECT_REL_TYPE, null, null);

		// Token: 0x040001B1 RID: 433
		public static XSSFRelation PACKEMBEDDINGS = new XSSFRelation(null, POIXMLDocument.PACK_OBJECT_REL_TYPE, null, null);

		// Token: 0x040001B2 RID: 434
		public static XSSFRelation VBA_MACROS = new XSSFRelation("application/vnd.ms-office.vbaProject", "http://schemas.microsoft.com/office/2006/relationships/vbaProject", "/xl/vbaProject.bin", null);

		// Token: 0x040001B3 RID: 435
		public static XSSFRelation ACTIVEX_CONTROLS = new XSSFRelation("application/vnd.ms-office.activeX+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/control", "/xl/activeX/activeX#.xml", null);

		// Token: 0x040001B4 RID: 436
		public static XSSFRelation ACTIVEX_BINS = new XSSFRelation("application/vnd.ms-office.activeX", "http://schemas.microsoft.com/office/2006/relationships/activeXControlBinary", "/xl/activeX/activeX#.bin", null);

		// Token: 0x040001B5 RID: 437
		public static XSSFRelation THEME = new XSSFRelation("application/vnd.openxmlformats-officedocument.theme+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme", "/xl/theme/theme#.xml", typeof(ThemesTable));

		// Token: 0x040001B6 RID: 438
		public static XSSFRelation CALC_CHAIN = new XSSFRelation("application/vnd.openxmlformats-officedocument.spreadsheetml.calcChain+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/calcChain", "/xl/calcChain.xml", typeof(CalculationChain));

		// Token: 0x040001B7 RID: 439
		public static XSSFRelation EXTERNAL_LINKS = new XSSFRelation("application/vnd.openxmlformats-officedocument.spreadsheetml.externalLink+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/externalLink", "/xl/externalLinks/externalLink#.xmll", typeof(ExternalLinksTable));

		// Token: 0x040001B8 RID: 440
		public static XSSFRelation PRINTER_SETTINGS = new XSSFRelation("application/vnd.openxmlformats-officedocument.spreadsheetml.printerSettings", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/printerSettings", "/xl/printerSettings/printerSettings#.bin", null);

		// Token: 0x040001B9 RID: 441
		public static XSSFRelation PIVOT_TABLE = new XSSFRelation("application/vnd.openxmlformats-officedocument.spreadsheetml.pivotTable+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/pivotTable", "/xl/pivotTables/pivotTable#.xml", typeof(XSSFPivotTable));

		// Token: 0x040001BA RID: 442
		public static XSSFRelation PIVOT_CACHE_DEFINITION = new XSSFRelation("application/vnd.openxmlformats-officedocument.spreadsheetml.pivotCacheDefinition+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/pivotCacheDefinition", "/xl/pivotCache/pivotCacheDefinition#.xml", typeof(XSSFPivotCacheDefinition));

		// Token: 0x040001BB RID: 443
		public static XSSFRelation PIVOT_CACHE_RECORDS = new XSSFRelation("application/vnd.openxmlformats-officedocument.spreadsheetml.pivotCacheRecords+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/pivotCacheRecords", "/xl/pivotCache/pivotCacheRecords#.xml", typeof(XSSFPivotCacheRecords));
	}
}
