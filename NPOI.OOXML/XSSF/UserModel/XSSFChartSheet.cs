using System;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200004A RID: 74
	public class XSSFChartSheet : XSSFSheet
	{
		// Token: 0x06000471 RID: 1137 RVA: 0x000145D1 File Offset: 0x000127D1
		protected XSSFChartSheet(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x000145DC File Offset: 0x000127DC
		internal override void Read(Stream is1)
		{
			base.Read(new MemoryStream(XSSFChartSheet.BLANK_WORKSHEET));
			try
			{
				XmlDocument xmldoc = POIXMLDocumentPart.ConvertStreamToXml(is1);
				this.chartsheet = ChartsheetDocument.Parse(xmldoc, POIXMLDocumentPart.NamespaceManager).GetChartsheet();
			}
			catch (XmlException ex)
			{
				throw new POIXMLException(ex);
			}
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00014630 File Offset: 0x00012830
		public CT_Chartsheet GetCTChartsheet()
		{
			return this.chartsheet;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00014638 File Offset: 0x00012838
		protected override CT_Drawing GetCTDrawing()
		{
			return this.chartsheet.drawing;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00014645 File Offset: 0x00012845
		protected override CT_LegacyDrawing GetCTLegacyDrawing()
		{
			return this.chartsheet.legacyDrawing;
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00014652 File Offset: 0x00012852
		internal override void Write(Stream out1)
		{
			new ChartsheetDocument(this.chartsheet).Save(out1);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00014668 File Offset: 0x00012868
		private static byte[] blankWorksheet()
		{
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				new XSSFSheet().Write(memoryStream);
			}
			catch (IOException ex)
			{
				throw new RuntimeException(ex);
			}
			return memoryStream.ToArray();
		}

		// Token: 0x04000125 RID: 293
		private static byte[] BLANK_WORKSHEET = XSSFChartSheet.blankWorksheet();

		// Token: 0x04000126 RID: 294
		protected CT_Chartsheet chartsheet;
	}
}
