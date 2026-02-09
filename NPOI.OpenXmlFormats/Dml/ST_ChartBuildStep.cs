using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003E4 RID: 996
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_ChartBuildStep
	{
		// Token: 0x040018FC RID: 6396
		category,
		// Token: 0x040018FD RID: 6397
		ptInCategory,
		// Token: 0x040018FE RID: 6398
		series,
		// Token: 0x040018FF RID: 6399
		ptInSeries,
		// Token: 0x04001900 RID: 6400
		allPts,
		// Token: 0x04001901 RID: 6401
		gridLegend
	}
}
