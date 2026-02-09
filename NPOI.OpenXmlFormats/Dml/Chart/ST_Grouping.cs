using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000F1 RID: 241
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_Grouping
	{
		// Token: 0x040004E4 RID: 1252
		percentStacked,
		// Token: 0x040004E5 RID: 1253
		standard,
		// Token: 0x040004E6 RID: 1254
		stacked
	}
}
