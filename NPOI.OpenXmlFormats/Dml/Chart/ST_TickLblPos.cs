using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000B2 RID: 178
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_TickLblPos
	{
		// Token: 0x040003BD RID: 957
		high,
		// Token: 0x040003BE RID: 958
		low,
		// Token: 0x040003BF RID: 959
		nextTo,
		// Token: 0x040003C0 RID: 960
		none
	}
}
