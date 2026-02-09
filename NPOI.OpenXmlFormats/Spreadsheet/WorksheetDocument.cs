using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004B2 RID: 1202
	public class WorksheetDocument
	{
		// Token: 0x06002EC7 RID: 11975 RVA: 0x00078BE7 File Offset: 0x00076DE7
		public WorksheetDocument()
		{
		}

		// Token: 0x06002EC8 RID: 11976 RVA: 0x00078BEF File Offset: 0x00076DEF
		public WorksheetDocument(CT_Worksheet sheet)
		{
			this.sheet = sheet;
		}

		// Token: 0x06002EC9 RID: 11977 RVA: 0x00078C00 File Offset: 0x00076E00
		public static WorksheetDocument Parse(XmlDocument xmldoc, XmlNamespaceManager namespaceMgr)
		{
			CT_Worksheet ct_Worksheet = CT_Worksheet.Parse(xmldoc.DocumentElement, namespaceMgr);
			return new WorksheetDocument(ct_Worksheet);
		}

		// Token: 0x06002ECA RID: 11978 RVA: 0x00078C20 File Offset: 0x00076E20
		public CT_Worksheet GetWorksheet()
		{
			return this.sheet;
		}

		// Token: 0x06002ECB RID: 11979 RVA: 0x00078C28 File Offset: 0x00076E28
		public void SetChartsheet(CT_Worksheet sheet)
		{
			this.sheet = sheet;
		}

		// Token: 0x06002ECC RID: 11980 RVA: 0x00078C31 File Offset: 0x00076E31
		public void Save(Stream stream)
		{
			this.sheet.Write(stream);
		}

		// Token: 0x04001E25 RID: 7717
		private CT_Worksheet sheet;
	}
}
