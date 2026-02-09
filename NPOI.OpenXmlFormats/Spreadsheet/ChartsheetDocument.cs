using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004B1 RID: 1201
	public class ChartsheetDocument
	{
		// Token: 0x06002EC1 RID: 11969 RVA: 0x00078B90 File Offset: 0x00076D90
		public ChartsheetDocument()
		{
		}

		// Token: 0x06002EC2 RID: 11970 RVA: 0x00078B98 File Offset: 0x00076D98
		public ChartsheetDocument(CT_Chartsheet sheet)
		{
			this.sheet = sheet;
		}

		// Token: 0x06002EC3 RID: 11971 RVA: 0x00078BA8 File Offset: 0x00076DA8
		public static ChartsheetDocument Parse(XmlDocument xmldoc, XmlNamespaceManager nsmgr)
		{
			CT_Chartsheet ct_Chartsheet = CT_Chartsheet.Parse(xmldoc.DocumentElement, nsmgr);
			return new ChartsheetDocument(ct_Chartsheet);
		}

		// Token: 0x06002EC4 RID: 11972 RVA: 0x00078BC8 File Offset: 0x00076DC8
		public CT_Chartsheet GetChartsheet()
		{
			return this.sheet;
		}

		// Token: 0x06002EC5 RID: 11973 RVA: 0x00078BD0 File Offset: 0x00076DD0
		public void SetChartsheet(CT_Chartsheet sheet)
		{
			this.sheet = sheet;
		}

		// Token: 0x06002EC6 RID: 11974 RVA: 0x00078BD9 File Offset: 0x00076DD9
		public void Save(Stream stream)
		{
			this.sheet.Write(stream);
		}

		// Token: 0x04001E24 RID: 7716
		private CT_Chartsheet sheet;
	}
}
