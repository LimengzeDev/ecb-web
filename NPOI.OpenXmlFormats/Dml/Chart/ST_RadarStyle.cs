using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000023 RID: 35
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_RadarStyle
	{
		// Token: 0x040000A3 RID: 163
		standard,
		// Token: 0x040000A4 RID: 164
		marker,
		// Token: 0x040000A5 RID: 165
		filled
	}
}
