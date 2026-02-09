using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000B7 RID: 183
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_TimeUnit
	{
		// Token: 0x040003C9 RID: 969
		days,
		// Token: 0x040003CA RID: 970
		months,
		// Token: 0x040003CB RID: 971
		years
	}
}
