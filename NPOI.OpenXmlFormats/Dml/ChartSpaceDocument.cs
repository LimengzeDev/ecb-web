using System;
using System.IO;
using System.Xml;
using NPOI.OpenXmlFormats.Dml.Chart;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000011 RID: 17
	public class ChartSpaceDocument
	{
		// Token: 0x06000077 RID: 119 RVA: 0x00002981 File Offset: 0x00000B81
		public ChartSpaceDocument()
		{
			this.chartSpace = new CT_ChartSpace();
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00002994 File Offset: 0x00000B94
		public ChartSpaceDocument(CT_ChartSpace chartspace)
		{
			this.chartSpace = chartspace;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000029A4 File Offset: 0x00000BA4
		public static ChartSpaceDocument Parse(XmlDocument xmldoc, XmlNamespaceManager namespaceMgr)
		{
			CT_ChartSpace chartspace = CT_ChartSpace.Parse(xmldoc.DocumentElement, namespaceMgr);
			return new ChartSpaceDocument(chartspace);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000029C4 File Offset: 0x00000BC4
		public CT_ChartSpace GetChartSpace()
		{
			return this.chartSpace;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000029CC File Offset: 0x00000BCC
		public void SetChartSpace(CT_ChartSpace chartspace)
		{
			this.chartSpace = chartspace;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000029D5 File Offset: 0x00000BD5
		public void Save(Stream stream)
		{
			this.chartSpace.Write(stream);
		}

		// Token: 0x04000033 RID: 51
		private CT_ChartSpace chartSpace;
	}
}
