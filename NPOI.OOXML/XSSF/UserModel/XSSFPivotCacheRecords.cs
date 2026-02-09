using System;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Spreadsheet;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000074 RID: 116
	public class XSSFPivotCacheRecords : POIXMLDocumentPart
	{
		// Token: 0x06000706 RID: 1798 RVA: 0x0001A4EA File Offset: 0x000186EA
		public XSSFPivotCacheRecords()
		{
			this.ctPivotCacheRecords = new CT_PivotCacheRecords();
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0001A4FD File Offset: 0x000186FD
		protected XSSFPivotCacheRecords(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			this.ReadFrom(part.GetInputStream());
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0001A514 File Offset: 0x00018714
		protected void ReadFrom(Stream is1)
		{
			try
			{
				XmlDocument xmlDocument = POIXMLDocumentPart.ConvertStreamToXml(is1);
				this.ctPivotCacheRecords = CT_PivotCacheRecords.Parse(xmlDocument.DocumentElement, POIXMLDocumentPart.NamespaceManager);
			}
			catch (XmlException ex)
			{
				throw new IOException(ex.Message);
			}
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x0001A560 File Offset: 0x00018760
		public CT_PivotCacheRecords GetCtPivotCacheRecords()
		{
			return this.ctPivotCacheRecords;
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x0001A568 File Offset: 0x00018768
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			Stream outputStream = packagePart.GetOutputStream();
			this.ctPivotCacheRecords.Save(outputStream);
			outputStream.Close();
		}

		// Token: 0x04000183 RID: 387
		private CT_PivotCacheRecords ctPivotCacheRecords;
	}
}
