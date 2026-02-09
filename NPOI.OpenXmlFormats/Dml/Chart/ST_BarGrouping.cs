using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200001E RID: 30
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_BarGrouping
	{
		// Token: 0x0400007B RID: 123
		percentStacked,
		// Token: 0x0400007C RID: 124
		clustered,
		// Token: 0x0400007D RID: 125
		standard,
		// Token: 0x0400007E RID: 126
		stacked
	}
}
