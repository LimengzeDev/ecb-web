using System;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Spreadsheet;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000072 RID: 114
	public class XSSFPivotCache : POIXMLDocumentPart
	{
		// Token: 0x060006FA RID: 1786 RVA: 0x0001A253 File Offset: 0x00018453
		public XSSFPivotCache()
		{
			this.ctPivotCache = new CT_PivotCache();
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0001A266 File Offset: 0x00018466
		public XSSFPivotCache(CT_PivotCache ctPivotCache)
		{
			this.ctPivotCache = ctPivotCache;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0001A275 File Offset: 0x00018475
		protected XSSFPivotCache(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			this.ReadFrom(part.GetInputStream());
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0001A28C File Offset: 0x0001848C
		protected void ReadFrom(Stream is1)
		{
			try
			{
				XmlDocument xmlDocument = POIXMLDocumentPart.ConvertStreamToXml(is1);
				this.ctPivotCache = CT_PivotCache.Parse(xmlDocument.DocumentElement, POIXMLDocumentPart.NamespaceManager);
			}
			catch (XmlException ex)
			{
				throw new IOException(ex.Message);
			}
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0001A2D8 File Offset: 0x000184D8
		public CT_PivotCache GetCTPivotCache()
		{
			return this.ctPivotCache;
		}

		// Token: 0x04000181 RID: 385
		private CT_PivotCache ctPivotCache;
	}
}
