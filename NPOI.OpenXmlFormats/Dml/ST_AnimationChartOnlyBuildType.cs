using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003EC RID: 1004
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_AnimationChartOnlyBuildType
	{
		// Token: 0x04001914 RID: 6420
		series,
		// Token: 0x04001915 RID: 6421
		category,
		// Token: 0x04001916 RID: 6422
		seriesEl,
		// Token: 0x04001917 RID: 6423
		categoryEl
	}
}
